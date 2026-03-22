using Mirror;
using Empire2.Shared.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.NetworkBehaviours
{
    public class PlayerNameplate : NetworkBehaviour
    {
        [SerializeField] private float heightOffset = 2.2f;

        private Canvas nameplateCanvas;
        private Text nameText;
        private PlayerCharacter playerCharacter;

        private void Start()
        {
            playerCharacter = GetComponent<PlayerCharacter>();

            // Create world-space canvas above character
            var canvasObj = new GameObject("Nameplate");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0f, heightOffset, 0f);

            nameplateCanvas = canvasObj.AddComponent<Canvas>();
            nameplateCanvas.renderMode = RenderMode.WorldSpace;
            nameplateCanvas.sortingOrder = 100;

            var rect = canvasObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 40f);
            rect.localScale = Vector3.one * 0.01f;

            // Name text
            var textObj = new GameObject("NameText");
            textObj.transform.SetParent(canvasObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            nameText = textObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 16;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.color = isLocalPlayer ? Color.green : Color.white;
            nameText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var outline = textObj.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);
        }

        // Cached to avoid per-frame string allocation
        private string cachedDisplayName;
        private int cachedLevel;
        private ClassType cachedClass;

        private void LateUpdate()
        {
            if (nameText == null || playerCharacter == null) return;

            // Only rebuild string when data changes
            if (cachedDisplayName != playerCharacter.characterName ||
                cachedLevel != playerCharacter.level ||
                cachedClass != playerCharacter.classType)
            {
                cachedDisplayName = playerCharacter.characterName;
                cachedLevel = playerCharacter.level;
                cachedClass = playerCharacter.classType;
                nameText.text = $"{cachedDisplayName}\nLv{cachedLevel} {cachedClass}";
            }

            // Billboard — face camera
            if (Camera.main != null && nameplateCanvas != null)
                nameplateCanvas.transform.rotation = Camera.main.transform.rotation;
        }
    }
}
