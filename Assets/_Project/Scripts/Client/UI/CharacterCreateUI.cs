using System.Collections.Generic;
using Empire2.Client.Services;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI
{
    public class CharacterCreateUI : MonoBehaviour
    {
        [Header("Name")]
        [SerializeField] private InputField nameField;
        [SerializeField] private Text nameStatusText;

        [Header("Race Selection (Left)")]
        [SerializeField] private Transform raceButtonParent;
        [SerializeField] private GameObject raceButtonPrefab;

        [Header("Class Selection (Left, below race)")]
        [SerializeField] private Transform classButtonParent;
        [SerializeField] private GameObject classButtonPrefab;
        [SerializeField] private Text classHeaderText;

        [Header("Stats (Right)")]
        [SerializeField] private Text remainingPointsText;
        [SerializeField] private Text[] statLabelTexts;
        [SerializeField] private Text[] statBaseTexts;
        [SerializeField] private Text[] statBonusTexts;
        [SerializeField] private Text[] statTotalTexts;
        [SerializeField] private Button[] statPlusButtons;
        [SerializeField] private Button[] statMinusButtons;

        [Header("Model Preview")]
        [SerializeField] private Transform modelSpawnPoint;
        [SerializeField] private float modelRotateSpeed = 30f;
        [SerializeField] private RuntimeAnimatorController idleAnimatorController;

        [Header("Navigation")]
        [SerializeField] private GameObject characterSelectPanel;

        [Header("Bottom")]
        [SerializeField] private Button createButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Text statusText;

        private static readonly int MaxBonusPoints = StatAllocationValidator.MaxBonusPoints;
        private static readonly int MaxPointsPerStat = StatAllocationValidator.MaxPointsPerStat;
        private static readonly int NumStats = StatAllocationValidator.StatCount;

        private RaceType selectedRace;
        private ClassType selectedClass;
        private bool raceSelected;
        private bool classSelected;
        private CharacterStats baseStats;
        private int[] bonusStats = new int[NumStats];
        private int remainingPoints = MaxBonusPoints;
        private GameObject currentModel;

        // Built at runtime from RaceDefinition ScriptableObjects
        private Dictionary<RaceType, CharacterStats> raceBaseStats;

        private void Start()
        {
            BuildRaceStatsLookup();

            createButton.onClick.AddListener(OnCreate);
            backButton.onClick.AddListener(OnBack);

            for (int i = 0; i < NumStats; i++)
            {
                int idx = i;
                if (statPlusButtons != null && i < statPlusButtons.Length)
                    statPlusButtons[i].onClick.AddListener(() => AddStat(idx));
                if (statMinusButtons != null && i < statMinusButtons.Length)
                    statMinusButtons[i].onClick.AddListener(() => RemoveStat(idx));
            }

            var svc = ClientCharacterService.Instance;
            if (svc != null)
            {
                svc.OnNameCheckResult += OnNameCheck;
                svc.OnCharacterCreated += OnCreateResponse;
                svc.OnCharacterListReceived += OnCharacterList;
                svc.OnCharacterSelected += OnCharacterSelectResponse;
            }

            if (nameField != null)
                nameField.onValueChanged.AddListener(_ => UpdateUI());

            PopulateRaces();
            ResetStats();
            UpdateUI();
        }

        private void OnDestroy()
        {
            if (currentModel != null)
                Destroy(currentModel);

            var svc = ClientCharacterService.Instance;
            if (svc != null)
            {
                svc.OnNameCheckResult -= OnNameCheck;
                svc.OnCharacterCreated -= OnCreateResponse;
                svc.OnCharacterListReceived -= OnCharacterList;
                svc.OnCharacterSelected -= OnCharacterSelectResponse;
            }
        }

        private void BuildRaceStatsLookup()
        {
            raceBaseStats = new Dictionary<RaceType, CharacterStats>();
            var raceDb = GameDatabases.Instance?.raceDatabase;
            if (raceDb?.races == null) return;

            foreach (var def in raceDb.races)
            {
                if (def != null)
                    raceBaseStats[def.raceType] = def.baseStats;
            }
        }

        private void PopulateRaces()
        {
            foreach (Transform child in raceButtonParent)
                Destroy(child.gameObject);

            var raceDb = GameDatabases.Instance?.raceDatabase;
            if (raceDb?.races != null && raceDb.races.Length > 0)
            {
                foreach (var def in raceDb.races)
                {
                    if (def == null) continue;
                    var btn = Instantiate(raceButtonPrefab, raceButtonParent);
                    btn.SetActive(true);
                    var text = btn.GetComponentInChildren<Text>();
                    if (text != null) text.text = !string.IsNullOrEmpty(def.displayName) ? def.displayName : FormatName(def.raceType.ToString());
                    var r = def.raceType;
                    btn.GetComponent<Button>()?.onClick.AddListener(() => SelectRace(r));
                }
            }
            else
            {
                // Fallback: enumerate all races
                foreach (RaceType race in System.Enum.GetValues(typeof(RaceType)))
                {
                    var btn = Instantiate(raceButtonPrefab, raceButtonParent);
                    btn.SetActive(true);
                    var text = btn.GetComponentInChildren<Text>();
                    if (text != null) text.text = FormatName(race.ToString());
                    var r = race;
                    btn.GetComponent<Button>()?.onClick.AddListener(() => SelectRace(r));
                }
            }
        }

        private void SelectRace(RaceType race)
        {
            selectedRace = race;
            raceSelected = true;
            classSelected = false;

            if (raceBaseStats.TryGetValue(race, out var stats))
                baseStats = stats;
            else
                baseStats = new CharacterStats();

            ResetStats();
            SpawnRaceModel(race);
            PopulateClasses();
            UpdateUI();
        }

        private void SpawnRaceModel(RaceType race, ClassType? classOverride = null)
        {
            if (currentModel != null)
                Destroy(currentModel);

            var raceDef = GameDatabases.Instance?.raceDatabase?.GetRace(race);
            if (raceDef == null) return;

            // Use class-specific model if class is selected (warriors get plate, casters get robes)
            var prefab = classOverride.HasValue
                ? raceDef.GetModelForClass(classOverride.Value)
                : raceDef.modelPrefab;
            if (prefab == null) prefab = raceDef.modelPrefab;
            if (prefab == null) return;

            var spawnPos = modelSpawnPoint != null ? modelSpawnPoint.position : Vector3.zero;
            var spawnRot = modelSpawnPoint != null ? modelSpawnPoint.rotation : Quaternion.identity;
            currentModel = Instantiate(prefab, spawnPos, spawnRot);

            if (idleAnimatorController != null)
            {
                var animator = currentModel.GetComponent<Animator>();
                if (animator == null)
                    animator = currentModel.AddComponent<Animator>();
                animator.runtimeAnimatorController = idleAnimatorController;
            }
        }

        private void Update()
        {
            if (currentModel != null)
                currentModel.transform.Rotate(0f, modelRotateSpeed * Time.deltaTime, 0f);
        }

        private void PopulateClasses()
        {
            foreach (Transform child in classButtonParent)
                Destroy(child.gameObject);

            if (classHeaderText != null)
                classHeaderText.text = $"Classes ({FormatName(selectedRace.ToString())})";

            var allowedClasses = RaceClassRestrictions.GetAllowedClasses(selectedRace);
            foreach (var cls in allowedClasses)
            {
                var btn = Instantiate(classButtonPrefab, classButtonParent);
                btn.SetActive(true);
                var text = btn.GetComponentInChildren<Text>();
                if (text != null) text.text = FormatName(cls.ToString());
                var c = cls;
                btn.GetComponent<Button>()?.onClick.AddListener(() => SelectClass(c));
            }
        }

        private void SelectClass(ClassType cls)
        {
            selectedClass = cls;
            classSelected = true;

            // Re-spawn model with class-appropriate armor variant
            if (raceSelected)
                SpawnRaceModel(selectedRace, cls);

            UpdateUI();
        }

        private void ResetStats()
        {
            bonusStats = new int[NumStats];
            remainingPoints = MaxBonusPoints;
        }

        public void AddStat(int statIndex)
        {
            if (remainingPoints <= 0) return;
            if (bonusStats[statIndex] >= MaxPointsPerStat) return;
            bonusStats[statIndex]++;
            remainingPoints--;
            UpdateUI();
        }

        public void RemoveStat(int statIndex)
        {
            if (bonusStats[statIndex] <= 0) return;
            bonusStats[statIndex]--;
            remainingPoints++;
            UpdateUI();
        }

        private void UpdateUI()
        {
            string[] statNames = { "STR", "STA", "AGI", "DEX", "INT", "WIS", "CHA" };

            for (int i = 0; i < NumStats; i++)
            {
                int baseVal = raceSelected ? baseStats.GetStat((StatType)i) : 0;
                int bonus = bonusStats[i];
                int total = baseVal + bonus;

                if (statLabelTexts != null && i < statLabelTexts.Length)
                    statLabelTexts[i].text = statNames[i];
                if (statBaseTexts != null && i < statBaseTexts.Length)
                    statBaseTexts[i].text = raceSelected ? baseVal.ToString() : "-";
                if (statBonusTexts != null && i < statBonusTexts.Length)
                    statBonusTexts[i].text = bonus > 0 ? $"+{bonus}" : "0";
                if (statTotalTexts != null && i < statTotalTexts.Length)
                    statTotalTexts[i].text = raceSelected ? total.ToString() : "-";

                if (statPlusButtons != null && i < statPlusButtons.Length)
                    statPlusButtons[i].interactable = remainingPoints > 0 && bonus < MaxPointsPerStat;
                if (statMinusButtons != null && i < statMinusButtons.Length)
                    statMinusButtons[i].interactable = bonus > 0;
            }

            if (remainingPointsText != null)
                remainingPointsText.text = $"Bonus Points: {remainingPoints}";

            bool canCreate = raceSelected && classSelected
                && !string.IsNullOrWhiteSpace(nameField.text)
                && nameField.text.Trim().Length >= 3;
            createButton.interactable = canCreate;

            if (statusText != null && raceSelected && classSelected)
                statusText.text = $"{FormatName(selectedRace.ToString())} {FormatName(selectedClass.ToString())}";
        }

        private void OnCreate()
        {
            var finalStats = new CharacterStats
            {
                strength = baseStats.strength + bonusStats[0],
                stamina = baseStats.stamina + bonusStats[1],
                agility = baseStats.agility + bonusStats[2],
                dexterity = baseStats.dexterity + bonusStats[3],
                intelligence = baseStats.intelligence + bonusStats[4],
                wisdom = baseStats.wisdom + bonusStats[5],
                charisma = baseStats.charisma + bonusStats[6]
            };

            ClientCharacterService.Instance?.CreateCharacter(new CharacterCreateRequest
            {
                name = nameField.text.Trim(),
                race = selectedRace,
                classType = selectedClass,
                allocatedStats = finalStats
            });

            ClientCharacterService.Instance?.CheckNameAvailable(nameField.text.Trim());
            statusText.text = "Creating character...";
            createButton.interactable = false;
        }

        private void OnBack()
        {
            if (currentModel != null)
                Destroy(currentModel);

            // Use state manager for panel transitions (Constitution III)
            var stateMgr = Empire2.Client.ClientStateManager.Instance;
            if (stateMgr != null)
                stateMgr.SetState(Empire2.Client.ClientState.CharacterSelect);
        }

        private void OnCharacterList(CharacterSummary[] chars)
        {
            Debug.Log($"[CharCreate] Got character list: {chars?.Length ?? 0} characters");
            if (chars != null && chars.Length > 0)
            {
                Debug.Log($"[CharCreate] Auto-selecting character id={chars[0].id} name={chars[0].name}");
                ClientCharacterService.Instance?.SelectCharacter(chars[0].id);
            }
        }

        private void OnCharacterSelectResponse(bool success, string message)
        {
            if (!success)
            {
                statusText.text = message;
                createButton.interactable = true;
            }
        }

        private void OnNameCheck(bool available)
        {
            if (nameStatusText != null)
                nameStatusText.text = available ? "Available" : "Name taken";
        }

        private void OnCreateResponse(bool success, string message)
        {
            statusText.text = message;
            if (success)
            {
                statusText.text = "Entering world...";
                ClientCharacterService.Instance?.RequestCharacterList();
            }
            else
                createButton.interactable = true;
        }

        private static string FormatName(string enumName)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < enumName.Length; i++)
            {
                if (i > 0 && char.IsUpper(enumName[i]))
                    sb.Append(' ');
                sb.Append(enumName[i]);
            }
            return sb.ToString();
        }
    }
}
