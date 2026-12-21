<h1 align="center">📚 Practice</h1>

<p align="center"><strong>언어 기초 · Windows 프로그래밍 · 데이터베이스 · 컴퓨터 비전</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="C" src="https://img.shields.io/badge/C-394B6E?style=flat&amp;logo=c&amp;logoColor=white"> <img alt="C++" src="https://img.shields.io/badge/C%2B%2B-00599C?style=flat&amp;logo=cplusplus&amp;logoColor=white"> <img alt="Python" src="https://img.shields.io/badge/Python-326C99?style=flat&amp;logo=python&amp;logoColor=white"> <img alt="MySQL" src="https://img.shields.io/badge/MySQL-336884?style=flat&amp;logo=mysql&amp;logoColor=white"> <img alt="OpenCV" src="https://img.shields.io/badge/OpenCV-5150BA?style=flat&amp;logo=opencv&amp;logoColor=white"> <img alt="PyTorch" src="https://img.shields.io/badge/PyTorch-BA4226?style=flat&amp;logo=pytorch&amp;logoColor=white"></p>

<p align="center"><a href="https://github.com/woozz-517">프로젝트 목록</a> · <a href="#languages">언어 기초</a> · <a href="#desktop">Windows · 통신 · SQL</a> · <a href="#vision">영상 처리 · 딥러닝</a></p>

2026년 6월부터 모블교육센터평생교육원에서 **융합_머신비전을 활용한 AI 기반의 첨단제조 분야 제어 SW개발과정**을 수강하고 있습니다. 이 저장소에는 수업에서 작성한 예제와 실습 코드를 과목별로 모았습니다.

## 🔗 실습에서 프로젝트로

| 수업에서 작성한 코드 | 프로젝트에서 구현한 기능 |
| --- | --- |
| **C#** · [열거형](CSharp/Hello/022_enum.cs)으로 상태를 구분하고 [조건문](CSharp/Hello/037_switch.cs)으로 실행할 코드 선택 | [MiniFab](https://github.com/woozz-517/MiniFab/blob/main/line_controller/Application/IntegratedConcurrentFeed.cs#L45-L119)에서 로봇의 픽업 신호가 오면 라인 운전 상태와 명령 번호를 확인해 이전 작업의 신호를 걸러냈습니다. |
| **WinForms** · [타이머](CSharp/FirstForm/Form025.cs#L50-L69)로 진행률을 갱신하고 100에 도달하면 정지 | [PipePressureTest](https://github.com/woozz-517/PipePressureTest/blob/main/src/Forms/Inspection/MainForm.cs#L542-L583)에서 가압과 압력 유지에 각각 타이머를 두고, 목표 압력에 도달하면 두 번째 타이머를 시작했습니다. |
| **C# · MySQL** · 학생 정보를 [등록한 뒤 목록을 다시 조회](CSharp/StudentManager/Froms/MainForm.cs#L187-L227)해 화면 갱신 | [TimeBudget](https://github.com/woozz-517/TimeBudget#role)에서 미리 본 일정과 저장 직전의 배정 결과가 일치하는지 확인하고, 저장에 성공하면 홈과 달력을 갱신했습니다. |
| **MFC · TCP** · [서버에 연결해 문자열 전송](MFC/workspace/mfc_TCPClient2/TCPClient2Dlg.cpp#L164-L215) | [PerfectPilot](https://github.com/woozz-517/PerfectPilot#role)에서 조종기 입력을 PC로 보내고 같은 연결로 게임의 조준 상태와 경고를 돌려보냈습니다. |
| **C++ · OpenCV** · [영상에서 영역별 위치와 크기 계산](OpenCV/Workspace/OpenCV/opencv_0917/123_connectedComponentsWithStats.cpp#L34-L49) | [ManufacturingInspection](https://github.com/woozz-517/ManufacturingInspection#design)에서 칩 몸통 양 끝과 핀 간격을 기준으로 각 핀의 위치를 잡고 누락된 핀을 찾았습니다. |

<a name="languages"></a>

## 💻 언어 기초

| 폴더 | 실습 내용 |
| --- | --- |
| **[C# 기본 문법](CSharp/Hello/)** | 자료형, [열거형](CSharp/Hello/022_enum.cs), [조건 분기](CSharp/Hello/037_switch.cs), 반복문과 배열 |
| **[C# 클래스와 자료구조](CSharp/CH7/)** | 클래스와 상속, [인터페이스](CSharp/CH7/099_interface.cs), [큐](CSharp/CH7/110_Queue.cs), 델리게이트와 [스레드](CSharp/CH7/119_Thread.cs) |
| [C](C/C/) | 제어문, 함수와 재귀 호출, 배열, 포인터와 메모리 |
| [C++](Cpp/workspace/) | 클래스, 생성자, 오버로딩과 객체 관리 |
| [Python](Python/) | 자료구조, 함수, 상속과 메서드 재정의 |

### C# 실습 · 큐에 넣은 순서대로 꺼내기

[큐 실습](CSharp/CH7/110_Queue.cs)에서는 `Enqueue`로 1부터 5까지 넣고, 큐가 빌 때까지 `Dequeue`로 하나씩 꺼냅니다. 장비 명령을 접수한 순서대로 처리할 때도 이 선입선출 방식을 쓸 수 있습니다.

1. [CH7 솔루션](CSharp/CH7/CH7.sln)을 Visual Studio에서 엽니다.
2. `110_Queue.cs`의 전체 코드를 선택하고 `Ctrl+K`, `Ctrl+U`를 차례로 눌러 주석을 한 번 해제합니다.
3. `Ctrl+F5`로 실행하면 `1 2 3 4 5`가 출력됩니다.

`Hello`와 `CH7`은 한 프로젝트에 여러 예제가 있어 파일별로 주석 처리해 두었습니다. 다른 예제로 바꿀 때는 기존 파일을 다시 주석 처리해 `Main`이 하나만 남도록 합니다.

<details>
<summary>Python으로 상속과 메서드 재정의 실습하기</summary>

[도형 상속 예제](Python/156_inheritance_override.py)에서는 자식 클래스가 `super()`로 부모의 메서드를 호출한 뒤 원의 면적을 계산합니다. Python 3 표준 라이브러리만 사용합니다.

```bash
python Python/156_inheritance_override.py
```

`2`를 입력하면 부모 메서드가 사각형 면적 `4.0`을 먼저 출력하고 마지막 줄에 `원의 면적: 12.566370614359172`가 표시됩니다.

</details>

<a name="desktop"></a>

## 🖥️ Windows 프로그래밍과 통신, SQL

| 분야 | 주요 예제 | 살펴볼 내용 |
| --- | --- | --- |
| [C# WinForms](CSharp/) | [폼과 대화상자](CSharp/FirstForm/) · [학생 관리 프로그램](CSharp/StudentManager/) | 입력값을 확인한 뒤 [MySQL에 비동기로 저장·조회](CSharp/StudentManager/Data/StudentRepository.cs#L28-L80)하고 결과를 표에 표시 |
| [MFC](MFC/) | [TCP 클라이언트](MFC/workspace/mfc_TCPClient2/) | 서버 연결과 해제, 입력한 문자열 끝에 줄바꿈을 붙여 전송 |
| [MySQL](MySQL/) | [인덱스 실습](MySQL/sql_index.sql) | 단일 열과 복합 인덱스 생성 및 비교 |

<a name="vision"></a>

## 🔬 영상 처리와 딥러닝

| 분야 | 주요 예제 | 살펴볼 내용 |
| --- | --- | --- |
| [OpenCV](OpenCV/) | [웹캠 색상 분리](OpenCV/Workspace/OpenCV/opencv_0917/test9.cpp#L6-L47) · [연결 요소 분석](OpenCV/Workspace/OpenCV/opencv_0917/123_connectedComponentsWithStats.cpp) | HSV 범위로 녹색 영역을 추출해 원본과 비교하거나, 경계 영상에서 각 영역의 위치와 크기 확인 |
| [PyTorch](DeepLearning/) | [MNIST 데이터 불러오기](DeepLearning/003_MNIST.py) · [CNN](DeepLearning/007_CNN_COLAB.py) | 학습·평가 데이터 구분과 이미지 분류 |
| [YOLO](DeepLearning_YOLO/) | [객체 검출 노트북](DeepLearning_YOLO/ch7_yolo.ipynb) | Colab에서 데이터 준비, 학습과 추론 |

## 🧰 실행 환경

- C# 기초 예제는 .NET 6 콘솔 프로젝트입니다. Visual Studio에서 각 솔루션을 열어 실행합니다.
- WinForms 타이머 예제는 .NET 6을 사용합니다. [시작 코드](CSharp/FirstForm/Program.cs)에서 `Application.Run(new Modal1());`을 `Application.Run(new Form025());`으로 바꾸면 해당 폼이 열립니다. 학생 관리 프로그램은 .NET 8과 MySQL이 필요합니다.
- C·C++·MFC 예제는 각 폴더의 Visual Studio 프로젝트에서 엽니다. 여러 실습이 들어 있는 경우 실행할 예제의 `main`만 활성화합니다.
- TCP 클라이언트는 8000번 포트에서 연결을 받는 서버가 필요합니다. 웹캠 색상 분리 예제는 Windows의 기본 카메라를 사용하며 `Esc`로 종료합니다.
- OpenCV 실습 중에는 원본을 주석으로 보관한 파일이 있습니다. 실행할 코드의 주석을 풀고, 파일을 읽는 예제는 코드에 지정된 경로에 이미지를 준비합니다.
- SQL은 연습용 데이터베이스에서 실행합니다. PyTorch와 YOLO 예제는 각 파일에서 사용하는 패키지와 데이터셋이 필요합니다.
