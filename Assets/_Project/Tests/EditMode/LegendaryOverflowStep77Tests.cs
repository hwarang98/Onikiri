using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Onikiri.Progression;
using Onikiri.UI;

namespace Onikiri.Tests
{
    /**
     * @brief 77단계 — 상한에 닿은 전설을 "등급 하락"이라 부르던 것 (72 §4-3).
     *
     * 68단계가 하락과 넘침을 갈랐다. **하락**은 사다리를 한 칸 내려와 다른
     * 물건이 된 것이고(★4 → 혼 정수), **넘침**은 갈 곳이 없어 파편이 된 것이다.
     * 72단계가 ★3을 "혼 정수 초과"로 고쳐 부르면서 ★5는 남겨뒀는데, ★5야말로
     * **내려올 칸이 자체가 없는** 쪽이다 - 별개 풀이라 사다리에 자리가 없다
     * (`GachaSystem.GrantLegendary`의 주석이 스스로 "넘침 값"이라 부른다).
     *
     * 그래서 전설 둘이 다 상한 사본일 때 화면에 "등급 하락 · 전설 → 파편 240"이
     * 떴다 - **전설을 뽑은 순간에 "하락"이라는 말이 서는 것이다.**
     */
    public class LegendaryOverflowStep77Tests
    {
        const string CharsetPath = "Assets/_Project/Data/FontCharset.txt";
        const string StringsPath = "Assets/_Project/Data/UIStrings.txt";

        static GachaSystem.PullResult LegendaryOverflow()
        {
            return new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.LegendaryBlade,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.LegendaryBlade),
                Shards = LegendaryYodoCurve.ShardsPerOverflow,
                BladeIndex = -1,
                LegendaryIndex = -1,
                Downgraded = false
            };
        }

        /** 넘침 줄은 하락 줄과 **다른 말**이어야 한다 - 72단계가 ★3에 세운 규칙 그대로 */
        [Test]
        public void LegendaryOverflowNote_IsNotTheDowngradeLine()
        {
            string note = GachaResultPopup.LegendaryOverflowNote(LegendaryYodoCurve.ShardsPerOverflow);
            Assert.AreEqual("전설 초과 · 파편 +240", note);
            Assert.IsFalse(note.StartsWith(GachaResultPopup.DowngradePrefix),
                           "전설 넘침에 '등급 하락'이 붙는다 - 68단계의 구분이 깨진다");
        }

        /**
         * @brief **이 결함을 닫는 조건**: 상한에 닿은 전설에 하락 깃발이 안 선다.
         *
         * 깃발이 다시 `true`가 되면 `Show`의 첫 분기가 잡아 "등급 하락 · 전설 →
         * 파편 240"을 그대로 되살린다. 곡선을 통해 실제 부여 경로를 돌려 잰다 -
         * 문구만 고치고 깃발을 두면 여기서 걸린다.
         */
        [Test]
        public void ACappedLegendary_IsAnOverflowNotADowngrade()
        {
            Assert.IsTrue(GachaResultPopup.IsLegendaryOverflow(LegendaryOverflow()),
                          "갈 곳 없는 전설 -> 파편 240은 넘침이다");

            var landed = LegendaryOverflow();
            landed.LegendaryIndex = 0;
            landed.Shards = 0;
            Assert.IsFalse(GachaResultPopup.IsLegendaryOverflow(landed),
                           "손에 들어온 전설은 넘침이 아니다");

            var slid = LegendaryOverflow();
            slid.Outcome = GachaCurve.Outcome.SoulRarity;
            slid.Downgraded = true;
            slid.Shards = GachaCurve.ShardsPerOverflowRarity;
            Assert.IsFalse(GachaResultPopup.IsLegendaryOverflow(slid),
                           "상위 혼의 미끄러짐은 등급 하락 줄이 맡는다");
        }

        /** 넘침 둘은 서로를 잡아먹지 않는다 - ★3과 ★5는 다른 줄이다 */
        [Test]
        public void TheTwoOverflows_DoNotClaimEachOther()
        {
            var legendary = LegendaryOverflow();
            Assert.IsFalse(GachaResultPopup.IsEssenceOverflow(legendary),
                           "전설 넘침이 혼 정수 줄로 샌다");

            var essence = new GachaSystem.PullResult
            {
                Outcome = GachaCurve.Outcome.SoulEssence,
                Grade = GachaCurve.GradeFor(GachaCurve.Outcome.SoulEssence),
                Shards = YodoCurve.ShardsPerOverflowSoul,
                BladeIndex = -1,
                LegendaryIndex = -1,
                Downgraded = false
            };
            Assert.IsFalse(GachaResultPopup.IsLegendaryOverflow(essence),
                           "혼 정수 넘침이 전설 줄로 샌다");
        }

        /**
         * @brief **줄 순서의 전제**: 전설 넘침이 더 큰 사건이다.
         *
         * 실제 순서는 `Show`를 불러야 드러나므로 PlayMode가 잰다
         * (`LegendaryOverflowStep77PlayTests`). 여기서 잠그는 것은 그 순서를
         * 고른 **근거**다 - 두 넘침 값이 뒤집히면 순서도 다시 따져야 한다.
         */
        [Test]
        public void TheLegendaryOverflow_IsTheBiggerEvent()
        {
            Assert.Greater(LegendaryYodoCurve.ShardsPerOverflow, YodoCurve.ShardsPerOverflowSoul,
                "전설 넘침이 혼 정수 넘침보다 크지 않다 - 이 순서의 근거가 사라졌다");
        }

        /** 새 문구가 구운 아틀라스 안이고 UIStrings.txt에도 있다 - 없으면 □로 뜬다 */
        [Test]
        public void Step77String_IsInTheBakedCharsetAndTheRegistry()
        {
            string charset = File.ReadAllText(CharsetPath);
            string registry = File.ReadAllText(StringsPath);
            string text = GachaResultPopup.LegendaryOverflowNote(LegendaryYodoCurve.ShardsPerOverflow);

            var missing = new List<string>();
            foreach (char c in text)
                if (c != ' ' && charset.IndexOf(c) < 0)
                    missing.Add("'" + c + "' (U+" + ((int)c).ToString("X4") + ")");

            Assert.IsEmpty(missing, "아틀라스에 없는 글자: " + string.Join(", ", missing)
                + " - UIStrings.txt에 적고 Onikiri/Art/Build Pixel Font Assets를 실행할 것");
            StringAssert.Contains(text, registry, "UIStrings.txt에 없다: " + text);
        }
    }
}
