using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Circular minimap HUD element. Shows player position on zone map texture.
    /// Rotates with player facing. Shows group member markers.
    /// No Mirror dependency — reads player transform directly via LocalPlayerSpawnedEvent.
    /// </summary>
    public class MinimapPanel : MonoBehaviour
    {
        [Header("Minimap")]
        [SerializeField] private RawImage mapImage;
        [SerializeField] private RectTransform playerMarker;
        [SerializeField] private float minimapRange = 100f;
        [SerializeField] private bool rotateWithPlayer = true;

        private Transform localPlayerTransform;
        private ZoneMapData currentMapData;
        private bool hasMapData;

        private void Awake()
        {
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
                localPlayerTransform = evt.PlayerObject.transform;
        }

        public void SetMapData(ZoneMapData mapData)
        {
            currentMapData = mapData;
            hasMapData = mapData.mapTexture != null;

            if (mapImage != null && hasMapData)
                mapImage.texture = mapData.mapTexture;
        }

        private void Update()
        {
            if (localPlayerTransform == null || !hasMapData) return;
            if (mapImage == null) return;

            // Calculate UV offset based on player world position
            Vector3 pos = localPlayerTransform.position;
            float u = Mathf.InverseLerp(currentMapData.worldMin.x, currentMapData.worldMax.x, pos.x);
            float v = Mathf.InverseLerp(currentMapData.worldMin.y, currentMapData.worldMax.y, pos.z);

            // Center the minimap on player position
            float uvRange = minimapRange / Mathf.Max(
                currentMapData.worldMax.x - currentMapData.worldMin.x,
                currentMapData.worldMax.y - currentMapData.worldMin.y);

            mapImage.uvRect = new Rect(u - uvRange / 2f, v - uvRange / 2f, uvRange, uvRange);

            // Rotate minimap with player facing
            if (rotateWithPlayer)
                mapImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, localPlayerTransform.eulerAngles.y);
        }
    }
}
