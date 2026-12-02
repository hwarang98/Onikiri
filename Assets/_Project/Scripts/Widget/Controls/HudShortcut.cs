using UnityEngine;
using UnityEngine.UI;

namespace Onikiri.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class HudShortcut : MonoBehaviour
    {
        public Button target;
        private void Start() { GetComponent<Button>().onClick.AddListener(Open); }
        private void Open()
        {
            if (target != null && target.IsInteractable()) target.onClick.Invoke();
        }
    }
}
