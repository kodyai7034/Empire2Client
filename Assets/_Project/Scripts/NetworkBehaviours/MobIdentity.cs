using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Mob identity — name, level, class, stats, model, nameplate.
    /// Read by all other mob components. Handles client-side visuals.
    /// </summary>
    public class MobIdentity : NetworkBehaviour
    {
        [Header("Model Prefabs")]
        [SerializeField] private GameObject[] modelPrefabs;

        [SyncVar] public string syncMobName;
        [SyncVar] public int syncLevel;
        [SyncVar] public ClassType syncClassType;
        [SyncVar] public int syncModelIndex;

        // Server-only: read by sibling components
        [HideInInspector] public CharacterStats stats;
        [HideInInspector] public Vector3 spawnPosition;
        [HideInInspector] public LootTable lootTable;
        [HideInInspector] public AudioClip aggroSFX;
        [HideInInspector] public AudioClip attackSFX;
        [HideInInspector] public AudioClip deathSFX;
        [HideInInspector] public int factionId;
        [HideInInspector] public int factionHit;
        [HideInInspector] public int zoneId;

        // Client-only
        private GameObject currentModel;
        private UnityEngine.UI.Text cachedNameText;
        private Canvas cachedNameplateCanvas;
        private int lastDisplayedHP = -1;
        private bool lastDisplayedDead;

        // Sibling reference for nameplate HP display
        private MobResources mobResources;

        public GameObject CurrentModel => currentModel;

        [Server]
        public void Initialize(MobDefinition def, Vector3 spawnPos)
        {
            syncMobName = def.mobName;
            syncLevel = def.level;
            syncClassType = def.classType;
            syncModelIndex = def.modelIndex;
            stats = def.baseStats;
            spawnPosition = spawnPos;
            lootTable = def.lootTable;
            aggroSFX = def.aggroSFX;
            attackSFX = def.attackSFX;
            deathSFX = def.deathSFX;
            factionId = def.factionId;
            factionHit = def.factionHit;
        }

        public LootTable GetLootTable() => lootTable;

        // ── Client Visuals ────────────────────────────────────────

        public override void OnStartClient()
        {
            base.OnStartClient();
            mobResources = GetComponent<MobResources>();
            SpawnModel(syncModelIndex);

            if (currentModel != null)
            {
                var meshRenderer = GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                    meshRenderer.enabled = false;
            }

            CreateNameplate();
        }

        private void Update()
        {
            if (isClient)
                ClientUpdate();
        }

        private void ClientUpdate()
        {
            // Only rebuild nameplate text when HP or alive state changes
            if (cachedNameText != null)
            {
                bool dead = mobResources != null && !mobResources.IsAlive;
                int currentHP = mobResources != null ? mobResources.syncCurrentHP : -1;

                if (dead != lastDisplayedDead || currentHP != lastDisplayedHP)
                {
                    lastDisplayedDead = dead;
                    lastDisplayedHP = currentHP;

                    if (dead)
                        cachedNameText.text = $"{syncMobName}\n<color=#888>Dead</color>";
                    else if (mobResources != null)
                        cachedNameText.text = $"{syncMobName}\nLv{syncLevel} {syncClassType}\n{mobResources.syncCurrentHP}/{mobResources.syncMaxHP}";
                    else
                        cachedNameText.text = $"{syncMobName}\nLv{syncLevel} {syncClassType}";
                }
            }

            // Billboard — must run every frame
            if (cachedNameplateCanvas != null && Camera.main != null)
                cachedNameplateCanvas.transform.rotation = Camera.main.transform.rotation;
        }

        private void SpawnModel(int modelIndex)
        {
            if (currentModel != null)
                Destroy(currentModel);

            if (modelPrefabs == null || modelIndex < 0 || modelIndex >= modelPrefabs.Length)
                return;

            if (modelPrefabs[modelIndex] == null)
                return;

            currentModel = Instantiate(modelPrefabs[modelIndex], transform);
            currentModel.name = "Model";
            currentModel.transform.localPosition = Vector3.zero;
            currentModel.transform.localRotation = Quaternion.identity;
        }

        private void CreateNameplate()
        {
            var canvasObj = new GameObject("MobNameplate");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0f, 2.5f, 0f);

            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;

            var rect = canvasObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 50f);
            rect.localScale = Vector3.one * 0.01f;

            var textObj = new GameObject("NameText");
            textObj.transform.SetParent(canvasObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.red;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            var outline = textObj.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);

            cachedNameText = text;
            cachedNameplateCanvas = canvas;
        }
    }
}
