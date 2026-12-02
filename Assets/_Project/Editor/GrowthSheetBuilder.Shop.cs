using Onikiri.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Onikiri.EditorTools
{
    public static partial class GrowthSheetBuilder
    {
        public static void StyleShopPanel(RectTransform panel)
        {
            StylePanelBase(panel);
            var header = R(panel.Find("Header"));
            Top(header, 8, 62, 30);
            Text(header.Find("Title"), 42, Cream, "소환 상점", TextAlignmentOptions.Left);
            var balance = R(header.Find("Balance"));
            Box(balance, .45f, 0, 1, 1, 0, 0, -70, 0);
            Text(balance, 33, White, null, TextAlignmentOptions.Right);
            var gem = Icon(header, "GemIcon", UiIcons.LoadItem(UiIcons.GemSprite), Color.white);
            At(gem.rectTransform, 1, .5f, -58, 22, 44, 44);
            StyleLockBanner(header);
            header.Find("LockBanner").SetAsLastSibling();

            Color paid = C("365476"), free = C("305b4e");
            var state = new SerializedObject(panel.GetComponent<ShopPanel>());
            Tint(state, "affordableColor", White);
            Tint(state, "unaffordableColor", Muted);
            Tint(state, "goldColor", Cream);
            Tint(state, "buttonTint", paid);
            Tint(state, "freeTint", free);
            Tint(state, "barTint", C("91682d"));
            state.ApplyModifiedPropertiesWithoutUndo();

            var viewport = R(panel.Find("Viewport"));
            Box(viewport, 0, 0, 1, 1, 30, 0, -30, -82);
            var surface = Part<Image>(viewport);
            surface.color = Color.clear;
            surface.raycastTarget = true;
            var content = R(viewport.Find("Content"));
            ShopPanelBuilder.FitShopRows(content);
            foreach (Transform row in content)
            {
                Plate(row, Panel, true);
                if (row.Find("Single"))
                    StyleSummonBanner(row, paid);
                else
                    StyleShopOffer(row);
            }
            StyleSummonPopups(panel.parent, paid);
        }

        static void StyleSummonBanner(Transform row, Color paid)
        {
            var well = Child(row, "IconWell");
            At(well, 0, 1, 20, -18, 128, 172);
            Plate(well, Tile);
            well.SetAsFirstSibling();
            var icon = R(row.Find("Icon"));
            At(icon, 0, 1, 32, -51, 104, 104);
            icon.GetComponent<Image>().color = Color.white;
            var title = R(row.Find("Title"));
            Box(title, 0, 1, 1, 1, 166, -60, -268, -7);
            Text(title, 39, Cream, null, TextAlignmentOptions.Left);
            var subtitle = R(row.Find("Subtitle"));
            Box(subtitle, 0, 1, 1, 1, 166, -95, -268, -58);
            Text(subtitle, 26, Muted, null, TextAlignmentOptions.Left);

            var rates = R(row.Find("Rates"));
            At(rates, 1, 1, -249, -16, 116, 62);
            PanelButton(rates, Tile);
            Label(rates, ShopPanel.RateButtonText, 29, White);
            var ad = R(row.Find("Ad"));
            At(ad, 1, 1, -125, -16, 105, 62);
            PanelButton(ad, Ink);
            Label(ad, ShopPanel.AdButtonText, 25, Muted);

            var single = R(row.Find("Single"));
            Box(single, 0, 1, .5f, 1, 166, -197, 64, -100);
            var ten = R(row.Find("Ten"));
            Box(ten, .5f, 1, 1, 1, 76, -197, -20, -100);
            StyleSummonButton(single, paid);
            StyleSummonButton(ten, paid);

            var bar = R(row.Find("SummonBar"));
            Top(bar, 211, 54, 20);
            var level = R(bar.Find(ShopPanelBuilder.SummonLevelName));
            At(level, 0, .5f, 2, 24, 211, 48);
            Text(level, 29, Cream, null, TextAlignmentOptions.Left);
            var track = R(bar.Find("Track"));
            Box(track, 0, .5f, 1, .5f, 224, -18, 0, 18);
            track.GetComponent<Image>().color = Ink;
            Text(track.Find("Text"), 25, White);
            var state = R(row.Find("State"));
            Top(state, 211, 54, 22);
            Text(state, 28, Muted, null, TextAlignmentOptions.Left);
        }

        static void StyleSummonButton(Transform action, Color paid)
        {
            PanelButton(action, paid);
            var title = R(action.Find("Title"));
            Box(title, 0, .48f, 1, 1, 5, 0, -5, -1);
            Text(title, 31, White);
            At(R(action.Find("Gem")), .5f, .5f, -53, -6, 33, 33);
            var cost = R(action.Find("Cost"));
            Box(cost, .5f, 0, 1, .5f, -12, 2, -6, 0);
            Text(cost, 32, White, null, TextAlignmentOptions.Left);
            var note = R(action.Find("Note"));
            Box(note, 0, 0, 1, .5f, 5, 2, -5, 0);
            Text(note, 25, Cream);
        }

        static void StyleShopOffer(Transform row)
        {
            Text(row.Find("Title"), 36, White, null, TextAlignmentOptions.Left);
            Text(row.Find("State"), 28, Muted, null, TextAlignmentOptions.Left);
            row.Find("Icon").GetComponent<Image>().color = Muted;
            var buy = row.Find("Buy");
            PanelButton(buy, Tile);
            Text(buy.Find("Title"), 30, White);
            Text(buy.Find("Cost"), 24, Muted);
        }

        static void StyleSummonPopups(Transform safe, Color paid)
        {
            var window = safe.Find(ShopPanelBuilder.RatePopupName + "/Window");
            Plate(window, Panel, true);
            window.Find("SakuraBranch").gameObject.SetActive(false);
            PanelButton(window.Find("Close"), Tile);
            Text(window.Find("Close/Label"), 31, White);
            Text(window.Find("Title"), 39, Cream, null, TextAlignmentOptions.Left);
            Text(window.Find("Footnote"), 27, Muted, null, TextAlignmentOptions.Left);
            foreach (string table in new[] { "YodoRates", "SkillRates" })
                foreach (var cell in window.Find(table).GetComponentsInChildren<TMP_Text>(true))
                    Text(cell.transform, 29, cell.color, null, cell.alignment);

            var result = safe.Find(ShopPanelBuilder.ResultPopupName);
            var view = result.Find("Visual");
            view.GetComponent<Image>().color = new Color(.055f, .067f, .105f, .96f);
            view.Find("NotePlate").GetComponent<Image>().color = Panel;
            PanelButton(view.Find("Confirm"), Cream);
            Text(view.Find("Confirm/Title"), 34, Ink);
            PanelButton(view.Find("Repull"), paid);
            Text(view.Find("Repull/Title"), 31, White);
            Text(view.Find("Repull/Cost"), 29, White, null, TextAlignmentOptions.Left);
            var style = new SerializedObject(result.GetComponent<GachaResultPopup>());
            Tint(style, "repullTint", paid);
            Tint(style, "textColor", White);
            Tint(style, "dimColor", Muted);
            Tint(style, "goldColor", Gold);
            style.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
