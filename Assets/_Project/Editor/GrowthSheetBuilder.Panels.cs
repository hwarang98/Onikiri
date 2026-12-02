using Onikiri.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Onikiri.EditorTools
{
    public static partial class GrowthSheetBuilder
    {
        public static void LinkContentSizedLists(GrowthSheet sheet)
        {
            var safe = sheet.panel.parent;
            sheet.contentSizedLists = new[] {
                safe.Find("SkillPanel")?.GetComponent<ScrollRect>(),
                safe.Find("EquipmentPanel")?.GetComponent<ScrollRect>(),
                safe.Find("PetPanel")?.GetComponent<ScrollRect>(),
                safe.Find("ShopPanel")?.GetComponent<ScrollRect>()
            };
            EditorUtility.SetDirty(sheet);
        }

        static void StylePanelBase(RectTransform panel)
        {
            font = LoadFont();
            frame = Glyph("sheet_frame");
            Plate(panel, Ink, true);
            panel.Find("SakuraBranch").gameObject.SetActive(false);
        }

        public static void StyleQuestPanel(RectTransform window)
        {
            StylePanelBase(window);
            window.anchorMin = new Vector2(0, .24f);
            window.anchorMax = new Vector2(1, .72f);
            window.offsetMin = new Vector2(32, 0);
            window.offsetMax = new Vector2(-32, 0);
            window.parent.GetComponent<Image>().color = new Color32(13, 16, 24, 164);

            var header = R(window.Find("Header"));
            Top(header, 16, 68, 22);
            var emblem = Icon(header, "Icon", Glyph("sheet_scroll"), Cream);
            At(emblem.rectTransform, 0, .5f, 3, 22, 44, 44);
            var title = R(header.Find("Title"));
            Box(title, 0, 0, .4f, 1, 62, 0, 0, 0);
            Text(title, 42, Cream, "임무", TextAlignmentOptions.Left);
            var timer = R(header.Find("ResetTimer"));
            Box(timer, .36f, 0, 1, 1, 0, 0, -86, 0);
            Text(timer, 28, Muted, null, TextAlignmentOptions.Right);
            var close = R(window.Find("Close"));
            At(close, 1, 1, -88, -16, 68, 68);
            PanelButton(close, Tile);
            Label(close, "×", 42, White);

            var tabs = R(window.Find("Tabs"));
            Top(tabs, 96, 72, 18);
            var tabStyle = new SerializedObject(window.GetComponent<QuestPanelTabs>());
            Tint(tabStyle, "selectedText", Ink);
            Tint(tabStyle, "selectedTint", Cream);
            Tint(tabStyle, "unselectedText", Muted);
            Tint(tabStyle, "unselectedTint", Tile);
            tabStyle.ApplyModifiedPropertiesWithoutUndo();
            Color ready = C("305b4e");
            foreach (Transform tab in tabs)
            {
                bool claimAll = tab.GetComponent<QuestClaimAllButton>() != null;
                bool selected = tab.GetSiblingIndex() == 0;
                PanelButton(tab, claimAll ? ready : selected ? Cream : Tile);
                var label = tab.Find("Label");
                Text(label, 33, claimAll ? White : selected ? Ink : Muted);
                if (claimAll)
                {
                    QuestButtonColors(tab);
                    var style = new SerializedObject(tab.GetComponent<QuestClaimAllButton>());
                    Tint(style, "readyText", White);
                    Tint(style, "idleText", Muted);
                    style.ApplyModifiedPropertiesWithoutUndo();
                }
                else At(R(tab.Find("Badge")), 1, 1, -22, -3, 18, 18);
            }

            var viewport = R(window.Find("Viewport"));
            Box(viewport, 0, 0, 1, 1, 24, 18, -24, -182);
            var surface = Part<Image>(viewport);
            surface.color = Color.clear;
            surface.raycastTarget = true;
            foreach (RectTransform page in viewport.Find("Content"))
            {
                foreach (Transform row in page) StyleQuestRow(row, ready);
                if (page.childCount == 0) continue;
                var last = R(page.GetChild(page.childCount - 1));
                float height = -last.anchoredPosition.y + last.rect.height;
                page.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
                page.GetComponent<ScrollPageMemory>().SetPageHeight(height);
                page.gameObject.SetActive(page.GetSiblingIndex() == 0);
            }
        }

        static void QuestButtonColors(Transform target)
        {
            var button = target.GetComponent<Button>();
            var colors = button.colors;
            colors.disabledColor = new Color(.58f, .59f, .65f, 1);
            button.colors = colors;
        }

        static void StyleQuestRow(Transform row, Color ready)
        {
            Plate(row, Panel, true);
            var style = new SerializedObject(row.GetComponent<QuestRow>());
            Tint(style, "readyText", White);
            Tint(style, "dimText", Muted);
            Tint(style, "readyFill", C("78c099"));
            Tint(style, "busyFill", C("739bc1"));
            style.ApplyModifiedPropertiesWithoutUndo();

            var title = R(row.Find("Title"));
            Box(title, 0, .48f, .60f, 1, 22, 0, -2, -5);
            Text(title, 34, White, null, TextAlignmentOptions.Left);
            var progress = R(row.Find("Progress"));
            Box(progress, .60f, .48f, 1, 1, 0, 0, -184, -5);
            Text(progress, 27, Muted, null, TextAlignmentOptions.Right);
            var track = R(row.Find("Track"));
            Box(track, 0, .23f, .49f, .23f, 22, -5, 0, 5);
            track.GetComponent<Image>().color = Ink;
            var reward = R(row.Find("Reward"));
            Box(reward, .48f, 0, 1, .48f, 0, 2, -184, 0);
            Text(reward.Find("Count"), 30, Cream, null, TextAlignmentOptions.Right);
            foreach (var image in reward.GetComponentsInChildren<Image>(true)) image.color = Color.white;

            var claim = R(row.Find("Claim"));
            At(claim, 1, .5f, -164, 36, 146, 72);
            PanelButton(claim, ready);
            QuestButtonColors(claim);
            Text(claim.Find("Label"), 32, White);
            var done = R(row.Find("Done"));
            At(done, 1, .5f, -164, 36, 146, 72);
            Text(done.Find("Label"), 31, C("8fc4a9"));
        }

        static void StyleLockBanner(Transform header)
        {
            var visual = header.Find("LockBanner/Visual");
            Plate(visual, Panel);
            var label = visual.GetComponentInChildren<TMP_Text>(true);
            Text(label.transform, 31, Cream, null, TextAlignmentOptions.Left);
        }

        static void StyleGemHeader(RectTransform panel)
        {
            StylePanelBase(panel);
            var header = R(panel.Find("Header"));
            Top(header, 8, 62, 30);
            Text(header.Find("Title"), 42, Cream, null, TextAlignmentOptions.Left);
            Text(header.Find("GemBalance"), 32, White, null, TextAlignmentOptions.Right);
            header.Find("GemIcon").GetComponent<Image>().color = Color.white;
            StyleLockBanner(header);
        }

        static void PanelButton(Transform target, Color background)
        {
            Plate(target, background, true);
            SkinButton(target);
            var button = target.GetComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
        }

        public static void StyleSkillPanel(RectTransform panel)
        {
            StylePanelBase(panel);
            var header = panel.Find("Header");
            Text(header.Find("Title"), 37, Cream, null, TextAlignmentOptions.Left);
            Text(header.Find("NextUnlock"), 24, Muted, null, TextAlignmentOptions.Left);
            StyleLockBanner(header);
            var toggle = header.Find("AutoCast");
            PanelButton(toggle, Tile);
            Text(toggle.Find("Label"), 32, Cream);
            var autoStyle = new SerializedObject(toggle.GetComponent<SkillAutoCastToggle>());
            Tint(autoStyle, "onColor", Cream);
            Tint(autoStyle, "offColor", Muted);
            autoStyle.ApplyModifiedPropertiesWithoutUndo();

            foreach (Transform slot in panel.Find("Slots"))
            {
                PanelButton(slot, Tile);
                Text(slot.Find("Label"), 28, White);
                Text(slot.Find("Cooldown/Time"), 26, White);
                var style = new SerializedObject(slot.GetComponent<SkillSlotChip>());
                Tint(style, "filledTint", Tile);
                Tint(style, "emptyTint", Panel);
                Tint(style, "lockedTint", Panel);
                Tint(style, "textColor", White);
                Tint(style, "dimColor", Muted);
                Tint(style, "iconTint", Color.white);
                style.ApplyModifiedPropertiesWithoutUndo();
            }

            var tabs = new SerializedObject(panel.GetComponent<SkillFamilyTabs>());
            var accents = tabs.FindProperty("familyTints");
            var strip = panel.Find("FamilyTabs");
            foreach (Transform tab in strip)
            {
                int index = tab.GetSiblingIndex();
                // Family stripes on rows use the same hue as the selected school.
                Color pastel = Color.Lerp(SkillPanelBuilder.TintOf((Onikiri.Progression.SkillFamily)index), Cream, .65f);
                accents.GetArrayElementAtIndex(index).colorValue = pastel;
                PanelButton(tab, index == 0 ? pastel : Tile);
                Text(tab.Find("Name"), 32, index == 0 ? Ink : Muted);
                Text(tab.Find("Subtitle"), 23, index == 0 ? Ink : Muted);
            }
            Tint(tabs, "selectedText", Ink);
            Tint(tabs, "unselectedText", Muted);
            Tint(tabs, "unselectedTint", Tile);
            tabs.ApplyModifiedPropertiesWithoutUndo();

            var viewport = R(panel.Find("Viewport"));
            SkillPanelBuilder.FitViewport(viewport);
            var surface = Part<Image>(viewport);
            surface.color = Color.clear;
            surface.raycastTarget = true;
            foreach (Transform row in viewport.Find("Content"))
            {
                PanelButton(row, Panel);
                Text(row.Find("Name"), 38, White, null, TextAlignmentOptions.Left);
                Text(row.Find("Value"), 29, Muted, null, TextAlignmentOptions.Left);
                Text(row.Find("Cost"), 35, Cream, null, TextAlignmentOptions.Right);
                var equip = row.Find("Equip");
                PanelButton(equip, Tile);
                Text(equip.Find("Label"), 28, Cream);
                var style = new SerializedObject(row.GetComponent<SkillButton>());
                Tint(style, "normalRowTint", Panel);
                Tint(style, "equippedRowTint", Tile);
                Tint(style, "affordableColor", Cream);
                Tint(style, "unaffordableColor", Muted);
                Tint(style, "masteredColor", Gold);
                Tint(style, "masteredRowTint", C("40392e"));
                Tint(style, "lockedColor", Muted);
                Tint(style, "lockedRowTint", C("202533"));
                Tint(style, "iconTint", Color.white);
                Tint(style, "lockedIconTint", Muted);
                style.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        public static void StyleCompanionPanel(RectTransform panel)
        {
            StyleGemHeader(panel);
            var viewport = R(panel.Find("Viewport"));
            Box(viewport, 0, 0, 1, 1, 30, 0, -30, -82);
            var content = R(viewport.Find("Content"));
            float lastBottom = 0f;
            foreach (Transform card in content)
            {
                lastBottom = Mathf.Max(lastBottom, -R(card).offsetMin.y);
                Plate(card, Panel, true);
                Text(card.Find("Name"), 36, Cream, null, TextAlignmentOptions.Left);
                Text(card.Find("Role"), 26, Muted, null, TextAlignmentOptions.Left);
                Text(card.Find("Bonus"), 29, White, null, TextAlignmentOptions.Left);
                Text(card.Find("Level"), 25, Muted, null, TextAlignmentOptions.Right);
                // Reserve a separate column so a long name cannot overlap the level.
                var name = R(card.Find("Name"));
                var level = R(card.Find("Level"));
                float actionEdge = level.offsetMax.x;
                name.offsetMax = new Vector2(actionEdge - 145f, name.offsetMax.y);
                level.anchorMin = new Vector2(1f, level.anchorMin.y);
                level.offsetMin = new Vector2(actionEdge - 140f, level.offsetMin.y);
                var action = card.Find("Action");
                StyleEquipmentAction(action, Tile);
                action.GetComponent<Button>().transition = Selectable.Transition.ColorTint;
                var style = new SerializedObject(card.GetComponent<PetRow>());
                Tint(style, "normalRowTint", Panel);
                Tint(style, "activeRowTint", Tile);
                Tint(style, "affordableColor", Cream);
                Tint(style, "unaffordableColor", Muted);
                Tint(style, "goldButtonTint", C("76501f"));
                Tint(style, "gemButtonTint", C("365476"));
                Tint(style, "lockedIconTint", C("757e92"));
                style.ApplyModifiedPropertiesWithoutUndo();
            }
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, lastBottom);
        }
    }
}
