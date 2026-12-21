<h1 align="center">📚 Practice</h1>

<p align="center"><strong>프로그래밍 기초부터 Windows 화면 개발과 영상 처리까지</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="C" src="https://img.shields.io/badge/C-394B6E?style=flat&amp;logo=c&amp;logoColor=white"> <img alt="C++" src="https://img.shields.io/badge/C%2B%2B-00599C?style=flat&amp;logo=cplusplus&amp;logoColor=white"> <img alt="Python" src="https://img.shields.io/badge/Python-326C99?style=flat&amp;logo=python&amp;logoColor=white"> <img alt="MySQL" src="https://img.shields.io/badge/MySQL-336884?style=flat&amp;logo=mysql&amp;logoColor=white"> <img alt="OpenCV" src="https://img.shields.io/badge/OpenCV-5150BA?style=flat&amp;logo=opencv&amp;logoColor=white"> <img alt="PyTorch" src="https://img.shields.io/badge/PyTorch-BA4226?style=flat&amp;logo=pytorch&amp;logoColor=white"></p>

<p align="center"><a href="https://github.com/woozz-517">프로필</a> · <a href="#languages">언어 기초</a> · <a href="#desktop">Windows와 통신</a> · <a href="#database">데이터베이스</a> · <a href="#vision">영상 처리와 딥러닝</a></p>

모블교육센터평생교육원에서 머신비전과 제조 장비 제어 소프트웨어 개발을 배우며 작성한 실습 코드입니다.

<a name="languages"></a>

## 💻 언어 기초

### [C](C/C/)

- **기본 문법** — 자료형, 연산자, 조건문, 반복문, 함수와 재귀 호출
- **자료 표현과 메모리** — 배열, 문자열, 구조체, 포인터, 동적 메모리 할당과 해제

### [C#](CSharp/)

- **기본 문법** — 자료형, 열거형, 조건문, 반복문, 다차원 배열
- **객체지향** — 클래스와 상속, 다형성, 추상 클래스와 인터페이스
- **자료구조** — `List`와 `Dictionary`의 조회 방식, `Queue`와 `Stack`의 처리 순서
- **실행 흐름** — 델리게이트와 이벤트, 메인 스레드와 작업 스레드

### [C++](Cpp/)

- **객체와 메모리** — 참조자, 생성자와 소멸자, `new`와 `delete`
- **객체지향과 STL** — 함수 오버로딩, 상속과 가상 함수, `vector`와 반복자

### [Python](Python/)

- **자료구조** — 리스트, 튜플, 집합, 딕셔너리와 컴프리헨션
- **객체지향** — 클래스와 상속, 메서드 재정의, `super()` 호출

<a name="desktop"></a>

## 🖥️ Windows 프로그래밍과 TCP 통신

### [C# · WinForms](CSharp/FirstForm/)

- **화면 구성** — 폼과 컨트롤, 모달·모델리스 대화상자, 폼 간 데이터 전달
- **이벤트 처리** — 버튼 클릭, 타이머 시작과 정지, `Tick`에 따른 진행률 갱신

### [C++ · MFC](MFC/workspace/)

- **Windows 메시지** — 메시지 맵, 마우스 입력, 화면 그리기
- **TCP 소켓** — 클라이언트의 연결·송신, 서버의 접속·수신·종료 처리

<a name="database"></a>

## 🗄️ 데이터베이스와 화면 연동

### [MySQL](MySQL/)

- **데이터 조회** — 조건 검색, 그룹별 집계, 내부 조인과 외부 조인 비교
- **인덱스** — 단일 열 인덱스와 복합 인덱스 구성

### [C# · MySQL 연동](CSharp/StudentManager/)

- **화면과 데이터 처리** — 입력값 검증과 SQL 실행을 별도 클래스로 분리
- **비동기 처리** — 등록·수정·삭제 후 목록 재조회와 화면 갱신

<a name="vision"></a>

## 🔬 영상 처리와 딥러닝

### [C++ · OpenCV](OpenCV/)

- **영상 분할** — 전역·적응형 이진화 비교, HSV 색상 범위로 영역 분리
- **잡음 제거** — 침식과 팽창, 열기와 닫기 연산의 차이
- **형태 분석** — Canny 에지 검출, 연결 요소의 면적과 중심 좌표 계산

### [PyTorch](DeepLearning/) · [YOLO](DeepLearning_YOLO/)

- **이미지 분류** — MNIST 손글씨 이미지 정규화, CNN의 예측값과 확률 확인
- **객체 검출** — PASCAL VOC 라벨을 YOLO 형식으로 변환, 학습·검증 데이터 분리

<details>
<summary>🧰 실습 코드 실행 방법</summary>

- **C#** 기초 예제는 .NET 6을 사용합니다. `Hello`와 `CH7`에서는 실행할 파일 하나의 주석만 해제합니다.
- **학생 관리 프로그램**은 .NET 8과 MySQL이 필요합니다. SQL은 실습용 DB에서 실행합니다.
- **C · C++ · MFC · OpenCV**는 Visual Studio에서 실행할 예제만 활성화합니다. 영상 처리 예제에 따라 입력 이미지나 카메라가 필요합니다.
- **Python 3** 기반 딥러닝 예제는 파일에 따라 데이터셋, 모델 가중치, Colab 환경이 필요합니다.

</details>
