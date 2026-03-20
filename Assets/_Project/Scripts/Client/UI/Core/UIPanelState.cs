using System;
using UnityEngine;

namespace Empire2.Client.UI.Core
{
    [Serializable]
    public class UIPanelState
    {
        public string panelId;
        public Vector2 anchoredPosition;
        public Vector2 size;
        public bool isVisible;
        public bool isMinimized;
    }
}
