using Empire2.Client.Services;
using UnityEngine;

namespace Empire2.Client.UI.Chat
{
    /// <summary>
    /// UI-layer manager that handles chat window creation.
    /// Subscribes to ChatService.OnNewWindowRequested so the service never
    /// references UI classes directly.
    /// Place on the UI Canvas alongside the chat windows.
    /// </summary>
    public class ChatWindowManager : MonoBehaviour
    {
        [SerializeField] private GameObject chatWindowPrefab;

        private int spawnedCount;

        private void Start()
        {
            var svc = ChatService.Instance;
            if (svc != null)
                svc.OnNewWindowRequested += OnNewWindowRequested;
        }

        private void OnDestroy()
        {
            var svc = ChatService.Instance;
            if (svc != null)
                svc.OnNewWindowRequested -= OnNewWindowRequested;
        }

        private void OnNewWindowRequested()
        {
            spawnedCount++;
            var id = $"chat_user_{spawnedCount}";
            var title = $"Chat {spawnedCount}";

            ChatWindowPanel panel;

            if (chatWindowPrefab != null)
            {
                var obj = Instantiate(chatWindowPrefab, transform);
                obj.name = title;
                panel = obj.GetComponent<ChatWindowPanel>();
            }
            else
            {
                panel = ChatWindowBuilder.CreateChatWindow(transform, id, title,
                    new Vector2(200f + spawnedCount * 30f, 100f + spawnedCount * 30f),
                    new Vector2(400f, 200f));
            }

            panel.Show();
        }
    }
}
