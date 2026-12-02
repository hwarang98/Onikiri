using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Onikiri.UI;

namespace Onikiri.EditorTools
{
    // Applies to the existing wired Main scene and also runs after a full combat-content rebuild.
    public static partial class GrowthSheetBuilder
    {
        const string Fonts = "Assets/_Project/Art/Fonts/";
        static TMP_FontAsset font;
        static Sprite frame;
        static Color C(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out var c) ? c : Color.white;
        static readonly Color Ink = C("191c28"), Panel = C("262b3c"), Tile = C("30364a"),
            Cream = C("efe2c2"), Muted = C("a1acc0"), White = C("eef0f6"), Gold = C("e6b13e");
        static RectTransform R(Transform t) => (RectTransform)t;
        static RectTransform Child(Transform parent, string name)
        {
            var t = parent.Find(name);
            if (!t) { t = new GameObject(name, typeof(RectTransform)).transform; t.SetParent(parent, false); }
            return R(t);
        }
        static T Part<T>(Transform t) where T : Component =>
            t.TryGetComponent<T>(out var component) ? component : t.gameObject.AddComponent<T>();
        static void Box(RectTransform t, float ax, float ay, float bx, float by,
                        float left, float bottom, float right, float top)
        {
            t.anchorMin = new Vector2(ax,ay); t.anchorMax = new Vector2(bx,by);
            t.pivot = new Vector2(.5f,.5f);
            t.offsetMin = new Vector2(left,bottom); t.offsetMax = new Vector2(right,top);
        }
        static void Top(RectTransform t, float y, float h, float pad=0) =>
            Box(t,0,1,1,1,pad,-y-h,-pad,-y);
        static void At(RectTransform t, float ax, float ay, float x, float y, float w, float h) =>
            Box(t,ax,ay,ax,ay,x,y-h,x+w,y);
        static Image Plate(Transform t, Color color, bool hit=false)
        {
            var image = Part<Image>(t); image.sprite = frame; image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = .55f; image.color = color; image.raycastTarget = hit;
            return image;
        }
        static void SkinButton(Transform t)
        {
            var button = Part<Button>(t);
            button.targetGraphic = t.GetComponent<Image>();
            var colors = ColorBlock.defaultColorBlock;
            colors.highlightedColor = Color.white; colors.pressedColor = C("bbb9ba"); colors.disabledColor = Color.white;
            button.colors = colors;
        }
        static TMP_Text Text(Transform t, float size, Color c, string value=null,
                             TextAlignmentOptions align=TextAlignmentOptions.Center)
        {
            var label = t.GetComponent<TMP_Text>() ?? t.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font; label.fontSharedMaterial = font.material; label.fontSize = size;
            label.enableAutoSizing = true; label.fontSizeMax = size; label.fontSizeMin = size*.78f;
            label.color=c; label.fontStyle = FontStyles.Normal; label.alignment = align; label.margin = Vector4.zero;
            label.characterSpacing = 0; label.wordSpacing = 0;
            label.textWrappingMode = TextWrappingModes.NoWrap; label.overflowMode = TextOverflowModes.Ellipsis;
            label.raycastTarget = false; if (value != null) label.text = value;
            return label;
        }
        static TMP_Text Label(Transform t, string value, float size, Color c)
        {
            var rt = Child(t,"Label"); Box(rt,0,0,1,1,3,0,-3,0);
            var l=Text(rt,size,c,value); l.color=c; return l;
        }
        static Sprite Glyph(string id) => UiGlyphBuilder.Load(id);
        static Image Icon(Transform parent, string name, Sprite sprite, Color tint)
        {
            var image = Part<Image>(Child(parent,name)); image.type = Image.Type.Simple;
            image.sprite=sprite; image.color=tint; image.preserveAspect=true; image.raycastTarget=false;
            return image;
        }
        static TMP_FontAsset LoadFont()
        {
            const string path=Fonts+"OnikiriSans SDF.asset";
            var asset=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset) return asset;
            var face=AssetDatabase.LoadAssetAtPath<Font>(Fonts+"OnikiriSans.ttf");
            asset=TMP_FontAsset.CreateFontAsset(face,48,5,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic);
            asset.name="OnikiriSans SDF";
            var chars=new string((System.IO.File.ReadAllText("Assets/_Project/Data/UIStrings.txt")
                +"내리기올리기공격속도명중우편출석뽑기순위임무자동시전준비중오의▼▲0123456789%+×→ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz").Distinct().ToArray());
            asset.TryAddCharacters(chars,out _);
            AssetDatabase.CreateAsset(asset,path);
            asset.material.name=asset.name+" Material"; AssetDatabase.AddObjectToAsset(asset.material,asset);
            foreach(var atlas in asset.atlasTextures) if(atlas) { atlas.name=asset.name+" Atlas"; AssetDatabase.AddObjectToAsset(atlas,asset); }
            EditorUtility.SetDirty(asset); AssetDatabase.SaveAssets();
            return asset;
        }
        static void Ref(SerializedObject so,string key,Object value) => so.FindProperty(key).objectReferenceValue=value;
        static void Tint(SerializedObject so,string key,Color value) => so.FindProperty(key).colorValue=value;

        internal static void LinkOverlayPanels(GrowthSheet sheet)
        {
            var safe = sheet.panel.parent;
            sheet.otherPanels = new[] { "SkillPanel", "EquipmentPanel", "PetPanel", "ShopPanel", "StatsPanel", "RegionSelectPanel" }
                .Select(name => R(safe.Find(name))).ToArray();
            LinkContentSizedLists(sheet);
        }

        public static void Build()
        {
            font=LoadFont(); frame=Glyph("sheet_frame");
            var panel=R(MainSceneBuilder.FindBand("GrowthPanel")); var safe=panel.parent;
            var viewport=R(panel.Find("Viewport")); var tabs=R(panel.Find("TopTabBar"));
            var batch=R(panel.Find("BatchRow")); var level=R(panel.Find("LevelHeader"));
            var backdrop=R(safe.Find("PanelBackdrop")); var battle=R(safe.Find("BattleArea"));
            var exp=R(safe.Find("ExpStrip"));
            panel.anchorMax=new Vector2(1,GrowthSheet.ExpandedTop);
            backdrop.anchorMax=panel.anchorMax; backdrop.GetComponent<Image>().color=Ink;
            backdrop.Find("SakuraBranch").gameObject.SetActive(false);
            battle.anchorMin=new Vector2(0,GrowthSheet.ExpandedTop); battle.anchorMax=new Vector2(1,.94f);
            var h=Child(panel,"SheetHandle"); At(h,.5f,1,-120,40,240,54);
            Plate(h,Tile,true); var handleLabel=Label(h,"▼  내리기",26,White);
            var sheet=Part<GrowthSheet>(h);
            sheet.panel=panel; sheet.backdrop=backdrop; sheet.battle=battle; sheet.exp=exp; sheet.level=level;
            sheet.home=Part<CanvasGroup>(panel); sheet.handleText=handleLabel;
            LinkOverlayPanels(sheet);
            sheet.viewport=viewport.gameObject; sheet.tabs=tabs.gameObject; sheet.batch=batch.gameObject;
            sheet.pages=tabs.GetComponent<GrowthPanelTabs>();
            BuildDock(panel,safe);
            Top(level,119,78,30); Plate(level,Panel,true);
            var lv=R(level.Find("Label")); Box(lv,0,0,1,1,21,12,-280,3);
            Text(lv,34,White,null,TextAlignmentOptions.Left);
            var up=R(level.Find("LevelUpButton")); At(up,1,.5f,-246,31,231,62);
            Plate(up,C("c44c48"),true); SkinButton(up); Label(up,"레벨업",34,White);
            exp.anchorMin=new Vector2(0,GrowthSheet.ExpandedTop); exp.anchorMax=new Vector2(1,GrowthSheet.ExpandedTop);
            exp.offsetMin=new Vector2(52,-195); exp.offsetMax=new Vector2(-295,-185);
            exp.GetComponent<Image>().color=C("0e1018"); exp.Find("Fill").GetComponent<Image>().color=Cream;
            Top(tabs,207,75,25);
            var tabSo=new SerializedObject(sheet.pages); Tint(tabSo,"selectedText",C("2a271f"));
            Tint(tabSo,"selectedTint",Cream); Tint(tabSo,"unselectedText",Muted); Tint(tabSo,"unselectedTint",Tile);
            tabSo.ApplyModifiedPropertiesWithoutUndo();
            foreach(Transform tab in tabs) {
                bool selected=tab.GetSiblingIndex()==0;
                Plate(tab,selected?Cream:Tile,true); SkinButton(tab);
                Label(tab,tab.Find("Label").GetComponent<TMP_Text>().text,37,selected?Ink:Muted);
                var badge=tab.Find("Badge"); if(badge) At(R(badge),1,1,-24,-4,18,18);
            }
            viewport.offsetMax=new Vector2(0,-288);
            // The buy button occupies only the right edge. Swipes on the rest of a row must still hit the ScrollRect.
            var listSurface=Part<Image>(viewport);
            listSurface.color=Color.clear;
            listSurface.raycastTarget=true;
            var enhance=R(viewport.Find("Content/EnhancePage"));
            BuildRows(enhance,panel,out var quick); sheet.quick=quick.gameObject;
            BuildMenu(batch,viewport,enhance);
            h.SetAsLastSibling();
            BuildHud(safe);
            var nav=safe.Find("BottomTabBar");
            sheet.navMarks=Enumerable.Range(0,5).Select(i=>nav.Find("Tab"+i+"/ActiveMark").gameObject).ToArray();
            EditorUtility.SetDirty(sheet);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
        }

        public static void StyleEquipmentPanel(RectTransform panel)
        {
            StyleGemHeader(panel);

            var tabs = R(panel.Find("Tabs"));
            Top(tabs, 80, 64, 24);
            var tabStyle = new SerializedObject(panel.GetComponent<ForgePanelTabs>());
            Tint(tabStyle, "selectedText", Ink);
            Tint(tabStyle, "selectedTint", Cream);
            Tint(tabStyle, "unselectedText", Muted);
            Tint(tabStyle, "unselectedTint", Tile);
            tabStyle.ApplyModifiedPropertiesWithoutUndo();
            foreach (Transform tab in tabs)
            {
                bool selected = tab.GetSiblingIndex() == 0;
                Plate(tab, selected ? Cream : Tile, true);
                SkinButton(tab);
                Text(tab.Find("Label"), 34, selected ? Ink : Muted);
            }

            var viewport = R(panel.Find("Viewport"));
            Box(viewport, 0, 0, 1, 1, 30, 0, -30, -158);
            var page = viewport.Find("Content/EquipmentPage");
            foreach (Transform card in page)
                StyleEquipmentCard(card);
        }

        static void StyleEquipmentCard(Transform card)
        {
            var temper = C("76501f");
            var grade = C("365476");
            var style = new SerializedObject(card.GetComponent<EquipmentRow>());
            Tint(style, "normalRowTint", Panel);
            Tint(style, "masteredRowTint", C("40392e"));
            Tint(style, "lockedRowTint", Panel);
            Tint(style, "affordableColor", White);
            Tint(style, "unaffordableColor", C("b9c2d1"));
            Tint(style, "lockedColor", Muted);
            Tint(style, "masteredColor", Gold);
            Tint(style, "iconTint", Color.white);
            Tint(style, "lockedIconTint", Muted);
            Tint(style, "temperButtonTint", temper);
            Tint(style, "gradeButtonTint", grade);
            style.ApplyModifiedPropertiesWithoutUndo();

            Plate(card, Panel, true);
            var well = Child(card, "IconWell");
            At(well, 0, 1, 20, -16, 108, 100);
            Plate(well, Tile);
            well.SetAsFirstSibling();
            At(R(card.Find("Icon")), 0, 1, 34, -26, 80, 80);
            card.Find("Icon").GetComponent<Image>().preserveAspect = true;

            var name = R(card.Find("Grade"));
            Box(name, 0, 1, .58f, 1, 146, -71, 0, -13);
            Text(name, 39, White, null, TextAlignmentOptions.Left);
            var slot = R(card.Find("Slot"));
            Box(slot, 0, 1, .58f, 1, 146, -117, 0, -69);
            Text(slot, 28, Muted, null, TextAlignmentOptions.Left);
            var stat = R(card.Find("Stat"));
            Box(stat, .58f, 1, 1, 1, 4, -71, -24, -13);
            Text(stat, 34, White, null, TextAlignmentOptions.Right);
            var level = R(card.Find("Level"));
            Box(level, .58f, 1, 1, 1, 4, -117, -24, -69);
            Text(level, 28, Muted, null, TextAlignmentOptions.Right);

            StyleEquipmentAction(card.Find("Temper"), temper);
            StyleEquipmentAction(card.Find("GradeUp"), grade);
        }

        static void StyleEquipmentAction(Transform action, Color tint)
        {
            Plate(action, tint, true);
            SkinButton(action);
            var button = action.GetComponent<Button>();
            var colors = button.colors;
            colors.disabledColor = C("878d99");
            button.colors = colors;
            Text(action.Find("Title"), 35, White);
            Text(action.Find("Cost"), 28, Cream);
        }

        static void BuildDock(Transform panel,Transform safe)
        {
            var dock=Child(panel,"SkillDock"); Top(dock,0,110); Plate(dock,C("202533"));
            for(int i=0;i<4;i++) {
                string name="Slot"+i;var slot=dock.Find(name);
                if(!slot) {slot=Object.Instantiate(safe.Find("SkillPanel/Slots/"+name),dock,false);slot.name=name;}
                At(R(slot),0,.5f,32+i*127,43,99,86); Plate(slot,Tile);
                var so=new SerializedObject(slot.GetComponent<SkillSlotChip>());
                Ref(so,"button",null); Ref(so,"label",null); Tint(so,"filledTint",Tile);
                Tint(so,"iconTint",Color.white); Tint(so,"emptyTint",Panel);Tint(so,"lockedTint",Panel);
                so.ApplyModifiedPropertiesWithoutUndo();
                slot.Find("Label").gameObject.SetActive(false);
                var button=slot.GetComponent<Button>(); if(button)button.enabled=false;
                var icon=R(slot.Find("Icon"));Box(icon,0,0,1,1,9,7,-9,-7);
                var cd=R(slot.Find("Cooldown"));Box(cd,0,0,1,1,0,0,0,0);
                var time=R(cd.Find("Time"));Box(time,0,0,1,1,2,1,-2,-4);Text(time,25,White,null,TextAlignmentOptions.Bottom);
            }
            var auto=dock.Find("AutoCast");
            if(!auto) {auto=Object.Instantiate(safe.Find("SkillPanel/Header/AutoCast"),dock,false);auto.name="AutoCast";}
            Box(R(auto),.60f,.5f,1,.5f,0,-31,-32,31);
            Plate(auto,Panel,true); SkinButton(auto);
            var autoLabel=Label(auto,"자동 시전",32,White);
            Box(autoLabel.rectTransform,0,0,1,1,3,0,-110,0);
            var track=Child(auto,"Switch"); At(track,1,.5f,-103,20,83,40); Plate(track,C("bc4c4c"));
            var thumb=Child(track,"Thumb"); At(thumb,1,.5f,-33,14,27,28); Plate(thumb,Cream);
            var toggle=new SerializedObject(auto.GetComponent<SkillAutoCastToggle>());
            Ref(toggle,"switchTrack",track.GetComponent<Image>());Ref(toggle,"thumb",thumb);
            toggle.FindProperty("onText").stringValue="자동 시전";toggle.FindProperty("offText").stringValue="자동 시전";
            toggle.ApplyModifiedPropertiesWithoutUndo();
            var bar=Child(dock,"Divider");At(bar,.55f,.5f,0,30,3,60);Plate(bar,Tile);
        }

        static void BuildRows(RectTransform page,RectTransform panel,out RectTransform quick)
        {
            quick=Child(panel,"QuickTrain");Top(quick,180,75,22);
            float y=3;
            foreach(Transform t in page) {
                if(t.name.StartsWith("Category")) {
                    if(t.name=="Category0") { t.gameObject.SetActive(false);continue; }
                    Top(R(t),y,43,34); Text(t.Find("Label"),29,Muted,null,TextAlignmentOptions.Left);
                    y+=48;continue;
                }
                var upgrade=t.GetComponent<UpgradeButton>(); if(!upgrade) continue;
                int index=new SerializedObject(upgrade).FindProperty("trackIndex").intValue;
                Top(R(t),y,105,27);y+=115;
                StyleRow(t,index,false);
                int q=index==0?0:index==1?1:index==9?2:-1;
                if(q<0) continue;
                string name="Quick"+index;
                var clone=quick.Find(name);
                if(!clone){clone=Object.Instantiate(t,quick,false);clone.name=name;}
                Box(R(clone),q/3f,0,(q+1)/3f,1,5,0,-5,0);
                StyleRow(clone,index,true);
            }
            page.sizeDelta=new Vector2(0,y);
            page.GetComponent<ScrollPageMemory>().SetPageHeight(y);
            R(page.parent).sizeDelta=new Vector2(0,y);
            quick.gameObject.SetActive(false);
        }

        static void StyleRow(Transform t,int index,bool quick)
        {
            string[] glyphs={"sheet_blade","sheet_speed","sheet_crit"};
            string id=index<glyphs.Length?glyphs[index]:index==9?"sheet_aim":null;
            var icon=R(t.Find("Icon"));
            if(id!=null) Icon(t,"Icon",Glyph(id),Color.white);
            At(icon,0,.5f,14,39,78,78);
            var bg=Plate(t,Panel,quick); var original=t.GetComponent<Button>();
            var price=Child(t,"Purchase"); var plate=Plate(price,Gold,true);
            var coin=Icon(price,"Coin",Glyph("sheet_coin"),Color.white);
            var name=R(t.Find("Name"));var cost=R(t.Find("Cost"));var value=R(t.Find("Value"));
            var button=quick?original:Part<Button>(price);
            if(!quick){original.enabled=false; Box(price,1,0,1,1,-242,14,-14,-14);
                At(coin.rectTransform,0,.5f,12,20,40,40);
                Box(cost,1,0,1,1,-188,16,-19,-16);
                Box(name,0,.5f,1,1,108,0,-250,-3);Box(value,0,0,1,.5f,108,2,-248,4);
                Text(name,34,White,null,TextAlignmentOptions.Left);
                Text(value,29,Muted,null,TextAlignmentOptions.Left);
                Text(cost,32,Ink);SkinButton(price);
            } else {
                original.enabled=true; Box(price,0,0,1,1,0,0,0,0);price.SetAsFirstSibling();
                plate.raycastTarget=false; coin.gameObject.SetActive(false);
                icon.gameObject.SetActive(false);value.gameObject.SetActive(false);
                Box(name,0,.48f,1,1,3,0,-3,-1);Box(cost,0,0,1,.52f,3,0,-3,0);
                Text(name,27,Ink);Text(cost,30,Ink);SkinButton(t);button.targetGraphic=plate;
                var nested=price.GetComponent<Button>();if(nested)nested.enabled=false;
            }
            cost.SetAsLastSibling();
            var so=new SerializedObject(t.GetComponent<UpgradeButton>());
            Ref(so,"button",button);Ref(so,"purchasePlate",plate);Ref(so,"coin",coin);Ref(so,"rowBackground",bg);
            Tint(so,"masteredRowTint",Panel);Tint(so,"lockedRowTint",Ink);
            Tint(so,"lockedColor",Muted);Tint(so,"affordableColor",White);Tint(so,"masteredColor",Cream);
            so.FindProperty("shortName").stringValue=index==0?"공격력":index==1?"공격 속도":"";
            so.FindProperty("compact").boolValue=quick;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void BuildMenu(RectTransform batch,RectTransform viewport,RectTransform enhance)
        {
            Top(batch,287,55,32);batch.SetAsLastSibling();
            var title=Child(batch,"Section");Box(title,0,0,1,1,9,0,-220,0);
            Text(title,31,Muted,"공격",TextAlignmentOptions.Left);
            var options=Child(batch,"Options");Box(options,0,0,1,1,0,0,0,0);
            var shield=Child(options,"Dismiss");Box(shield,0,0,1,1,-2000,-4000,2000,4000);
            var shieldImage=Part<Image>(shield);shieldImage.color=Color.clear;shieldImage.raycastTarget=true;
            var dismiss=Part<Button>(shield);dismiss.transition=Selectable.Transition.None;
            var selector=batch.GetComponent<UpgradeBatchSelector>();
            UnityEditor.Events.UnityEventTools.RemovePersistentListener(dismiss.onClick,selector.CloseMenu);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(dismiss.onClick,selector.CloseMenu);
            int i=0;
            foreach(int n in new[]{1,10,100}) {
                var choice=batch.Find("Batch_"+n) ?? options.Find("Batch_"+n);
                choice.SetParent(options,false);
                At(R(choice),1,0,-178,-3-i*69,178,69);i++;
                Plate(choice,Tile,true);SkinButton(choice);Label(choice,"×"+n,32,White);
            }
            var trigger=Child(batch,"Trigger");At(trigger,1,.5f,-178,27,178,54);
            Plate(trigger,Tile,true);SkinButton(trigger);var triggerLabel=Label(trigger,"×1  ▼",31,White);
            var so=new SerializedObject(selector);
            Ref(so,"menuButton",trigger.GetComponent<Button>());Ref(so,"menuOptions",options.gameObject);Ref(so,"menuLabel",triggerLabel);
            Ref(so,"sectionTitle",title.GetComponent<TMP_Text>());Ref(so,"scroll",viewport.GetComponentInParent<ScrollRect>());
            Ref(so,"enhance",enhance);
            Tint(so,"selectedTint",Gold);Tint(so,"selectedText",Ink);Tint(so,"unselectedTint",Panel);Tint(so,"unselectedText",White);
            so.ApplyModifiedPropertiesWithoutUndo();
            options.gameObject.SetActive(false);
            var inset=new SerializedObject(batch.GetComponent<ScrollViewportInset>());
            inset.FindProperty("inset").floatValue=59;inset.ApplyModifiedPropertiesWithoutUndo();
        }

        static void BuildHud(Transform safe)
        {
            var hud=R(safe.Find("TopBar")); hud.anchorMin=new Vector2(0,.94f);
            Plate(hud.Find("Chrome"),Ink);Plate(hud.Find("BottomEdge"),C("10121a"));
            var portrait=R(hud.Find("PortraitButton"));At(portrait,0,.5f,22,42,98,84);
            Plate(portrait,Panel,true);
            var tray=R(hud.Find("CurrencyTray")); Box(tray,.18f,.5f,.79f,.5f,0,-29,0,29);
            Plate(tray,Panel); Icon(tray,"GoldIcon",Glyph("sheet_coin"),Color.white);
            foreach(var t in tray.GetComponentsInChildren<TMP_Text>(true))
                Text(t.transform,33,White,null,TextAlignmentOptions.Left);
            var settings=R(hud.Find("SettingsButton"));At(settings,1,.5f,-92,34,70,68);Plate(settings,Tile,true);
            var stage=R(hud.Find("StageButton"));At(stage,.50f,0,-172,-16,324,69);Plate(stage,Panel,true);
            Text(stage.Find("StageLabel"),30,White);
            var boss=R(safe.Find("BattleArea/BossChallenge"));At(boss,.5f,1,-144,-95,288,67);
            Plate(boss,C("993e38"),true);Text(boss.Find("Label"),32,White);
            var quota=R(safe.Find("BattleArea/BossQuota"));At(quota,.5f,1,-144,-95,288,67);
            var card=R(safe.Find("GuideQuestCard"));At(card,1,.94f,-316,-16,305,137);Plate(card,Panel,true);
            var tag=R(card.Find("Action"));Box(tag,0,.65f,1,1,12,0,-6,0);
            Text(tag,26,Gold,null,TextAlignmentOptions.Left);
            var detail=R(card.Find("Detail"));Box(detail,0,.34f,1,.68f,12,0,-8,0);
            Text(detail,29,White,null,TextAlignmentOptions.Left);
            var claim=R(card.Find("Claim"));At(claim,1,0,-111,44,101,39);
            Plate(claim,Gold,true);SkinButton(claim);Label(claim,"받기",25,Ink);
            var nav=safe.Find("BottomTabBar");Plate(nav,Ink);
            var icons=new[]{UiGlyphBuilder.Person,"sheet_scroll","sheet_katana",UiGlyphBuilder.Paw,null};
            var accent=new[]{"dae1ef","9bbcff","edc571","e9b695","70d4ff"};
            for(int i=0;i<5;i++) {
                var tab=nav.Find("Tab"+i);Plate(tab,Panel,true);SkinButton(tab);
                var so=new SerializedObject(tab.GetComponent<LockedTab>());
                Tint(so,"unlockedBackground",Panel);Tint(so,"lockedBackground",Ink);
                Tint(so,"unlockedColor",C(accent[i]));Tint(so,"lockedColor",Muted);
                if(i==1)so.FindProperty("displayName").stringValue="오의";
                var sprite=i==4?UiIcons.LoadItem(UiIcons.GemSprite):Glyph(icons[i]);
                Ref(so,"normalIcon",sprite);so.ApplyModifiedPropertiesWithoutUndo();
                var mark=Child(tab,"ActiveMark"); Top(mark,0,6); Plate(mark,C("d8554a"));mark.gameObject.SetActive(i==0);
                var icon=Icon(tab,"Icon",sprite,C(accent[i]));At(icon.rectTransform,.5f,1,-28,-9,56,56);
                var label=R(tab.Find("Label"));Box(label,0,0,1,.44f,0,0,0,0);
                Text(label,30,White,i==1?"오의":null);
            }
            var rail=Child(safe,"BattleShortcuts");
            rail.SetSiblingIndex(safe.Find("QuestButton").GetSiblingIndex()+1);
            At(rail,0,.94f,17,-16,104,475);
            string[] names={"임무","우편","출석","뽑기","순위"};
            string[] glyph={"sheet_scroll","sheet_mail","sheet_calendar","sheet_summon",UiGlyphBuilder.Trophy};
            for(int i=0;i<5;i++) {
                var cell=i==0?R(safe.Find("QuestButton")):i==4?R(hud.Find("RankingButton")):Child(rail,"Item"+i);
                if(i==0)At(cell,0,.94f,17,-16,102,85);
                else if(i==4)At(cell,0,0,17,-16-i*94,102,85);
                else Top(cell,i*94,85);
                bool available=i==0||i>=3;
                Plate(cell,available?Panel:Ink,available);
                var art=Icon(cell,"Icon",Glyph(glyph[i]),available?(i==3?C("f08d80"):Cream):C("70798e"));
                At(art.rectTransform,.5f,1,-20,-7,40,40);
                var label=Label(cell,names[i],24,available?White:Muted);
                Box(label.rectTransform,0,0,1,.42f,0,1,0,0);
                if(i==3){SkinButton(cell);Part<HudShortcut>(cell).target=nav.Find("Tab4").GetComponent<Button>();}
                if(i==0 && cell.Find("Badge"))At(R(cell.Find("Badge")),1,1,-18,2,18,18);
            }
        }
    }
}
