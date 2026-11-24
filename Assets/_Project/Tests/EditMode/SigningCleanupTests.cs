using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Onikiri.Tests
{
    /**
     * @brief 빌드가 지나간 자리에 **서명 설정이 남지 않는다** (77단계 §9.5-2).
     *
     * `AndroidDeployBuilder.ClearSigning`은 비밀번호만 비우고 있었다. 그런데
     * `ApplySigning`은 keystore 경로·별칭·사용 플래그도 쓰고, 그 셋은 "비밀이
     * 아니다"는 이유로 남았다 - 77단계 실기에서 실제로 남아
     * `ProjectSettings.asset`에 `C:/Onikiri_Release/...`가 들어갔다.
     *
     * 비밀이 아니어도 남으면 안 된다. 75단계가 서명 자산을 저장소 밖으로 뺀 이유가
     * **기계마다 다르기 때문**이고, 추적되는 파일에 절대 경로가 들어가면 다른
     * 기계에서 그 경로를 찾다 실패하는 빌드가 된다.
     *
     * 비공개 메서드라 소스로 잰다 - `AppCheckPolicyTests`가 같은 방식을 쓴다.
     */
    public class SigningCleanupTests
    {
        const string BuilderFile = "Assets/_Project/Editor/AndroidDeployBuilder.cs";

        static string Read(string relative)
        {
            return File.ReadAllText(
                Path.Combine(Path.GetDirectoryName(Application.dataPath), relative));
        }

        /** `ClearSigning`의 본문만 떼어 온다 - 다음 메서드 선언 앞까지 */
        static string ClearSigningBody(string source)
        {
            int start = source.IndexOf("private static void ClearSigning()", StringComparison.Ordinal);
            Assert.Greater(start, -1, "ClearSigning이 사라졌다 - 검사가 헛돌고 있다");

            int next = source.IndexOf("private static bool BuildApk", start, StringComparison.Ordinal);
            Assert.Greater(next, start, "ClearSigning 다음 메서드를 못 찾았다");

            return source.Substring(start, next - start);
        }

        /** 비밀번호는 **언제나** 비운다 - 원래 값이 무엇이었든 남길 이유가 없다 */
        [Test]
        public void ClearSigning_EmptiesBothPasswords()
        {
            string body = ClearSigningBody(Read(BuilderFile));

            StringAssert.Contains("keystorePass = string.Empty", body,
                "keystore 비밀번호를 안 비운다 - 프로젝트 파일에 남는다");
            StringAssert.Contains("keyaliasPass = string.Empty", body,
                "alias 비밀번호를 안 비운다 - 프로젝트 파일에 남는다");
        }

        /**
         * @brief **이 결함을 닫는 조건**: 경로·별칭·사용 플래그도 되돌린다.
         *
         * 셋 중 하나라도 빠지면 빌드 뒤 `ProjectSettings.asset`이 그 기계의
         * 상태를 들고 남는다.
         */
        [Test]
        public void ClearSigning_RestoresPathAliasAndFlag()
        {
            string body = ClearSigningBody(Read(BuilderFile));

            StringAssert.Contains("useCustomKeystore = savedUseCustomKeystore", body,
                "사용 플래그가 켜진 채 남는다");
            StringAssert.Contains("keystoreName = savedKeystoreName", body,
                "keystore 절대 경로가 남는다 - 기계마다 다른 값이 추적되는 파일에 들어간다");
            StringAssert.Contains("keyaliasName = savedKeyaliasName", body,
                "alias 이름이 남는다");
        }

        /**
         * @brief 되돌릴 값을 **ApplySigning보다 먼저** 적어 둔다.
         *
         * `ApplySigning`에는 실패를 돌려주기 전에 이미 칸을 건드리는 갈래가 있다
         * (debug keystore 폴백이 `useCustomKeystore`를 끈다). 순서가 뒤집히면
         * 되돌린 값이 "빌드가 바꿔 놓은 값"이 된다.
         */
        [Test]
        public void BuildApk_RemembersBeforeItApplies()
        {
            string source = Read(BuilderFile);

            int build = source.IndexOf("private static bool BuildApk", StringComparison.Ordinal);
            Assert.Greater(build, -1, "BuildApk가 사라졌다");

            string body = source.Substring(build);

            int remember = body.IndexOf("RememberSigning()", StringComparison.Ordinal);
            int apply = body.IndexOf("ApplySigning(development)", StringComparison.Ordinal);

            Assert.Greater(remember, -1, "되돌릴 값을 적어 두지 않는다");
            Assert.Greater(apply, -1, "ApplySigning 호출이 사라졌다");
            Assert.Less(remember, apply,
                "ApplySigning이 먼저 돈다 - 빌드가 바꿔 놓은 값을 '원래 값'으로 적게 된다");
        }

        /** 서명을 붙이다 실패한 길에서도 되돌린다 - 그 길도 칸을 건드린다 */
        [Test]
        public void BuildApk_RestoresEvenWhenSigningFails()
        {
            string source = Read(BuilderFile);

            int build = source.IndexOf("private static bool BuildApk", StringComparison.Ordinal);
            string body = source.Substring(build);

            int fail = body.IndexOf("if (!ApplySigning(development))", StringComparison.Ordinal);
            Assert.Greater(fail, -1, "ApplySigning 실패 갈래가 사라졌다");

            int tryBlock = body.IndexOf("try", fail, StringComparison.Ordinal);
            Assert.Greater(tryBlock, fail, "try 블록을 못 찾았다");

            string failPath = body.Substring(fail, tryBlock - fail);
            StringAssert.Contains("ClearSigning()", failPath,
                "서명 적용이 실패하면 되돌리지 않고 빠져나간다 - "
                + "debug keystore 폴백이 끈 플래그가 그대로 남는다");
        }
    }
}
