# Play Deploy Assistant - 도움말

## 목차

1. [시작하기](#시작하기)
2. [환경 설정](#환경-설정)
3. [단계별 사용 가이드](#단계별-사용-가이드)
4. [문제 해결 (FAQ)](#문제-해결-faq)
5. [알려진 제한사항](#알려진-제한사항)

---

## 시작하기

### 최소 요구 사항
- Windows 10 이상
- .NET 8 Runtime
- Android SDK (ADB, build-tools 포함)

### 첫 실행 순서
1. 앱을 실행합니다.
2. **Settings** 페이지로 이동합니다.
3. 출력 기본 디렉터리를 설정합니다 (빌드 결과물이 저장될 경로).
4. Claude API를 사용하려면 API Key를 입력합니다.
5. Play Store 업로드를 사용하려면 서비스 계정 JSON과 패키지 이름을 입력합니다.
6. "설정 저장"을 클릭합니다.

---

## 환경 설정

### ANDROID_HOME 설정 (Windows)

1. 시스템 환경 변수에 `ANDROID_HOME`을 추가합니다:
   - 값: `C:\Users\{사용자}\AppData\Local\Android\Sdk`
2. PATH에 다음을 추가합니다:
   - `%ANDROID_HOME%\platform-tools`
   - `%ANDROID_HOME%\build-tools\{버전}`

### JAVA_HOME 설정

1. JDK 17 이상을 설치합니다.
2. 시스템 환경 변수에 `JAVA_HOME`을 추가합니다:
   - 값: `C:\Program Files\Java\jdk-17`

### ADB 디바이스 연결

**실기기:**
1. 설정 > 개발자 옵션 > USB 디버깅을 활성화합니다.
2. USB로 PC에 연결합니다.
3. "USB 디버깅을 허용하시겠습니까?" 팝업에서 "허용"을 탭합니다.

**에뮬레이터:**
1. Android Studio > AVD Manager에서 가상 디바이스를 생성합니다.
2. 에뮬레이터를 시작합니다.

### Claude API Key 발급

1. [Anthropic Console](https://console.anthropic.com)에 가입합니다.
2. API Keys 페이지에서 새 키를 생성합니다.
3. Settings 페이지의 "API Key" 필드에 입력합니다.

### Google Play 서비스 계정 설정

1. [Google Play Console](https://play.google.com/console)에 로그인합니다.
2. 설정 > API 액세스로 이동합니다.
3. "서비스 계정 만들기" 또는 기존 서비스 계정을 선택합니다.
4. JSON 키를 다운로드합니다.
5. 서비스 계정에 "릴리즈 관리자" 이상 권한을 부여합니다.
6. Settings 페이지에서 JSON 파일 경로를 지정합니다.

---

## 단계별 사용 가이드

### Step 1: Build - APK 빌드

**목적:** Android 프로젝트를 컴파일하여 배포 가능한 APK/AAB를 생성합니다.

**절차:**
1. Build 탭으로 이동합니다.
2. "찾아보기"를 클릭하여 Android 프로젝트 루트 폴더를 선택합니다.
   - `gradlew.bat` 파일이 있는 디렉터리입니다.
3. Gradle Task를 선택합니다:
   - `assembleRelease` - 배포용 APK
   - `bundleRelease` - Play Store 권장 AAB 형식
4. "빌드 시작"을 클릭합니다.
5. 빌드 로그가 실시간으로 표시됩니다.
6. 성공하면 APK 경로가 표시됩니다.

**APK 서명 (선택):**
- Keystore가 설정된 경우 "APK 서명" 버튼으로 서명할 수 있습니다.
- Settings에서 Keystore 경로와 Alias를 미리 설정하세요.

---

### Step 2: Capture - 스크린샷 캡처

**목적:** Play Store에 등록할 앱 스크린샷을 디바이스에서 직접 캡처합니다.

**절차:**
1. Capture 탭으로 이동합니다.
2. "새로고침"을 클릭하여 연결된 디바이스를 검색합니다.
3. 드롭다운에서 디바이스를 선택합니다.
4. 디바이스에서 앱을 실행하고 캡처할 화면으로 이동합니다.
5. "스크린샷 캡처"를 클릭합니다.
6. 다른 화면으로 이동하여 반복합니다 (2~8장 권장).

**팁:**
- 가장 중요한 기능 화면을 먼저 캡처하세요.
- Play Store 첫 번째 스크린샷은 사용자의 다운로드를 결정합니다.
- 밝은 배경의 화면이 스토어에서 더 눈에 잘 띕니다.

---

### Step 3: Describe - AI 스토어 설명 생성

**목적:** Claude AI가 스크린샷을 분석하여 매력적인 스토어 설명을 자동 작성합니다.

**절차:**
1. Describe 탭으로 이동합니다.
2. 앱 이름을 입력합니다.
3. 언어를 선택합니다 (ko, en, ja 등).
4. "AI 분석 시작"을 클릭합니다.
5. 결과를 검토하고 필요 시 수정합니다:
   - 단문 설명: 검색 결과에 표시되는 짧은 문구
   - 장문 설명: 앱 상세 페이지의 전체 설명
   - 업데이트 내용: "새로운 기능" 섹션
   - 카테고리 및 키워드: ASO 최적화
6. "결과 저장"을 클릭하여 `listing.json`으로 저장합니다.

**팁:**
- AI가 생성한 내용은 반드시 검토 후 수정하세요.
- 핵심 키워드가 포함되어 있는지 확인하세요.
- 경쟁 앱의 설명을 참고하여 차별화 포인트를 추가하세요.

---

### Step 4: Manual - AI 사용설명서 생성

**목적:** 앱 스크린샷을 기반으로 사용설명서를 자동 생성합니다.

**절차:**
1. Manual 탭으로 이동합니다.
2. 앱 이름과 언어를 입력합니다.
3. "사용설명서 생성"을 클릭합니다.
4. 생성 과정 (3단계):
   - 1단계: 스크린샷에서 기능 목록 추출
   - 2단계: 기능별 상세 설명 생성
   - 3단계: Markdown 조합 및 DOCX 변환
5. 완료되면 Markdown 미리보기가 표시됩니다.
6. 출력 경로에서 .md 및 .docx 파일을 확인합니다.

---

### Step 5: AdMob - 광고 자동 설정

**목적:** Android 프로젝트에 AdMob 광고 SDK를 자동으로 설정합니다.

**절차:**
1. AdMob 탭으로 이동합니다.
2. Android 프로젝트 경로를 선택합니다.
3. AdMob App ID를 입력합니다 (Play Console > 수익화 > AdMob에서 확인).
4. "테스트 모드"를 체크합니다 (개발 중 필수).
5. 광고 유형을 선택합니다.
6. "Gradle/Manifest 주입"을 클릭합니다.
7. 생성된 Kotlin 코드 스니펫을 복사하여 프로젝트에 적용합니다.

**광고 유형:**
- **Banner:** 화면 하단에 표시되는 띠 광고
- **Interstitial:** 전면 광고 (화면 전환 시 표시)
- **Rewarded:** 보상형 광고 (사용자가 시청 후 보상 수령)
- **Native:** 앱 UI에 자연스럽게 통합되는 광고

---

### Step 6: Upload - Play Store 업로드

**목적:** 준비된 모든 자료를 Google Play Store에 일괄 업로드합니다.

**절차:**
1. Upload 탭으로 이동합니다.
2. APK/AAB 파일을 선택합니다.
3. 배포 트랙을 선택합니다:
   - `internal` - 내부 테스트 (권장: 첫 업로드)
   - `alpha` - 비공개 테스트
   - `beta` - 공개 테스트
   - `production` - 전체 공개
4. "Play Store 업로드"를 클릭합니다.
5. 업로드 진행 상황이 실시간으로 표시됩니다.

**업로드 순서 (자동 처리):**
1. Edit 세션 생성
2. APK/AAB 업로드
3. 트랙 설정
4. 리스팅 텍스트 업로드
5. 스크린샷 업로드
6. 최종 커밋

---

## 문제 해결 (FAQ)

### Q: "gradlew.bat를 찾을 수 없습니다" 오류
**A:** Android 프로젝트의 루트 폴더를 선택했는지 확인하세요. `gradlew.bat` 파일이 해당 폴더에 있어야 합니다.

### Q: ADB에서 디바이스가 검색되지 않습니다
**A:**
- USB 디버깅이 활성화되어 있는지 확인하세요.
- USB 케이블을 다시 연결하세요.
- 터미널에서 `adb devices` 명령으로 확인하세요.
- Windows 드라이버가 설치되어 있는지 확인하세요.

### Q: Claude API 분석이 실패합니다
**A:**
- Settings에서 API Key가 올바르게 입력되었는지 확인하세요.
- 인터넷 연결을 확인하세요.
- 스크린샷 파일이 존재하는지 확인하세요.
- 이미지 크기가 너무 크면 (1장당 1MB 초과) 압축이 필요할 수 있습니다.

### Q: Play Store 업로드가 실패합니다
**A:**
- 서비스 계정 JSON 파일 경로를 확인하세요.
- Play Console에서 서비스 계정 권한을 확인하세요.
- 첫 APK는 Play Console에서 수동 업로드가 필요합니다.
- 패키지 이름이 정확한지 확인하세요.
- 버전 코드가 이전 버전보다 높은지 확인하세요.

### Q: 스크린샷이 검은색으로 캡처됩니다
**A:** DRM 보호가 적용된 화면은 ADB로 캡처할 수 없습니다. 해당 화면은 수동으로 캡처하여 스크린샷 폴더에 복사하세요.

### Q: ANDROID_HOME이 설정되지 않았다는 오류
**A:** 시스템 환경 변수에 `ANDROID_HOME`을 추가하세요:
- Windows: 시스템 속성 > 환경 변수 > 시스템 변수 > 새로 만들기
- 값: Android SDK 설치 경로 (예: `C:\Users\{user}\AppData\Local\Android\Sdk`)

---

## 알려진 제한사항

1. **첫 APK 수동 업로드 필요:** Google Play Developer API는 첫 번째 APK를 Play Console에서 수동으로 업로드한 후에만 사용 가능합니다.

2. **API 할당량:** Google Play Developer API는 일일 200,000 요청으로 제한됩니다.

3. **이미지 크기:** Claude API에 전송하는 이미지는 1장당 1MB 이하가 권장됩니다. 20장 이상 동시 전송 시 토큰 제한에 걸릴 수 있습니다.

4. **DRM 보호 화면:** ADB screencap으로 캡처할 수 없습니다.

5. **Windows 전용:** 현재 Windows 환경에서만 테스트되었습니다. macOS/Linux에서의 동작은 보장되지 않습니다.

6. **Gradle DSL:** Kotlin DSL (`.gradle.kts`)과 Groovy DSL (`.gradle`) 모두 지원하지만, 복잡한 빌드 스크립트에서는 수동 확인이 필요할 수 있습니다.
