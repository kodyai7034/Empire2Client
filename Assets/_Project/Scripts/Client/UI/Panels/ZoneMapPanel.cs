using Empire2.Client.UI.Core;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Full-screen zone map. Opens on 'M' key. Shows entire zone with player marker,
    /// group member markers, and points of interest. No Mirror dependency.
    /// </summary>
    public class ZoneMapPanel : UIPanel
    {
        [Header("Map Display")]
        [SerializeField] private RawImage mapImage;
        [SerializeField] private RectTransform playerMarker;
        [SerializeField] private Text zoneNameText;

        private Transform localPlayerTransform;
        private ZoneMapData currentMapData;
        private bool hasMapData;

        protected override void Awake()
        {
            base.Awake();
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            base.OnDestroy();
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
                localPlayerTransform = evt.PlayerObject.transform;
        }

        public void SetMapData(ZoneMapData mapData, string zoneName)
        {
            currentMapData = mapData;
            hasMapData = mapData.mapTexture != null;

            if (mapImage != null && hasMapData)
                mapImage.texture = mapData.mapTexture;

            if (zoneNameText != null)
                zoneNameText.text = zoneName ?? "";
        }

        private void Update()
        {
            // Toggle with M key
            if (UnityEngine.Input.GetKeyDown(KeyCode.M))
            {
                gameObject.SetActive(!gameObject.activeSelf);
            }

            if (!gameObject.activeSelf) return;
            if (localPlayerTransform == null || !hasMapData) return;

            // Update player marker position on the full map
            if (playerMarker != null && mapImage != null)
            {
                Vector3 pos = localPlayerTransform.position;
                float u = Mathf.InverseLerp(currentMapData.worldMin.x, currentMapData.worldMax.x, pos.x);
                float v = Mathf.InverseLerp(currentMapData.worldMin.y, currentMapData.worldMax.y, pos.z);

                var mapRect = mapImage.rectTransform.rect;
                playerMarker.anchoredPosition = new Vector2(
                    mapRect.x + u * mapRect.width,
                    mapRect.y + v * mapRect.height);
            }
        }
    }
}
