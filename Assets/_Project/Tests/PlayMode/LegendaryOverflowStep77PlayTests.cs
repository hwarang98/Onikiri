using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Onikiri.Progression;
using Onikiri.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Onikiri.Tests.PlayMode
{
    /**
     * @brief 77단계 — 전설 넘침 줄을 **씬의 실물 판으로** 본다.
     *
     * EditMode는 문구와 판정 함수까지만 잴 수 있다. 정작 중요한 것은 노트 칸이
     * 셋뿐이라는 사실과 그 안에서의 **순서**다 - `TrimNotes`가 넘치는 줄을
     * "외 n"으로 접기 때문에, 순서가 틀리면 240파편짜리 사건이 조용히 사라진다.
     * 그것은 `Show`를 실제로 불러야만 드러난다.
     *
     * `SaveSandbox`로 실사용 세이브를 안 건드린다.
     */
    public class LegendaryOverflowStep77PlayTests
    {
        const string MainScene = "Assets/_Project/Scenes/Main.unity";

        SaveSandbox sandbox;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            sandbox = new SaveSandbox();

            yield return SceneManager.LoadSceneAsync(MainScene, LoadSceneMode.Single);
            yield return null;

            var session = Object.FindFirstObjectByType<GameSession>(FindObjectsInactive.Include);
            if (session != null) Object.DestroyImmediate(session);
        }

        [TearDown]
        public void Restore()
        {
            if (sandbox != null) sandbox.Dispose();
            sandbox = null;
        }

        static void Open(Component component)
        {
            for (var t = component.transform; t != null; t = t.parent) t.gameObject.SetActive(true);
        }

        /** 전설 둘이 다 상한 사본 - 갈 곳이 없어 파편 240 */
        static GachaSystem.PullResult LegendaryOverflow()
        {
            return new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.LegendaryBlade,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.LegendaryBlade),
                Shards = LegendaryYodoCurve.ShardsPerOverflow,
                BladeIndex = -1,
                LegendaryIndex = -1
            };
        }

        /** ★4가 한 칸 미끄러져 파편이 됐다 - 이쪽은 진짜 "등급 하락"이다 */
        static GachaSystem.PullResult Slid()
        {
            return new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.SoulRarity,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.SoulRarity),
                Shards = GachaCurve.ShardsPerOverflowRarity,
                BladeIndex = -1,
                LegendaryIndex = -1,
                Downgraded = true
            };
        }

        static GachaSystem.PullResult Plain()
        {
            return new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.ShardSmall,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.ShardSmall),
                Shards = GachaCurve.ShardsFor(GachaCurve.Outcome.ShardSmall),
                BladeIndex = -1,
                LegendaryIndex = -1
            };
        }

        static GachaResultPopup OpenPopup()
        {
            var popup = Object.FindFirstObjectByType<GachaResultPopup>(FindObjectsInactive.Include);
            Assert.IsNotNull(popup, "씬에 결과 판이 없다 - Onikiri/Build Shop Panel");
            Open(popup);
            return popup;
        }

        /** 상한에 닿은 전설은 "등급 하락"이 아니라 "전설 초과"로 적힌다 */
        [UnityTest]
        public IEnumerator CappedLegendary_ReadsAsOverflowNotDowngrade()
        {
            var popup = OpenPopup();
            yield return null;

            popup.Show(new List<GachaSystem.PullResult> { LegendaryOverflow() }, YodoSystem.Instance);
            popup.RevealAll();
            yield return null;

            var lines = popup.NoteTexts();
            Assert.AreEqual(1, lines.Count, "전설 넘침에 설명 줄이 한 줄이 아니다: " + string.Join(" | ", lines));
            Assert.AreEqual("전설 초과 · 파편 +240", lines[0]);
            Assert.IsFalse(lines[0].StartsWith(GachaResultPopup.DowngradePrefix),
                           "전설을 뽑은 순간에 '등급 하락'이 선다 - 68단계의 구분이 깨진다");
            popup.Close();
        }

        /**
         * @brief **이 변경의 핵심**: 하락 줄이 쌓여도 전설 줄이 "외 n"에 안 먹힌다.
         *
         * 전설이 상한에 닿을 무렵이면 티어도 다 차서 ★4 하락이 함께 쏟아진다 -
         * 같이 일어나는 조합이다. 칸은 셋뿐이고 넘치면 마지막이 "외 n"이 되므로
         * (`TrimNotes`), 전설 줄이 뒤에 서면 그 판에서 사라진다.
         */
        [UnityTest]
        public IEnumerator WithManySlides_TheLegendaryLineSurvivesTheTrim()
        {
            var popup = OpenPopup();
            yield return null;

            // 10연: 하락 넷 + 전설 넘침 하나 + 나머지 파편
            var ten = new List<GachaSystem.PullResult>();
            for (int i = 0; i < GachaCurve.TenPullCount; i++)
            {
                if (i < 4) ten.Add(Slid());
                else if (i == 4) ten.Add(LegendaryOverflow());
                else ten.Add(Plain());
            }

            popup.Show(ten, YodoSystem.Instance);
            popup.RevealAll();
            yield return null;

            var lines = popup.NoteTexts();
            Assert.IsNotEmpty(lines, "설명 줄이 하나도 없다");
            Assert.AreEqual("전설 초과 · 파편 +240", lines[0], string.Format(
                "전설 넘침이 맨 앞이 아니다 - 하락 줄에 밀려 \"외 n\"에 먹힌다. 지금 줄: {0}",
                string.Join(" | ", lines)));

            // 뒤 칸은 하락 줄 하나와 "외 n"이다 - 잘린다는 사실 자체는 그대로다
            Assert.LessOrEqual(lines.Count, 3, "노트 칸이 셋을 넘었다: " + string.Join(" | ", lines));
            popup.Close();
        }

        /** 두 넘침이 한 판에 같이 나와도 서로를 잡아먹지 않는다 - 각각 제 줄이다 */
        [UnityTest]
        public IEnumerator BothOverflows_GetTheirOwnLine()
        {
            var popup = OpenPopup();
            yield return null;

            var essence = new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.SoulEssence,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.SoulEssence),
                Shards = YodoCurve.ShardsPerOverflowSoul,
                BladeIndex = -1,
                LegendaryIndex = -1
            };

            popup.Show(new List<GachaSystem.PullResult> { LegendaryOverflow(), essence }, YodoSystem.Instance);
            popup.RevealAll();
            yield return null;

            var lines = popup.NoteTexts();
            Assert.AreEqual(2, lines.Count, "넘침 둘이 두 줄이 아니다: " + string.Join(" | ", lines));
            Assert.AreEqual("전설 초과 · 파편 +240", lines[0], "전설이 앞이다");
            Assert.AreEqual("혼 정수 초과 · 파편 +40", lines[1], "혼 정수가 뒤다");
            popup.Close();
        }
    }
}
