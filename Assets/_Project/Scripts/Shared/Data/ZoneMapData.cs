using System;
using UnityEngine;

namespace Empire2.Shared.Data
{
    [Serializable]
    public struct ZoneMapData
    {
        public Texture2D mapTexture;
        public Vector2 worldMin; // Bottom-left corner of the zone in world space
        public Vector2 worldMax; // Top-right corner of the zone in world space
        public MapPointOfInterest[] pointsOfInterest;
    }

    [Serializable]
    public struct MapPointOfInterest
    {
        public string label;
        public Vector2 worldPosition; // (x, z) in world space
        public MapPOIType poiType;
    }

    public enum MapPOIType
    {
        ZoneLine,
        Vendor,
        QuestGiver,
        CraftingStation,
        Landmark
    }
}
