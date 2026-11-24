# ONIKIRI 77단계 보고서 — 상한에 닿은 전설을 "등급 하락"이라 부르던 것

- **브랜치** `feature/step73-conflict-overlap`에 이어 적음
- **닫는 항목** 72단계 §4-3 (73 §5-3 · 76 §6-2에 이어 적혀 온 것)
- **건드리지 않은 것** 밸런스 · 곡선 · 넘침 값(240 · 40 · 80) · `Cloud/` · 씬 · 다른 뽑기 경로(오의)
- **함께 기록** 노트 20(20:9) 실기 QA 결과 — 70단계가 비워둔 열 (§5)

## 0. 한 줄 요약

전설 둘이 다 상한 사본이면 파편 240이 되는데, 화면에 **"등급 하락 · 전설 → 파편 240"**이
떴다 — **전설을 뽑은 순간에 "하락"이라는 말이 서는 것이다.** 68단계가 가른 하락/넘침의
구분에서 ★5만 빠져 있었다. 깃발을 바로잡고 **"전설 초과 · 파편 +240"**으로 고쳤다.

## 1. 원인 — 주석은 "넘침"이라 부르는데 깃발은 "하락"이었다

68단계가 둘을 갈랐다:

| | 뜻 | 보기 |
|---|---|---|
| **하락** | 사다리를 한 칸 내려와 **다른 물건**이 됐다 | ★4(상위 혼) → 혼 정수 (`GrantRarity`) |
| **넘침** | **갈 곳이 없어** 파편이 됐다 | ★3(혼 정수) → 파편 40 (`GrantEssence`) |

72단계가 ★3을 "혼 정수 초과"로 고쳐 부르며 ★5는 남겼다. 그런데 ★5야말로 **내려올 칸이
자체가 없는** 쪽이다 — `GachaSystem.GrantLegendary`의 주석이 그 사실을 이미 적어 두었다:

> 미끄러짐이 한 단계뿐인 이유는 전설에 "한 칸 아래"가 없기 때문이다 - 별개 풀이라
> 사다리에서 내려올 자리가 없고, 그래서 **넘침 값**이 이 게임에서 가장 크다.

**스스로 "넘침 값"이라 부르면서 바로 아래 줄에서 `downgraded: true`를 넘기고 있었다.**

### 1.1 번지는 곳이 없다는 확인

깃발을 뒤집기 전에 전설 경로에서 `Downgraded`를 읽는 곳을 전부 셌다:

| 읽는 곳 | 전설일 때 | 영향 |
|---|---|---|
| `Show`의 노트 줄 분기 | 읽는다 | **여기 하나뿐** — 고치려는 그 줄이다 |
| `YodoIcon` | 안 읽는다 (`LegendaryIndex`로 갈림) | 없음 |
| `YodoValue` | 안 읽는다 (`LegendaryIndex`로 갈림) | 없음 |
| `LegendaryText` | 안 읽는다 (`LegendaryIndex`로 갈림) | 없음 |
| `RarityText` | ★4 전용 경로 | 없음 |

검사 쪽도 비어 있었다 — `Downgraded == true`를 전설에 대해 잠그는 검사는 없다.

## 2. 고친 것

```
전   등급 하락 · 전설 → 파편 240
후   전설 초과 · 파편 +240
```

| 파일 | 내용 |
|---|---|
| `Scripts/Subsystems/GachaSystem.cs` | `GrantLegendary`의 `downgraded: true` → `false` |
| `Scripts/Widget/Popups/GachaResultPopup.cs` | `LegendaryOverflowPrefix` · `LegendaryOverflowNote` · `IsLegendaryOverflow` · 노트 줄 순서 |
| `Data/UIStrings.txt` | "전설 초과 · 파편 +240" 등록 |
| `Tests/EditMode/LegendaryOverflowStep77Tests.cs` (신규, 5) | §4 |
| `Tests/PlayMode/LegendaryOverflowStep77PlayTests.cs` (신규, 3) | §4 |
| `docs/ONIKIRI_Step77_Report.md` | 이 문서 |

글자는 전부 구운 아틀라스(465자) 안에 있다 — "전설 → 파편"과 "혼 정수 초과"가 이미
쓰고 있던 글자들이다.

### 2.1 줄 순서 — 전설 넘침이 맨 앞에 선다

노트 칸은 **셋뿐**이고, 넘치면 마지막 칸이 "외 n"이 된다(`TrimNotes`). 처음에는 전설
줄을 혼 정수 줄 앞에만 두었는데, 그것으로는 모자랐다:

> **전설이 상한에 닿을 무렵이면 티어도 다 차서 ★4 하락 줄이 함께 쌓인다.** 같이
> 일어나는 조합이지 드문 우연이 아니다. 하락 넷 + 전설 넘침 하나면 전설 줄이
> "외 n"에 먹혀 **240파편짜리 사건이 조용히 사라진다.**

그래서 순서를 **전설 넘침 → 하락 줄들 → 혼 정수 넘침**으로 두었다. 240은 이 게임에서
가장 큰 단일 사건이고, 혼 정수 넘침은 흔하고 40씩이다.

이 순서는 **EditMode로는 잴 수 없다** — `Show`를 실제로 불러야 `TrimNotes`가 돈다.
그래서 PlayMode 검사가 맡는다(§4).

## 3. 안 한 것

| 안 | 왜 |
|---|---|
| 넘침 값(240 · 80 · 40) 조정 | 밸런스다. 이번은 **부르는 말**만 고친다 |
| ★4가 두 번 미끄러져 파편이 된 경우(`GrantRarity`의 마지막 갈래) | 한 칸 내려갔다가 그 자리도 막힌 것이라 **하락이 섞여 있다.** ★3·★5처럼 "갈 곳이 없었다"로 딱 떨어지지 않는다 — 문구를 어떻게 부를지는 판단이 따로 필요하다. 남긴다 |
| 오의 뽑기(`SkillGachaSystem`)의 하락 줄 | 사다리 구조가 다르다. 이번 범위 밖 |

## 4. 테스트 — 신규 8 (EditMode 5 · PlayMode 3)

| 검사 | 잠그는 것 |
|---|---|
| `LegendaryOverflowNote_IsNotTheDowngradeLine` | 문구가 "전설 초과 · 파편 +240"이고 하락 머리로 시작하지 않는다 |
| `ACappedLegendary_IsAnOverflowNotADowngrade` | **결함을 닫는 조건.** 손에 들어온 전설·★4 미끄러짐과 갈라낸다 |
| `TheTwoOverflows_DoNotClaimEachOther` | ★3과 ★5의 판정이 서로 새지 않는다 |
| `TheLegendaryOverflow_IsTheBiggerEvent` | **줄 순서의 전제.** 두 넘침 값이 뒤집히면 순서를 다시 따져야 한다고 알려준다 |
| `Step77String_IsInTheBakedCharsetAndTheRegistry` | 아틀라스 + `UIStrings.txt`. 빠지면 □로 뜬다 |
| `CappedLegendary_ReadsAsOverflowNotDowngrade` (Play) | 씬의 실물 판에서 줄이 하나, 그 문구다 |
| `WithManySlides_TheLegendaryLineSurvivesTheTrim` (Play) | **이 변경의 핵심.** 하락 넷이 쌓인 10연에서도 전설 줄이 맨 앞 — "외 n"에 안 먹힌다 |
| `BothOverflows_GetTheirOwnLine` (Play) | 두 넘침이 한 판에 같이 나와도 각각 제 줄이고, 전설이 앞이다 |

**수치**: PlayMode **83/83**(80 + 3) — 줄 순서를 재는 곳이 여기다.

EditMode는 이 단계에서 **확인하지 못했다.** 전체 실행이 55/1123에서 에디터를
멈췄고, 그것이 이 단계의 변경 때문이 아니라 별개의 결함임을 찾아 §7로 닫았다.
확인된 수치는 그 수정 뒤의 것이다 — **EditMode 1125/1125 · 588초**(1118 + 77단계 5
+ 77.1단계 2, §7.7).

## 5. 노트 20(20:9) 실기 QA 기록 — 70단계가 비워둔 열

70단계 표는 Flip 3(22:9) 한 기기뿐이었고 "Note 20 열 전체 (보류)"로 남아 있었다.
갤럭시 노트 20(1080×2400, 20:9)에서 **12항목을 통과**시켜 그 열을 채운다.

| 항목 | 결과 |
|---|---|
| E4 SafeArea 20:9 | 상단 컷아웃 아래에서 시작, 하단 탭 잘림 없음 — **이 열의 본래 목적** |
| A1 배너 스크롤 없이 | 두 배너 + 광고 행이 한 화면에 |
| A4 확률 창 | 아래 빈 공간 없음, 값이 Flip 3 기록과 동일 |
| A5a/b/e 결과 판 | 5열 타일 · 등급 테두리 · 보석 차감(30,000 → 29,775) |
| A9 오의 선물 10연 | 무료 동작, 소진 후 배너 전환 |
| A6 레벨업 | Lv.1 → Lv.3, 배지 "레벨업 2" |
| B2 초기화 팝업 | 두 줄 문구가 폭 안, 무료 1회 |
| B3 경험치 축 잠금 | "Lv.15 해금" 표시 |
| B5 EXP 소수 둘째 | "EXP 100.00%" |
| C2 명중 · 회피 행 | "84.59% → 84.84%", 스탯 패널 "84.6% · 0.0%" |
| E1 폰트 □ | 본 화면 전부 0건 |

**이전 단계 작업의 실기 확인**: 71단계 `allowBackup=false`(플래그 사라짐) · 72단계 넘침
줄 · 레벨업 배지 · 배수 칩 `×1/×10/×100`.

### 5.1 못 본 것 넷 — 집에서 이어서

| # | 왜 못 봤나 |
|---|---|
| C1 MISS 겹침 | 전투력이 모자라 MISS가 뜨는 상황을 못 만들었다 |
| D 귀문 | 프리셋이 v23으로 다시 구워져 있지 않았다 — **이번에 구웠다**(§5.2) |
| E3 프레임 | SurfaceFlinger 레이어 조회가 빈 값을 돌려줬다 |
| B1 스크롤 손맛 | 사람 판단 |

~~**클라우드 항목 전체는 App Check 403으로 막혀 있다**~~ — **이 문장이 틀렸다.**
막혀 있던 것은 **에디터의 진단 도구**뿐이고 앱의 클라우드는 처음부터 돌고 있었다.
§8이 바로잡는다.

### 5.2 귀문 프리셋을 v23으로 다시 구웠다

`Onikiri/Build/귀문 밴드 프리셋 생성`을 돌려 12개(Floor · CurveFollower × 6문) +
`expected.json` + `manifest.md`를 만들었다. **12개 전부 감사 불일치 0 · `version 23`.**

이것이 없어 PlayMode `TrialPresetEquivalencePlayTests` 둘이 떨어지고 있었다 — 이번
변경과 무관한 기존 공백이고, 프리셋을 구우면서 함께 닫혔다.

출력은 `Builds/Step5/presets`로 **저장소 밖**이다(생성물). 기기로 미는 명령은 매니페스트에
적혀 있다:

```
adb push <preset>.json /sdcard/Android/data/com.studio202.onikiri.dev/files/onikiri_save.json
```

## 6. 남은 것

1. ~~**App Check 403** — 클라우드 QA 전체와 출시 블로커 넷이 이 뒤에 있다~~
   **틀린 진단이었다. §8이 닫는다** — 막혀 있던 것은 에디터 진단 도구뿐이다
2. §5.1의 실기 넷 (C1 · D · E3 · B1)
3. 76 §5 — 다른 팝업 딤의 체감값(알파 0.620 = 체감 36%). 겹침 사례가 확인된 곳은 없어
   판단으로 남겼다
4. 73 §5-1 — 보석 표기 일관성(`NumberFormatter`)
5. §3의 ★4 두 번 미끄러짐 문구

## 7. 77.1단계 — EditMode 전체 실행이 **에디터를 멈추던 것**

전체 EditMode를 돌리면 55/1123 즈음에서 에디터가 죽었다. 처음에는 MCP 브리지를
의심했고(로그가 WebSocket 오류로 가득했다), 두 번 틀렸다 — **브리지는 결과였다.**

### 7.1 측정 — "한가하다"가 아니라 "멈췄다"

| 측정 | 값 | 읽는 법 |
|---|---|---|
| `Responding` | **False** | UI 스레드가 응답하지 않는다 |
| CPU 증가 | 12초에 0.20초 | **도는 스레드가 없다** - 무한 루프가 아니다 |
| 스레드 342개 | **전부 `Wait`** | 하나도 실행 중이 아니다 = 교착 |
| 메인 스레드 | `Wait / UserRequest` | 동기 대기에 걸렸다 |
| 작업 메모리 | 4,928MB 고정 | 진행이 없다 |

CPU가 0인 것을 "유휴 = 테스트 끝남"으로 읽은 것이 첫 오진이었다. **응답 없음과
함께 보면 교착이다.** 스레드가 342개까지 늘어난 것은 브리지가 재연결마다 스레드를
남긴 흔적이고, 이것도 원인이 아니라 결과다.

### 7.2 원인 — 배달될 수 없는 제한 시간

로그의 마지막 메인 스레드 활동이 범인을 그대로 가리켰다:

```
Onikiri.Tests.AppCheckPolicyTests:AVerifiedTokenPassesTheTokenGate ()
                                      (AppCheckPolicyTests.cs:699)
  → AppCheckDiagnostics:ReadCanonicalAsync ()   (AppCheckDiagnostics.cs:184)
  → CloudSaveStore:FetchAsync (string)
  → FirebaseRuntime:EnsureReadyAsync ()
NUnit ... RunNonAsyncTestMethod        ← async가 아닌 검사가 동기로 기다린다
UnityEditor...EditModeRunner           ← 메인 스레드다
```

`CloudScores`는 모든 대기에 제한 시간을 걸어두었다(`InitTimeoutMs = 20000` ·
`AuthTimeoutMs = 20000` · `Completes`). 그런데 `Completes`는
`await Task.WhenAny(task, Task.Delay(timeoutMs))`이고, **그 `await`의 재개는 Unity
메인 스레드로 돌아와야 한다.** 검사는 `GetAwaiter().GetResult()`로 바로 그 메인
스레드를 막고 있다 — `Task.Delay`가 터져도 재개될 스레드가 없다.

> **제한 시간이 배달될 수 없는 구조다.** 계산은 맞았고 틀린 것은 소비처였다.

### 7.3 왜 "자꾸" 멈추는가 — 실행 순서에 달려 있었다

`ReadCanonicalAsync`는 로그인 관문을 `await` **앞에서** 지난다(uid가 비면 동기로
돌아온다). 그런데 스택이 찍은 곳은 `AppCheckDiagnostics.cs:184` —
`await CloudSaveStore.FetchAsync(uid)`다. **그 순간 `CloudScores.Uid`가 비어
있지 않았다.**

`Uid`는 에디터 세션에 남는다. 앞선 검사나 앞선 플레이가 한 번 로그인하면 캐시되고,
그러면 이 검사가 전제한 "에디터에는 로그인이 없다"가 조용히 깨진다. `Uid`는
`private set`이라 **검사가 그 전제를 만들 수단 자체가 없었다.**

그래서 Firebase가 이미 초기화돼 있으면 `await`가 양보 없이 끝나 통과하고(같은
1123개가 이 단계 작업 중 한 번은 전부 초록이었다), 캐시된 uid로 실제 왕복에 들어가면
그 자리에서 영구 교착한다. **같은 검사가 어떤 날은 초록이고 어떤 날은 에디터를
죽인다.**

### 7.4 고친 것 — 전제를 기대지 않고 쥔다

| 파일 | 내용 |
|---|---|
| `Scripts/Cloud/AppCheckDiagnostics.cs` | `UseIdentityForTests` 솔기 · `CurrentUid` · 관문이 그것을 지난다 · `ResetForTests`가 놓는다 |
| `Tests/EditMode/AppCheckPolicyTests.cs` | 그 검사가 로그인 없음을 **쥔다** · `TearDown`이 뒷정리 · 신규 2 |

솔기 관례는 기존 그대로다 — 파일 전체가 이미 `#if UNITY_EDITOR || DEVELOPMENT_BUILD`
안이고, 이름은 `CloudSaveCoordinator.UseIdentityForTests`를 따랐다.

고친 뒤 이 검사는 관문에서 **동기로** 돌아온다. 교착할 `await`가 애초에 없다.

### 7.5 신규 검사 2 — 구조로 막는다

| 검사 | 잠그는 것 |
|---|---|
| `TheLoginGateComesBeforeAnyAwait` | 관문 < 호출 수 증가 < `await`. 뒤집히면 로그인 전에도 실제로 나가고 교착이 돌아온다 |
| `TheLoginGateReadsASeamNotTheAmbientLogin` | 관문이 솔기를 지난다(`CloudScores.Uid` 직접 읽기로 되돌아가지 않는다) · `ResetForTests`가 놓는다 |

### 7.6 안 건드린 것

EditMode의 다른 `GetAwaiter().GetResult()` 여섯 곳은 **전부 스텁 경로**라
`await`가 양보하지 않는다(`CloudSaveRecoveryTests`는 주석에 그 근거가 이미 적혀
있다). `AFailedRefreshDoesNotLeaveAStaleSuccess`도 debug token이 없으면
`IsConfigured`가 false라 `await` 전에 돌아온다. 실제 왕복에 닿는 것은 토큰 게이트를
일부러 통과하는 이 한 검사뿐이었다.

### 7.7 확인 — 멈추던 조건을 **재현해서** 쟀다

재시작 뒤 fixture 30개가 2.19초에 통과했지만 **그것은 증명이 아니었다.** 새로 띄운
에디터는 `CloudScores.Uid`가 `null`이라, 고치기 전 코드도 통과했을 조건이다 —
교착은 uid가 캐시돼 있을 때만 일어난다.

그래서 그 상태를 직접 만들어 쟀다:

| 단계 | 결과 |
|---|---|
| `Uid`를 리플렉션으로 심는다 | `before=[null]` → `after=[fake-cached-uid-77-1]` |
| 그 상태에서 해당 검사 하나 | **통과 0.55초** — 고치기 전에는 이 자리에서 교착했다 |
| 조건이 실행 내내 유지됐는가 | `fake-cached-uid-77-1` 그대로 (도메인 리로드로 날아가지 않았다) |
| 심은 값 | `null`로 되돌렸다 |

`before=[null]`이 앞의 30개가 그 조건을 지나지 않았음을 그대로 말해준다.

**전체 EditMode: 1125/1125 · 588초 · 실패 0 · 건너뜀 0.** 수정 이후 전체 실행이
처음으로 끝까지 돌았다(1123 + 7.5절의 신규 2).

### 7.8 덧붙여 — 멈춘 것과 바쁜 것을 가르는 법

전체 실행 중 브리지가 `TimeoutError`만 돌려주고 `Responding=False`가 되는데, 이것은
교착과 **똑같이 보인다.** EditMode 검사는 메인 스레드에서 돌고 수백 개가 Main 씬을
열므로(검사당 약 200ms) UI가 10분 가까이 응답하지 않는다.

| | 교착 | 바쁨 |
|---|---|---|
| `Responding` | False | **False (같다)** |
| **dCPU** | **6초에 0.2초** | **6초에 6초** |

**`Responding`만으로는 못 가른다 - CPU 증가량이 가른다.** 7.1절에서 CPU 0을 "유휴"로
읽은 것과 정확히 반대 방향의 오독이다. 로그가 조용해지는 것으로도 못 가른다(로그를
남기지 않는 검사 구간이 45초 넘게 이어져 한 번 헛짚었다). 끝났는지 보려면
**dCPU가 떨어지고 `Responding`이 True로 돌아오는 것**을 함께 본다.

## 8. 정정 — "App Check 403으로 클라우드가 막혀 있다"는 **틀린 진단이었다**

70·77단계가 "클라우드 항목 전체는 App Check 403으로 막혀 있다"고 적어 왔다.
사용자가 **"이때까지 이런 절차 없이 잘 이용했는데?"**라고 되물어 다시 봤고,
그 말이 맞았다.

### 8.1 기록이 이미 답을 적어두고 있었다

62단계 §8이 명시한다:

> **App Check enforcement — 켜지 않았다**
> Cloud Firestore enforcement: **비활성 (변경 없음)**

같은 문서가 그 결과까지 적었다 — **"enforcement를 켜기 전까지 증상이 전혀 없다"**,
"enforcement가 꺼져 있는 동안에는 토큰 없이도 읽힌다."

**enforcement가 꺼져 있으므로 토큰 없는 요청도 서버가 그대로 받는다.** 앱의 클라우드는
처음부터 돌고 있었고, 사이드로드 APK로도 계속 돈다.

### 8.2 그러면 그 403은 무엇이었나

**에디터 진단 도구가 토큰을 못 받은 것**이다. 그리고 그 뒤를 막은 것은 서버가 아니라
**이 프로젝트의 클라이언트 측 방어**다:

```csharp
if (!LastTokenOk) return TokenlessAbort;   // 서버에 가지도 않는다
```

62.1.1이 일부러 세운 문이다(미검증 요청을 우리 손으로 만들지 않는다). 그러니 증상은
"클라우드가 거부당함"이 아니라 **"진단 도구가 돌지 않음"**이었다. 그 둘을 하나로
묶어 부른 것이 이 오진의 전부다.

디버그 토큰이 하나도 등록돼 있지 않았던 것은 사실이고(`appcheck:debugtokens:list` →
`No App Check debug tokens found`), 그래서 **에디터 진단은 실제로 못 돌았다.** 틀린
것은 그 범위를 "클라우드 QA 전체"로 넓힌 쪽이다.

### 8.3 "출시 블로커 넷"의 제자리

넷은 **enforcement를 켤 때의 선행 조건**이고, 62단계 §8이 순서를 못 박아 두었다 —
§3·§5·§6·§7이 다 통과한 뒤에 승인 한 건을 받고 켠다. **지금 무엇을 막고 있는 항목이
아니다.** 플레이 내부 테스트 트랙(사이드로드로는 `PLAY_RECOGNIZED`가 안 나온다)도
enforcement를 켠 다음의 이야기다.

### 8.4 그래서 이번에 한 두 가지의 실제 값

| 한 것 | 실제 효과 |
|---|---|
| 디버그 토큰 생성·등록 + 환경 변수 | **에디터 App Check 진단이 돌아간다**(62 §6 항목들). 토큰 발급 확인 `LastTokenOk=True`. 앱 동작과는 무관 |
| **production keystore SHA 등록** | **이쪽은 실제로 필요했다.** 이 프로젝트는 구글 로그인을 쓴다(`GoogleSignInProvider.cs` · 55단계 계정 연동). 구글 로그인은 서명 지문 등록을 요구하는데, 새로 구운 APK는 production 서명이고 그 지문(`9c3c0d2d…`)이 등록돼 있지 않았다 — 등록 전이라면 **계정 연동이 깨졌을** 것이다 |

둘 다 되돌리기는 한 번이다(`appcheck:debugtokens:delete` · `apps:android:sha:delete`).

### 8.5 남는 교훈

세 번째 같은 종류의 오독이다. 7.1절은 CPU 0을 "유휴"로, 7.8절은 `Responding=False`를
"교착"으로 읽었고, 여기서는 **"진단 도구가 못 돈다"를 "기능이 막혔다"로** 읽었다.
공통점은 **증상이 나타난 자리와 원인이 있는 자리를 같다고 가정한 것**이다 —
메모리에 적힌 규칙("버그는 계산이 아니라 소비처에 있다")의 반대 방향 실수다.

이번에 그것을 깬 것은 측정이 아니라 **사용자의 반문**이었다. 기록(62 §8)에 답이
처음부터 있었는데 읽지 않고 추정을 이어 붙였다.

## 9. 노트 20 실기 2차 — 76·77단계 확인과 §5.1의 미결 셋

1차(§5)는 사람이 보고 적은 기록이고, 이번은 **adb로 직접 몰아서** 쟀다. 70단계가
비워둔 E3까지 닫혔다.

### 9.1 76·77단계가 실물 화면에서 그대로 보인다

| | 결과 |
|---|---|
| **76단계 노트판** | "혼 정수 초과 · 파편 +40"이 **불투명 판** 위. 판 위아래로는 상점 글자가 딤 너머로 비치는데 **노트 줄 영역만 깨끗하다** (`step76_note20_noteplate.png`) |
| **77단계 전설 넘침** | `파편 440 · 희귀 5 · 영웅 4 · 전설 1` 판에서 **"전설 초과 · 파편 +240"**이 **맨 앞**, "혼 정수 초과 · 파편 +200"이 뒤 (`step77_note20_legendary_overflow.png`) |

77단계 조건(전설 둘 다 상한)은 세이브로 만들었다 — `legendaryYodoCopies = [4,4]`
(`MaxCopies` 4) · `yodoTiers` 전부 10(`MaxTier`) · `yodoSummonXp = 1400`. 마지막은
소환 Lv.18이고 전설 13.8%라 10연 한 번에 77.3% 확률로 나온다. **첫 10연에 나왔다.**

### 9.2 C1 MISS 겹침 — **통과**

70단계가 고친 자리다(`DamageNumberSpawner.MissTextRise`). 주석에 적힌 증상은
`"367,8MISS,736"처럼 겹쳤다`였다. 16장 연속 촬영해 두 장에서 잡았고, 둘 다 겹치지
않는다 (`step77_note20_miss_no_overlap.png`):

```
      MISS            <- 회색, 한 줄 위에 독립
   52,560,737
3,351,641,857
```

### 9.3 E3 프레임 — **통과**, 70단계가 못 뽑은 값

70단계는 "SurfaceFlinger 레이어 조회가 빈 값을 돌려줬다"로 보류했다. 원인은
**레이어를 잘못 물었다**는 것이다 — 목록의 `SurfaceView[...]@0#659`가 아니라
Unity가 실제로 그리는 쪽은 **`SurfaceView[...]@0(BLAST)#660`**이고, `--latency`는
이 레이어에 대해서도 비어 있으므로 **`--timestats`를 써야 한다.**

```
dumpsys SurfaceFlinger --timestats -clear -enable   (15초 뒤)
dumpsys SurfaceFlinger --timestats -dump --maxlayers 8
```

| | 값 |
|---|---|
| present2present | **16ms = 905프레임, 그 외 전부 0** |
| totalFrames / missedFrames | 907 / **0** |
| droppedFrames · jankyFrames | **0 · 0** |
| frameRate · averageFPS | 60.00 · 62.5 |
| refreshRateSwitches | 0 |

**15초 내내 간격이 16ms 하나뿐이다** — 흔들림 없는 60fps.

### 9.4 D 귀문 — 접었다. 왜인지 적는다

귀문 자체는 **70단계가 이미 실기로 닫았다**(150.00게임초 폐쇄 · 격노 · 승급 ·
무료 재도전). 이번에 남아 있던 것은 v23 프리셋으로 밴드 수치를 다시 재는 쪽이고,
12개를 한 판 150게임초씩 돌리면 30분이 넘는다.

그리고 **전용 빌드가 중간에 멎었다.** `TrialFieldTestBuilder.BuildDevPackage`를
MCP로 불렀더니 패키지명 교체와 `google-services.json` 치우기까지는 로그를 남기고
Gradle 단계에서 더 나아가지 않았다(Unity 유휴 · java 유휴 · APK 없음 · 성공/실패
줄 없음).

문제는 멎은 것이 아니라 **`finally`가 돌지 않았다**는 것이다:

| 남은 오염 | 되돌린 방법 |
|---|---|
| `ProjectSettings.asset`이 `com.studio202.onikiri.dev` | 운영값으로 복구 |
| `Assets/google-services.json`이 **삭제**된 채(`.parked`로 치워짐) | 되돌림 |
| 고아 `.meta` 둘 | 삭제 |

이대로 뒀으면 **다음 출시 빌드가 잘못된 패키지명에 Firebase 설정 없이 나간다.**
이 입구는 메뉴에서 부르는 전제로 쓰여 있다 — MCP로 부르면 호출이 끊겼을 때
`finally`가 보장되지 않는다. 귀문 밴드 재측정은 Unity 메뉴
`Onikiri/Build/귀문 실기 빌드 (개발 패키지)`로 사람이 눌러서 하는 것이 맞다.

### 9.5 곁에서 나온 것 둘

**(1) 순위표에 가짜 기록이 올라갔다.** 테스트 세이브의 도달층 45가 그대로 제출됐다
(`[Leaderboard] 제출 시도 (도달층 갱신): 도달층 45`). 세이브에 도달층을 넣으면
올라간다는 것을 미리 셈하지 않았다. 사용자 승인을 받아 `scores/<게스트 uid>`를
지우고 앱의 순위표 화면에서 45층이 목록에 없음을 확인했다(52층과 44층 사이가 비었다).
실사용 계정은 건드리지 않았다. 측정이 끝난 뒤 폰의 테스트 세이브도 지웠다 — 두면
다음 실행에 다시 올라간다.

**(2) `AndroidDeployBuilder.ClearSigning`이 비밀번호만 지운다.** 빌드 뒤
`ProjectSettings.asset`에 이것이 남는다:

```
AndroidKeystoreName: C:/Onikiri_Release/onikiri-release.keystore
AndroidKeyaliasName: onikiri
androidUseCustomKeystore: 1
```

비밀번호가 아니므로 유출은 아니지만, **기계마다 다른 절대 경로가 추적되는 파일에
남는다** - 75단계가 "서명 자산을 저장소 밖으로" 하며 세운 선과 어긋난다. 이번에는
커밋된 상태로 되돌렸다. 고치려면 `ClearSigning`이 이름·별칭·`useCustomKeystore`까지
되돌리면 된다. **이번 범위 밖이라 기록만 한다.**

### 9.6 B1 스크롤 손맛 — **통과**. 70단계가 비워둔 마지막 칸

70단계 표의 B1은 "바운스 있음 · **손맛 판정은 사용자 몫 — 아직 결과를 받지 못했다**"로
멈춰 있었다. 이번에 폰을 그 화면까지 세워 두고 받았다: **"다 괜찮음".**

성장탭(`UpgradePanelBuilder`)의 값은 다른 판들과 다르다. 판정을 받기 전에 그 차이를
먼저 재서 "무엇을 보라"고 물었다:

| | 성장탭 | 장비 · 순위표 · 동료 |
|---|---|---|
| 내용 / 뷰포트 | 960px / 474px (486px 넘침) | — |
| `elasticity` | **0.12** | 0.10 |
| `scrollSensitivity` | **40** | 30 |
| `decelerationRate` | **0.12** (더 빨리 선다) | 0.135 |
| `inertia` | 있음 | 있음 |

물은 것은 넷이다 — 관성 · 끝 바운스 · 행이 반쯤 잘린 채 서는 것 · **성장탭과
장비탭을 번갈아 만졌을 때 다르게 느껴지는가**. 마지막이 핵심이었다: 숫자가 다르니
손에 잡히면 통일해야 하고, 안 잡히면 그 차이는 무시해도 되는 크기다.

**안 잡혔다.** 그러므로 위 표의 차이는 **그대로 둔다** — 느껴지지 않는 차이를
맞추려고 값을 건드리면 검증된 감각을 근거 없이 바꾸는 것이 된다.

측정용 세이브는 Lv.40 · 분배 포인트 78 · **도달층 1**로 만들었다. 도달층을 1로 둔
것은 §9.5(1)에서 배운 것이다 — 세이브의 도달층은 그대로 순위표로 올라간다.

### 9.7 수치 — 그리고 디버그 토큰이 검사 둘을 재울 수 있다

**EditMode 1129/1129**(1125 + §9.5-2의 신규 4) · 실패 0. 다만 **통과 1127 · 건너뜀 2**다.

| 건너뛴 검사 | 이유(검사가 스스로 적는다) |
|---|---|
| `AFailedRefreshDoesNotLeaveAStaleSuccess` | 이 기계에는 debug token이 있어 갱신 실패를 만들 수 없다 |
| `AFailedTokenStopsTheDiagnosticsBeforeAnyServerCall` | 이 기계에는 debug token이 있어 실패 갈래를 만들 수 없다 |

**오늘 §8에서 디버그 토큰을 등록하고 환경 변수에 넣은 결과다.** 둘 다
`Assert.Ignore`를 스스로 가지고 있어 설계된 길이지만, 뜻은 분명하다 — **토큰이
있는 기계에서는 "토큰이 실패했을 때" 갈래를 영영 못 잰다.**

전에는 토큰이 없어 그 둘이 실제로 돌았고 대신 `AVerifiedTokenPassesTheTokenGate`
쪽이 (77.1 이전에는) 위태로웠다. 지금은 반대다. **토큰의 유무가 어느 쪽 갈래를
재는지를 가른다** - 한 기계로 둘 다 덮을 수 없다. CI를 세운다면 토큰 없는 실행을
한 번 끼워야 그 둘이 다시 돈다. 이번 범위 밖이라 기록만 한다.

### 9.8 남은 것

| # | |
|---|---|
| D | 귀문 밴드 재측정 — 메뉴에서 전용 빌드를 굽고 프리셋 12개 (§9.4) |
| §9.7 | 토큰 없는 실행이 있어야 검사 둘이 다시 돈다 |
