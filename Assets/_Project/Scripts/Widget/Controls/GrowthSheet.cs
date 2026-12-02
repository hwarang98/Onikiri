using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Onikiri.UI
{
    // Only the handle receives these gestures. A drag starting in the list stays with ScrollRect.
    public sealed class GrowthSheet : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public RectTransform panel, backdrop, battle, exp, level;
        public RectTransform[] otherPanels;
        public ScrollRect[] contentSizedLists;
        private RectTransform openPanel;
        private ScrollRect openList;
        private float coveredTop = Core.DisplayConfig.GrowthPanelTop;
        public CanvasGroup home;
        public GameObject[] navMarks;
        private int activeTab = -1;
        public GameObject quick, viewport, tabs, batch;
        public TMP_Text handleText;
        public GrowthPanelTabs pages;
        public const float ExpandedTop = .55f;
        public bool Compact { get; private set; }
        private bool covered;
        private bool dragged;
        private float startY;

        private void Start() { Apply(); }

        private void LateUpdate()
        {
            RectTransform visiblePanel = null;
            int tab = 0;
            for (int i = 0; i < otherPanels.Length; i++)
                if (otherPanels[i] && otherPanels[i].gameObject.activeInHierarchy)
                {
                    visiblePanel = otherPanels[i];
                    tab = i < 4 ? i + 1 : 0;
                    break;
                }
            if (tab != activeTab)
            {
                for (int i=0; i<navMarks.Length; i++) navMarks[i].SetActive(i == tab);
                activeTab = tab;
            }
            if (visiblePanel != openPanel)
            {
                openPanel = visiblePanel;
                openList = null;
                if (openPanel && contentSizedLists != null)
                    foreach (var list in contentSizedLists)
                        if (list && list.transform == openPanel) { openList = list; break; }
            }

            float top = Core.DisplayConfig.GrowthPanelTop;
            if (openList && openList.content && openList.viewport)
            {
                var safe = (RectTransform)openPanel.parent;
                if (safe.rect.height > 0f)
                {
                    var window = openList.viewport;
                    float height = openList.content.rect.height + window.offsetMin.y - window.offsetMax.y;
                    top = Mathf.Min(top, openPanel.anchorMin.y + height / safe.rect.height);
                    if (!Mathf.Approximately(openPanel.anchorMax.y, top))
                        openPanel.anchorMax = new Vector2(openPanel.anchorMax.x, top);
                }
            }
            bool other = visiblePanel != null;
            if (other != covered || !Mathf.Approximately(top, coveredTop))
            {
                covered = other;
                coveredTop = top;
                Apply();
            }
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!dragged) SetCompact(!Compact);
            dragged = false;
        }

        public void OnBeginDrag(PointerEventData e) { dragged = true; startY = e.pressPosition.y; }
        public void OnDrag(PointerEventData e) { }
        public void OnEndDrag(PointerEventData e)
        {
            float distance = (e.position.y - startY) / panel.GetComponentInParent<Canvas>().scaleFactor;
            if (Mathf.Abs(distance) >= 24f) SetCompact(distance < 0);
            e.eligibleForClick = false;
            dragged = false;
        }

        public void SetCompact(bool compact)
        {
            Compact = compact;
            Apply();
        }

        private void Apply()
        {
            bool small = Compact && !covered;
            float top = covered ? coveredTop :
                        small ? Core.DisplayConfig.BottomTabBarTop : ExpandedTop;
            float lift = small ? 265f : 0f;
            panel.anchorMax = new Vector2(1f, top);
            panel.offsetMax = new Vector2(0f, lift);
            backdrop.anchorMax = panel.anchorMax;
            backdrop.offsetMax = panel.offsetMax;
            battle.anchorMin = new Vector2(0f, top);
            battle.offsetMin = new Vector2(0f, lift);
            home.alpha = covered ? 0 : 1;
            home.blocksRaycasts = home.interactable = !covered;
            viewport.SetActive(!small);
            tabs.SetActive(!small);
            batch.SetActive(!small && pages.SelectedIndex != 2);
            if (batch.TryGetComponent<UpgradeBatchSelector>(out var selector)) selector.CloseMenu();
            quick.SetActive(small);
            handleText.text = small ? "▲  올리기" : "▼  내리기";
            level.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, small ? 54f : 78f);
            level.anchoredPosition = new Vector2(0, small ? -138 : -158);
            exp.anchorMin = new Vector2(0, top);
            exp.anchorMax = new Vector2(1, top);
            exp.offsetMin = covered ? new Vector2(0,-10) : new Vector2(52, lift - (small ? 166 : 195));
            exp.offsetMax = covered ? Vector2.zero : new Vector2(-295, lift - (small ? 159 : 185));
        }
    }
}
