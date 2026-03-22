using Empire2.Client.Services;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI
{
    public class CharacterSelectUI : MonoBehaviour
    {
        [SerializeField] private Button[] characterSlots;
        [SerializeField] private Text[] slotTexts;
        [SerializeField] private Button enterWorldButton;
        [SerializeField] private Button deleteButton;
        [SerializeField] private Text statusText;

        [Header("Create Character")]
        [SerializeField] private GameObject characterCreatePanel;

        [Header("Model Preview")]
        [SerializeField] private Transform modelSpawnPoint;
        [SerializeField] private RuntimeAnimatorController idleAnimatorController;
        [SerializeField] private float modelRotateSpeed = 30f;

        private CharacterSummary[] characters;
        private int selectedIndex = -1;
        private GameObject currentModel;

        private void OnEnable()
        {
            // Refresh character list every time panel becomes visible
            ClientCharacterService.Instance?.RequestCharacterList();
        }

        private void Start()
        {
            var svc = ClientCharacterService.Instance;
            if (svc != null)
            {
                svc.OnCharacterListReceived += OnCharacterList;
                svc.OnCharacterDeleted += OnDeleteResponse;
                svc.OnCharacterSelected += OnSelectResponse;
            }

            for (int i = 0; i < characterSlots.Length; i++)
            {
                int idx = i;
                characterSlots[i].onClick.AddListener(() => OnSlotClicked(idx));
            }

            enterWorldButton.onClick.AddListener(OnEnterWorld);
            deleteButton.onClick.AddListener(OnDelete);

            enterWorldButton.interactable = false;
            deleteButton.interactable = false;

            ClientCharacterService.Instance?.RequestCharacterList();
        }

        private void OnDestroy()
        {
            if (currentModel != null)
                Destroy(currentModel);

            var svc = ClientCharacterService.Instance;
            if (svc != null)
            {
                svc.OnCharacterListReceived -= OnCharacterList;
                svc.OnCharacterDeleted -= OnDeleteResponse;
                svc.OnCharacterSelected -= OnSelectResponse;
            }
        }

        private void Update()
        {
            if (currentModel != null)
                currentModel.transform.Rotate(0f, modelRotateSpeed * Time.deltaTime, 0f);
        }

        private void OnCharacterList(CharacterSummary[] chars)
        {
            characters = chars;
            RefreshSlots();
        }

        private void RefreshSlots()
        {
            selectedIndex = -1;
            enterWorldButton.interactable = false;
            deleteButton.interactable = false;

            if (currentModel != null)
            {
                Destroy(currentModel);
                currentModel = null;
            }

            for (int i = 0; i < characterSlots.Length; i++)
            {
                if (characters != null && i < characters.Length)
                {
                    var c = characters[i];
                    slotTexts[i].text = $"{c.name}\nLv {c.level} {FormatName(c.race.ToString())} {FormatName(c.classType.ToString())}";
                    slotTexts[i].color = Color.white;
                }
                else
                {
                    slotTexts[i].text = "< Create New >";
                    slotTexts[i].color = new Color(0.4f, 0.4f, 0.5f);
                }

                var colors = characterSlots[i].colors;
                colors.normalColor = new Color(0.12f, 0.12f, 0.2f);
                characterSlots[i].colors = colors;
            }
        }

        private void OnSlotClicked(int index)
        {
            if (characters != null && index < characters.Length)
            {
                selectedIndex = index;
                statusText.text = $"Selected: {characters[index].name}";
                enterWorldButton.interactable = true;
                deleteButton.interactable = true;

                for (int i = 0; i < characterSlots.Length; i++)
                {
                    var colors = characterSlots[i].colors;
                    colors.normalColor = (i == index)
                        ? new Color(0.2f, 0.2f, 0.4f)
                        : new Color(0.12f, 0.12f, 0.2f);
                    characterSlots[i].colors = colors;
                }

                SpawnModel(characters[index].race, characters[index].classType);
            }
            else
            {
                if (currentModel != null)
                {
                    Destroy(currentModel);
                    currentModel = null;
                }

                // Use state manager for panel transitions (Constitution III)
                var stateMgr = Empire2.Client.ClientStateManager.Instance;
                if (stateMgr != null)
                    stateMgr.SetState(Empire2.Client.ClientState.CharacterCreate);
            }
        }

        private void SpawnModel(RaceType race, ClassType classType = ClassType.Warrior)
        {
            if (currentModel != null)
                Destroy(currentModel);

            var raceDef = Empire2.ScriptableObjects.GameDatabases.Instance?.raceDatabase?.GetRace(race);
            if (raceDef == null) return;

            // Use class-specific model if available (warriors get plate, casters get robes, etc.)
            var prefab = raceDef.GetModelForClass(classType);
            if (prefab == null) prefab = raceDef.modelPrefab;
            if (prefab == null) return;

            var pos = modelSpawnPoint != null ? modelSpawnPoint.position : Vector3.zero;
            var rot = modelSpawnPoint != null ? modelSpawnPoint.rotation : Quaternion.identity;
            currentModel = Instantiate(prefab, pos, rot);

            if (idleAnimatorController != null)
            {
                var animator = currentModel.GetComponent<Animator>();
                if (animator == null)
                    animator = currentModel.AddComponent<Animator>();
                animator.runtimeAnimatorController = idleAnimatorController;
            }
        }

        private void OnEnterWorld()
        {
            if (selectedIndex < 0 || characters == null || selectedIndex >= characters.Length) return;
            statusText.text = "Entering world...";
            enterWorldButton.interactable = false;
            ClientCharacterService.Instance?.SelectCharacter(characters[selectedIndex].id);
        }

        private void OnDelete()
        {
            if (selectedIndex < 0 || characters == null || selectedIndex >= characters.Length) return;
            statusText.text = "Deleting...";
            ClientCharacterService.Instance?.DeleteCharacter(characters[selectedIndex].id);
        }

        private void OnDeleteResponse(bool success, string message)
        {
            statusText.text = message;
            if (success)
                ClientCharacterService.Instance?.RequestCharacterList();
        }

        private void OnSelectResponse(bool success, string message)
        {
            if (!success)
            {
                statusText.text = message;
                enterWorldButton.interactable = true;
            }
            else if (currentModel != null)
            {
                Destroy(currentModel);
            }
        }

        private static string FormatName(string enumName)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < enumName.Length; i++)
            {
                if (i > 0 && char.IsUpper(enumName[i])) sb.Append(' ');
                sb.Append(enumName[i]);
            }
            return sb.ToString();
        }
    }
}
