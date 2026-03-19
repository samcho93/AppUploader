# Play Deploy Assistant

Android 앱을 Google Play Store에 배포하기 위한 전 과정을 자동화하는 **C# WPF 데스크탑 도구**입니다.

Claude API (Vision)를 활용하여 스크린샷 분석, 스토어 설명 생성, 사용설명서 자동 작성을 지원합니다.

---

## 주요 기능

| 단계 | 기능 | 설명 |
|------|------|------|
| 1. Build | APK/AAB 빌드 | Gradle 빌드 실행 및 APK 서명 |
| 2. Capture | 스크린샷 캡처 | ADB로 디바이스 스크린샷 캡처 및 Play Store 규격 리사이즈 |
| 3. Describe | 스토어 설명 생성 | Claude AI가 스크린샷을 분석하여 리스팅 텍스트 자동 생성 |
| 4. Manual | 사용설명서 생성 | Claude AI가 스크린샷 기반 사용설명서를 Markdown/DOCX로 생성 |
| 5. AdMob | 광고 설정 | build.gradle 및 AndroidManifest.xml에 AdMob 자동 주입 |
| 6. Upload | Play Store 업로드 | Google Play Developer API로 APK, 리스팅, 스크린샷 일괄 업로드 |

---

## 기술 스택

- **플랫폼:** .NET 8 + WPF
- **아키텍처:** MVVM (CommunityToolkit.Mvvm)
- **UI 테마:** MaterialDesignInXamlToolkit
- **AI:** Anthropic Claude API (Vision)
- **이미지 처리:** SixLabors.ImageSharp
- **문서 생성:** DocumentFormat.OpenXml
- **Play Store API:** Google.Apis.AndroidPublisher.v3

---

## 사전 준비

### 필수 환경 변수
```
ANDROID_HOME = C:\Users\{user}\AppData\Local\Android\Sdk
JAVA_HOME    = C:\Program Files\Java\jdk-17
```

### 필수 도구
- **Android SDK** (platform-tools, build-tools 포함)
- **ADB** (디바이스 연결용)
- **.NET 8 SDK**

### 선택 사항
- **Claude API Key** (스토어 설명 / 사용설명서 AI 생성용)
- **Google Play 서비스 계정 JSON** (Play Store 업로드용)
- **Keystore** (APK 서명용)

---

## 빌드 및 실행

```bash
# 솔루션 복원 및 빌드
dotnet restore PlayDeployAssistant.sln
dotnet build PlayDeployAssistant.sln

# 실행
dotnet run --project PlayDeployAssistant
```

---

## 파이프라인 단계별 상세 설명

### 1단계: Build (APK/AAB 빌드)

Android 프로젝트를 Gradle로 빌드합니다.

**사용 방법:**
1. "찾아보기" 버튼으로 Android 프로젝트 폴더를 선택합니다.
2. Gradle Task를 선택합니다 (기본: `assembleRelease`).
3. "빌드 시작" 버튼을 클릭합니다.
4. 빌드 완료 후 필요 시 "APK 서명" 버튼으로 서명합니다.

**지원 Task:**
- `assembleRelease` - Release APK 생성
- `assembleDebug` - Debug APK 생성
- `bundleRelease` - AAB (App Bundle) 생성

**주의사항:**
- Windows에서는 `gradlew.bat`이 자동으로 사용됩니다.
- `ANDROID_HOME`, `JAVA_HOME` 환경변수가 설정되어 있어야 합니다.
- Release 빌드에는 Keystore가 필요합니다.

---

### 2단계: Capture (스크린샷 캡처)

ADB를 사용하여 연결된 Android 디바이스/에뮬레이터에서 스크린샷을 캡처합니다.

**사용 방법:**
1. "새로고침" 버튼으로 연결된 디바이스 목록을 불러옵니다.
2. 드롭다운에서 디바이스를 선택합니다.
3. 앱에서 원하는 화면으로 이동한 후 "스크린샷 캡처" 버튼을 클릭합니다.
4. 각 화면마다 반복하여 2~8장의 스크린샷을 캡처합니다.

**Play Store 스크린샷 규격:**

| 유형 | 해상도 | 장수 |
|------|--------|------|
| 휴대폰 (세로) | 1080 x 1920 | 2~8장 |
| 7인치 태블릿 | 1200 x 1920 | 1~8장 |
| 10인치 태블릿 | 1920 x 1200 | 1~8장 |

**주의사항:**
- USB 디버깅이 활성화되어 있어야 합니다.
- DRM 보호 화면은 검은색으로 캡처될 수 있습니다.

---

### 3단계: Describe (스토어 설명 AI 생성)

Claude AI (Vision)가 스크린샷을 분석하여 Google Play Store 리스팅 텍스트를 자동 생성합니다.

**사용 방법:**
1. Settings에서 Claude API Key를 설정합니다.
2. 앱 이름과 언어를 입력합니다.
3. "AI 분석 시작" 버튼을 클릭합니다.
4. 생성된 텍스트를 검토하고 필요 시 수정합니다.
5. "결과 저장" 버튼으로 JSON 파일로 저장합니다.

**자동 생성 항목:**

| 항목 | 글자 수 |
|------|---------|
| 단문 설명 | 80자 이내 |
| 장문 설명 | 4,000자 이내 |
| 업데이트 내용 | 500자 이내 |
| 카테고리 | 자동 분류 |
| 키워드 | ASO 최적화 |

---

### 4단계: Manual (사용설명서 AI 생성)

Claude AI가 스크린샷을 기반으로 앱 사용설명서를 자동 생성합니다.

**사용 방법:**
1. 앱 이름과 언어를 입력합니다.
2. "사용설명서 생성" 버튼을 클릭합니다.
3. 생성이 완료되면 Markdown 미리보기와 파일 경로가 표시됩니다.

**출력 형식:**
- **Markdown (.md)** - GitHub, Notion 등에서 사용
- **DOCX (.docx)** - Microsoft Word 호환

**사용설명서 구조:**
1. 앱 소개
2. 시작하기 (설치 / 첫 실행)
3. 주요 기능별 사용법
4. 설정 안내
5. FAQ
6. 문의 / 지원

---

### 5단계: AdMob (광고 설정 자동화)

Android 프로젝트의 Gradle 파일과 AndroidManifest.xml에 AdMob 설정을 자동 주입합니다.

**사용 방법:**
1. Android 프로젝트 경로를 선택합니다.
2. AdMob App ID를 입력합니다.
3. 광고 유형을 선택합니다 (banner, interstitial, rewarded, native).
4. "Gradle/Manifest 주입" 버튼을 클릭합니다.
5. 생성된 Kotlin 코드 스니펫을 프로젝트에 복사합니다.

**자동 수행 작업:**
- `app/build.gradle`에 play-services-ads 의존성 추가
- `AndroidManifest.xml`에 APPLICATION_ID 메타데이터 주입
- 수정 전 원본 파일을 `.bak`으로 백업

**주의사항:**
- 개발 중에는 반드시 "테스트 모드"를 사용하세요.
- 실제 광고 ID를 테스트에 사용하면 AdMob 계정이 정지될 수 있습니다.

---

### 6단계: Upload (Play Store 업로드)

Google Play Developer API를 사용하여 APK, 스토어 리스팅, 스크린샷을 일괄 업로드합니다.

**사용 방법:**
1. Settings에서 서비스 계정 JSON 파일과 패키지 이름을 설정합니다.
2. APK/AAB 파일을 선택합니다.
3. 배포 트랙을 선택합니다.
4. "Play Store 업로드" 버튼을 클릭합니다.

**배포 트랙:**

| 트랙 | 설명 |
|------|------|
| internal | 내부 테스트 (최대 100명) |
| alpha | 비공개 테스트 |
| beta | 공개 테스트 |
| production | 프로덕션 배포 |

**사전 준비:**
1. [Google Play Console](https://play.google.com/console)에서 앱을 생성합니다.
2. 설정 > API 액세스에서 서비스 계정을 생성합니다.
3. 서비스 계정 JSON 키를 다운로드합니다.
4. 서비스 계정에 "릴리즈 관리자" 이상 권한을 부여합니다.
5. 첫 APK는 Play Console에서 수동으로 업로드합니다.

---

## Settings (전역 설정)

Settings 페이지에서 모든 구성을 관리합니다.

**일반 설정:**
- 출력 기본 디렉터리 - 빌드 결과물, 스크린샷, 문서가 저장되는 기본 경로
- 기본 언어 - 스토어 설명 및 사용설명서 생성 언어

**Claude API 설정:**
- API Key - [Anthropic Console](https://console.anthropic.com)에서 발급
- 모델 - 사용할 Claude 모델 (기본: claude-opus-4-5-20251101)
- Max Tokens - 응답 최대 토큰 수

**Play Store 설정:**
- 서비스 계정 JSON - Google Play Developer API 인증 키
- 패키지 이름 - 앱의 고유 패키지 이름 (예: com.example.myapp)
- 기본 배포 트랙 - 업로드 시 기본 트랙

---

## 프로젝트 구조

```
PlayDeployAssistant/
├── PlayDeployAssistant.sln
├── PlayDeployAssistant/
│   ├── Models/           # 도메인 모델
│   ├── Views/            # WPF 뷰 (XAML)
│   │   ├── Pages/        # 각 단계별 페이지
│   │   └── Dialogs/      # 다이얼로그
│   ├── ViewModels/       # MVVM ViewModel
│   ├── Services/         # 비즈니스 로직
│   │   ├── Builder/      # Gradle 빌드
│   │   ├── Capture/      # ADB 스크린샷
│   │   ├── ClaudeApi/    # Claude AI
│   │   ├── AdMob/        # 광고 설정
│   │   ├── PlayStore/    # Play Store API
│   │   └── Settings/     # 앱 설정
│   ├── Infrastructure/   # 공통 인프라
│   ├── Converters/       # XAML 컨버터
│   └── Resources/        # 스타일, 아이콘
```

---

## 보안 주의사항

- `appsettings.json`에 API 키가 포함되므로 **절대 Git에 커밋하지 마세요**.
- 서비스 계정 JSON 키 파일도 `.gitignore`에 포함되어 있습니다.
- AdMob 개발 중에는 반드시 테스트 광고 ID를 사용하세요.

---

## 라이선스

이 프로젝트는 내부 도구로 제작되었습니다.
