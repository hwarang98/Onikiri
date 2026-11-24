using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Onikiri.Tests
{
    /**
     * @brief 76단계 — 뽑기 결과의 넘침 줄이 상점 머리 위에 앉던 것 (72 Flip 3 실기).
     *
     * 판 뒤 딤은 **일부러 비친다**. 전투가 도는 기색을 남기려는 것이고, 69단계가
     * 선형 색 공간을 알고 고른 값이다(알파 0.96 = 체감 77%, 뒤가 23% 남는다).
     * 그 23%에 상점 머리가 있었고, 넘침 줄 "혼 정수 초과 · 파편 +40"이 "요도 뽑기"
     * 위에 그대로 앉았다 - 글자 둘이 겹치면 둘 다 안 읽힌다.
     *
     * 줄의 **위치를 옮기는 것은 답이 아니다**. 상점 머리의 높이는 화면 비율마다
     * 달라지고 노트는 한 줄에서 세 줄로 자란다 - 73단계에서 폭 배분을 버린 것과
     * 같은 이유다. 글자가 설 자리를 불투명하게 만들어 **뒤에 무엇이 오든 겹칠 수
     * 없게** 했다. 아래 검사들이 지키는 것은 그 구조다.
     */
    public class GachaNotePlateStep76Tests
    {
        const string MainScenePath = "Assets/_Project/Scenes/Main.unity";
        const string VisualPath = "GachaResultPopup/Visual";

        /** 바탕이 비치면 겹침이 그대로 돌아온다 - 이 하나가 결함을 닫는 조건이다 */
        [Test]
        public void NotePlate_IsOpaque()
        {
            bool opened;
            var safeArea = FindSafeArea(out opened);
            try
            {
                var plate = PlateImage(safeArea);
                Assert.AreEqual(1f, plate.color.a, 1e-4f,
                    "노트 바탕이 비친다(알파 " + plate.color.a.ToString("F3")
                    + ") - 선형 공간이라 1 미만이면 뒤가 눈에 띄게 남는다");
            }
            finally { CloseIfOpened(opened); }
        }

        /** 세 줄이 전부 바탕 **안**에 선다. 한 줄이라도 밖이면 그 줄이 겹친다 */
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void NotePlate_SwallowsEveryNoteLine(int index)
        {
            bool opened;
            var safeArea = FindSafeArea(out opened);
            try
            {
                var plate = (RectTransform)safeArea.Find(VisualPath + "/NotePlate");
                var note = safeArea.Find(VisualPath + "/Note" + index) as RectTransform;
                Assert.IsNotNull(note, "Note" + index + "이 없다");

                var p = new Vector3[4];
                var n = new Vector3[4];
                plate.GetWorldCorners(p);
                note.GetWorldCorners(n);

                Assert.LessOrEqual(p[0].y, n[0].y + 0.01f, "Note" + index + "의 바닥이 바탕 밖이다");
                Assert.GreaterOrEqual(p[1].y, n[1].y - 0.01f, "Note" + index + "의 천장이 바탕 밖이다");
                Assert.LessOrEqual(p[0].x, n[0].x + 0.01f, "Note" + index + "의 왼쪽이 바탕 밖이다");
                Assert.GreaterOrEqual(p[2].x, n[2].x - 0.01f, "Note" + index + "의 오른쪽이 바탕 밖이다");
            }
            finally { CloseIfOpened(opened); }
        }

        /** 바탕은 글자 **뒤**에 그려진다 - 형제 순서가 뒤집히면 글자를 덮는다 */
        [Test]
        public void NotePlate_DrawsBehindTheNotes()
        {
            bool opened;
            var safeArea = FindSafeArea(out opened);
            try
            {
                var visual = safeArea.Find(VisualPath);
                int plate = visual.Find("NotePlate").GetSiblingIndex();
                for (int i = 0; i < 3; i++)
                    Assert.Less(plate, visual.Find("Note" + i).GetSiblingIndex(),
                        "바탕이 Note" + i + " 앞에 서서 글자를 덮는다");
            }
            finally { CloseIfOpened(opened); }
        }

        /**
         * @brief 바탕이 탭을 먹지 않는다.
         *
         * 70단계가 "판을 누르면 남은 타일이 전부 열린다"를 넣었다(`overlayButton`).
         * 바탕이 `raycastTarget`을 켜면 노트 줄 자리에서만 그 탭이 안 먹는다 -
         * 화면에 단서가 전혀 없는 종류의 고장이다.
         */
        [Test]
        public void NotePlate_DoesNotEatTaps()
        {
            bool opened;
            var safeArea = FindSafeArea(out opened);
            try
            {
                Assert.IsFalse(PlateImage(safeArea).raycastTarget,
                    "노트 바탕이 탭을 가로챈다 - 그 자리에서 '전부 열기'가 안 먹는다");
            }
            finally { CloseIfOpened(opened); }
        }

        /**
         * @brief **이 설계의 전제**: 딤은 뒤를 남긴다 - 그래서 바탕이 필요하다.
         *
         * 선형 색 공간에서 알파 a의 검은 덮개는 흰 바탕을 `(1-a)^(1/2.2)`까지만
         * 내린다. 0.96은 59/255 - 체감 77%다. 언젠가 딤을 불투명으로 바꾸면 이
         * 검사가 실패하고, **그때는 바탕을 지워도 된다**고 알려준다.
         */
        [Test]
        public void Dim_DeliberatelyLetsTheBackgroundThrough()
        {
            bool opened;
            var safeArea = FindSafeArea(out opened);
            try
            {
                var overlay = safeArea.Find(VisualPath).GetComponent<Image>();
                Assert.IsNotNull(overlay, "결과 판에 딤이 없다");

                float residual = Mathf.Pow(1f - overlay.color.a, 1f / 2.2f);
                Assert.Greater(residual, 0.05f, string.Format(
                    "딤 알파 {0:F3}이 뒤를 {1:P0}만 남긴다 - 거의 불투명해졌다면 "
                    + "NotePlate는 더 이상 필요 없다", overlay.color.a, residual));
            }
            finally { CloseIfOpened(opened); }
        }

        // ---------------------------------------------------------------- 씬

        static Image PlateImage(Transform safeArea)
        {
            var plate = safeArea.Find(VisualPath + "/NotePlate");
            Assert.IsNotNull(plate, "결과 판에 NotePlate가 없다 - 빌더를 다시 돌려야 한다");
            return plate.GetComponent<Image>();
        }

        static Transform FindSafeArea(out bool opened)
        {
            opened = false;
            var found = FindIn(UnityEngine.SceneManagement.SceneManager.GetSceneByPath(MainScenePath));
            if (found != null) return found;

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(
                MainScenePath, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            opened = scene.IsValid();
            return FindIn(scene);
        }

        static Transform FindIn(UnityEngine.SceneManagement.Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            foreach (var root in scene.GetRootGameObjects())
            {
                var safe = root.transform.Find("SafeArea");
                if (safe != null) return safe;
            }
            return null;
        }

        static void CloseIfOpened(bool opened)
        {
            if (!opened) return;
            UnityEditor.SceneManagement.EditorSceneManager.CloseScene(
                UnityEngine.SceneManagement.SceneManager.GetSceneByPath(MainScenePath), true);
        }
    }
}
