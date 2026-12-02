using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Onikiri.Battle;
using Onikiri.Core;
using Onikiri.Progression;
using Onikiri.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Onikiri.Tests.PlayMode
{
    public class GrowthSheetPlayTests
    {
        private SaveSandbox sandbox;
        private GrowthSheet sheet;
        private int priorBatch;
        private const string BatchKey = "onikiri.upgrade.batch";

        [UnitySetUp]
        public IEnumerator LoadMain()
        {
            sandbox = new SaveSandbox();
            priorBatch = PlayerPrefs.GetInt(BatchKey, -1);
            yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/Main.unity");
            yield return null;
            var session = Object.FindFirstObjectByType<GameSession>(FindObjectsInactive.Include);
            if (session) Object.DestroyImmediate(session);
            sheet = Object.FindFirstObjectByType<GrowthSheet>();
            Assert.That(sheet, Is.Not.Null);
        }

        [TearDown]
        public void Restore()
        {
            if (priorBatch < 0) PlayerPrefs.DeleteKey(BatchKey);
            else PlayerPrefs.SetInt(BatchKey, priorBatch);
            sandbox?.Dispose();
        }

        private void Click(Transform parent, string path)
        {
            var button = parent.Find(path).GetComponent<Button>();
            Assert.IsTrue(button.isActiveAndEnabled && button.IsInteractable(), path);
            button.onClick.Invoke();
        }

        [UnityTest]
        public IEnumerator QuestTabsFitTheirRowsAndRestoreAchievementScroll()
        {
            var safe = sheet.panel.parent;
            Click(safe, "QuestButton");
            yield return null;
            var window = (RectTransform)safe.Find("QuestPanel/Window");
            var scroll = window.GetComponent<ScrollRect>();
            var tabs = window.Find("Tabs");
            Assert.IsTrue(window.gameObject.activeInHierarchy);

            foreach (var kind in new[] { QuestKind.Daily, QuestKind.Repeat })
            {
                Click(tabs, kind == QuestKind.Daily ? "Tab0" : "Tab1");
                Canvas.ForceUpdateCanvases();
                var page = (RectTransform)scroll.content.Find(kind + "Page");
                var last = (RectTransform)page.GetChild(page.childCount - 1);
                float lastBottom = -last.anchoredPosition.y + last.rect.height;
                float cap = ((RectTransform)window.parent).rect.height * (window.anchorMax.y - window.anchorMin.y);
                float chrome = scroll.viewport.offsetMin.y - scroll.viewport.offsetMax.y;
                Assert.AreEqual(lastBottom, scroll.content.rect.height, 1f, kind.ToString());
                Assert.AreEqual(Mathf.Min(lastBottom, cap - chrome), scroll.viewport.rect.height, 1f);
            }

            Click(tabs, "Tab2");
            Canvas.ForceUpdateCanvases();
            scroll.verticalNormalizedPosition = 0;
            float saved = scroll.content.anchoredPosition.y;
            Assert.Greater(saved, 0f);
            Click(tabs, "Tab0");
            Click(tabs, "Tab2");
            Canvas.ForceUpdateCanvases();
            Assert.AreEqual(saved, scroll.content.anchoredPosition.y, 1f);
        }

        [UnityTest]
        public IEnumerator SkillListFillsThePanelAndEndsAtTheLastRow()
        {
            var safe = sheet.panel.parent;
            Click(safe, "BottomTabBar/Tab1");
            yield return null;
            var panel = (RectTransform)safe.Find("SkillPanel");
            var scroll = panel.GetComponent<ScrollRect>();
            var tabs = panel.GetComponent<SkillFamilyTabs>();
            Canvas.ForceUpdateCanvases();

            var navCorners = new Vector3[4];
            ((RectTransform)safe.Find("BottomTabBar")).GetWorldCorners(navCorners);
            var viewportCorners = new Vector3[4];
            foreach (float extraHeight in new[] { 0f, 240f })
            {
                panel.offsetMax = new Vector2(panel.offsetMax.x, extraHeight);
                Canvas.ForceUpdateCanvases();
                scroll.viewport.GetWorldCorners(viewportCorners);
                Assert.That(viewportCorners[0].y, Is.EqualTo(navCorners[1].y).Within(1f));
            }

            for (int i = 0; i < tabs.TabCount; i++)
            {
                tabs.Select(i);
                float lastBottom = 0f;
                foreach (RectTransform row in scroll.content)
                    if (row.gameObject.activeSelf) lastBottom = Mathf.Max(lastBottom, -row.offsetMin.y);
                Assert.That(lastBottom, Is.GreaterThan(0f));
                Assert.That(scroll.content.rect.height, Is.EqualTo(lastBottom).Within(.1f));
            }
        }

        [UnityTest]
        public IEnumerator ShortCompanionListReturnsUnusedHeightToBattle()
        {
            var safe = sheet.panel.parent;
            Click(safe, "BottomTabBar/Tab3");
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            var pet = (RectTransform)safe.Find("PetPanel");
            var list = pet.GetComponent<ScrollRect>();
            Assert.That(list.viewport.rect.height, Is.LessThanOrEqualTo(list.content.rect.height + 1f));
            Assert.That(sheet.battle.anchorMin.y, Is.EqualTo(pet.anchorMax.y).Within(.0001f));
            Assert.That(sheet.battle.offsetMin.y, Is.EqualTo(0f));
            Click(safe, "BottomTabBar/Tab0");
            yield return null;
            yield return null;
            Assert.That(sheet.battle.anchorMin.y, Is.EqualTo(GrowthSheet.ExpandedTop).Within(.0001f));
        }

        [UnityTest]
        public IEnumerator PartialPurchaseMatchesDisplayedPriceInBothLayouts()
        {
            var selector = sheet.batch.transform;
            Click(selector, "Trigger");
            Click(selector, "Options/Batch_100");
            Assert.AreEqual(100, UpgradeBatchSelector.Current);
            Assert.IsFalse(selector.Find("Options").gameObject.activeSelf);
            var upgrades = UpgradeSystem.Instance;
            upgrades.DebugResetLevels();
            var attack = upgrades.GetTrack(UpgradeSystem.AttackPowerId);
            var row = sheet.viewport.transform.Find("Content/EnhancePage/Upgrade0");
            foreach (bool compact in new[] { false, true })
            {
                sheet.SetCompact(compact);
                yield return null;
                var balance = attack.CostOfNextLevels(3) + BigDouble.FromDouble(1);
                var cost = attack.CostOfNextLevels(3);
                var wallet = PlayerWallet.Instance;
                wallet.SetBalance(balance, balance);
                var view = compact ? sheet.quick.transform.Find("Quick0") : row;
                Assert.AreEqual(NumberFormatter.Format(cost), view.Find("Cost").GetComponent<TMP_Text>().text);
                int before = attack.Level;
                var purchase = compact ? view.GetComponent<Button>() : view.Find("Purchase").GetComponent<Button>();
                Assert.IsTrue(purchase.IsInteractable());
                purchase.onClick.Invoke();
                Assert.AreEqual(before + 3, attack.Level);
                Assert.AreEqual(1, wallet.Gold.ToDouble(), .0001);
                Assert.IsFalse(purchase.IsInteractable());
            }
        }

        [UnityTest]
        public IEnumerator SpawnedEnemiesStayOnTheMovingGroundInBothSheetPositions()
        {
            var stage = Object.FindFirstObjectByType<BattleStageLayout>();
            var spawner = Object.FindFirstObjectByType<EnemySpawner>();
            Object.FindFirstObjectByType<PlayerCombat>().enabled = false;
            SkillSystem.Instance.enabled = false;
            spawner.ClearField();
            spawner.ResumeSpawning();
            for (int frame = 0; frame < 10 && spawner.Active.Count == 0; frame++) yield return null;
            Assert.That(spawner.Active.Count, Is.GreaterThan(0), "Expected a normal field spawn");
            var mob = spawner.Active[0];
            Assert.IsFalse(mob.IsBoss);
            float expandedGround = stage.GroundY;

            sheet.SetCompact(true);
            // The layout moves the shared ground in LateUpdate. Observe the enemy after its next Update.
            yield return null;
            yield return null;
            Assert.That(Mathf.Abs(stage.GroundY - expandedGround), Is.GreaterThan(.1f));
            AssertAtGround(mob, stage);

            var boss = spawner.SpawnBoss(mob.Definition, BigDouble.FromDouble(1000),
                BigDouble.Zero, BigDouble.Zero, 1.6f, Color.white, 0, false);
            foreach (bool compact in new[] { false, true, false })
            {
                sheet.SetCompact(compact);
                yield return null;
                yield return null;
                AssertAtGround(mob, stage);
                AssertAtGround(boss, stage);
            }
            Assert.That(stage.GroundY, Is.EqualTo(expandedGround).Within(.001f));
        }

        private static void AssertAtGround(Enemy enemy, BattleStageLayout stage)
        {
            Assert.IsTrue(enemy.IsAlive);
            float feet = enemy.transform.position.y + enemy.Definition.artBottomOffset * enemy.transform.localScale.y;
            Assert.That(feet - stage.GroundY, Is.EqualTo(enemy.Definition.hoverHeight).Within(.001f),
                "The same enemy must keep its authored height above the moving ground.");
        }

        [UnityTest]
        public IEnumerator HandleDragDoesNotTakeListDragAndRestoresTab()
        {
            var intro = GameObject.Find("UI Canvas/IntroOverlay");
            if (intro) intro.SetActive(false);
            var popup = Object.FindFirstObjectByType<OfflineRewardPopup>(FindObjectsInactive.Include);
            if (popup) popup.Hide();
            var list = sheet.viewport.GetComponentInParent<ScrollRect>();
            Canvas.ForceUpdateCanvases();
            var name = (RectTransform)list.content.Find("EnhancePage/Upgrade0/Name");
            var ray = new PointerEventData(EventSystem.current)
                { position = RectTransformUtility.WorldToScreenPoint(null,name.TransformPoint(name.rect.center)) };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(ray,hits);
            Assert.IsNotEmpty(hits);
            Assert.AreSame(list.gameObject, ExecuteEvents.GetEventHandler<IDragHandler>(hits[0].gameObject));
            Assert.AreSame(list.gameObject, ExecuteEvents.GetEventHandler<IDragHandler>(sheet.viewport.transform.Find("Content/EnhancePage/Upgrade0/Purchase").gameObject));
            Assert.AreSame(sheet.gameObject, ExecuteEvents.GetEventHandler<IDragHandler>(sheet.gameObject));
            sheet.pages.Select(1);
            Click(sheet.batch.transform, "Trigger");
            var e = new PointerEventData(EventSystem.current) { pressPosition = new Vector2(0,320), position = new Vector2(0,120) };
            sheet.OnBeginDrag(e);
            sheet.OnEndDrag(e);
            Assert.IsTrue(sheet.Compact && sheet.quick.activeInHierarchy);
            Assert.IsFalse(sheet.viewport.activeInHierarchy);
            Assert.IsFalse(sheet.batch.transform.Find("Options").gameObject.activeSelf);
            sheet.OnPointerClick(new PointerEventData(EventSystem.current));
            Assert.IsFalse(sheet.Compact);
            Assert.AreEqual(1,sheet.pages.SelectedIndex);
            Assert.IsTrue(list.content.Find("GrowthPage").gameObject.activeInHierarchy);
            var toggle = sheet.panel.Find("SkillDock/AutoCast").GetComponent<Button>();
            bool auto = SkillSystem.Instance.AutoCast;
            toggle.onClick.Invoke();
            Assert.AreEqual(!auto,SkillSystem.Instance.AutoCast);
            yield return null;
        }
    }
}
