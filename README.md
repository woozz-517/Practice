<h1 align="center">📚 Practice</h1>

<p align="center"><strong>언어 기초 · Windows 프로그래밍 · 데이터베이스 · 컴퓨터 비전</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="C" src="https://img.shields.io/badge/C-394B6E?style=flat&amp;logo=c&amp;logoColor=white"> <img alt="C++" src="https://img.shields.io/badge/C%2B%2B-00599C?style=flat&amp;logo=cplusplus&amp;logoColor=white"> <img alt="Python" src="https://img.shields.io/badge/Python-326C99?style=flat&amp;logo=python&amp;logoColor=white"> <img alt="MySQL" src="https://img.shields.io/badge/MySQL-336884?style=flat&amp;logo=mysql&amp;logoColor=white"> <img alt="OpenCV" src="https://img.shields.io/badge/OpenCV-5150BA?style=flat&amp;logo=opencv&amp;logoColor=white"> <img alt="PyTorch" src="https://img.shields.io/badge/PyTorch-BA4226?style=flat&amp;logo=pytorch&amp;logoColor=white"></p>

<p align="center"><a href="https://github.com/woozz-517">프로젝트 목록</a> · <a href="#languages">언어 기초</a> · <a href="#desktop">Windows · SQL</a> · <a href="#vision">영상 처리 · 딥러닝</a></p>

교육 과정에서 작성한 연습 코드입니다. C#은 기본 문법부터 클래스와 자료구조, WinForms 화면과 MySQL 연동까지 실습했습니다.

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

## 🖥️ Windows 프로그래밍과 SQL

| 분야 | 주요 예제 | 살펴볼 내용 |
| --- | --- | --- |
| [C# WinForms](CSharp/) | [폼과 대화상자](CSharp/FirstForm/) · [학생 관리 프로그램](CSharp/StudentManager/) | 화면 입력 처리, 데이터 모델과 DB 접근 코드의 분리 |
| [MFC](MFC/) | [TCP 클라이언트](MFC/workspace/mfc_TCPClient2/) | Windows 화면과 소켓 통신 연결 |
| [MySQL](MySQL/) | [인덱스 실습](MySQL/sql_index.sql) | 단일 열과 복합 인덱스 생성 및 비교 |

<a name="vision"></a>

## 🔬 영상 처리와 딥러닝

| 분야 | 주요 예제 | 살펴볼 내용 |
| --- | --- | --- |
| [OpenCV](OpenCV/) | [연결 요소 분석](OpenCV/Workspace/OpenCV/opencv_0917/123_connectedComponentsWithStats.cpp) | Canny로 추출한 경계에서 연결된 영역의 위치와 크기 확인 |
| [PyTorch](DeepLearning/) | [MNIST 데이터 불러오기](DeepLearning/003_MNIST.py) · [CNN](DeepLearning/007_CNN_COLAB.py) | 학습·평가 데이터 구분과 이미지 분류 |
| [YOLO](DeepLearning_YOLO/) | [객체 검출 노트북](DeepLearning_YOLO/ch7_yolo.ipynb) | Colab에서 데이터 준비, 학습과 추론 |

## 🧰 실행 환경

- C# 기초 예제는 .NET 6 콘솔 프로젝트입니다. Visual Studio에서 각 솔루션을 열어 실행합니다.
- C·C++·MFC 예제는 각 폴더의 Visual Studio 프로젝트에서 엽니다. 여러 실습이 들어 있는 경우 실행할 예제의 `main`만 활성화합니다.
- OpenCV 실습 중에는 원본을 주석으로 보관한 파일이 있습니다. 실행할 코드의 주석을 풀고, 파일을 읽는 예제는 코드에 지정된 경로에 이미지를 준비합니다.
- SQL은 연습용 데이터베이스에서 실행합니다. PyTorch와 YOLO 예제는 각 파일에서 사용하는 패키지와 데이터셋이 필요합니다.
