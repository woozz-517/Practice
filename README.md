<h1 align="center">📚 Practice</h1>

<p align="center"><strong>프로그래밍 기초부터 Windows 화면 개발과 영상 처리까지</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="C" src="https://img.shields.io/badge/C-394B6E?style=flat&amp;logo=c&amp;logoColor=white"> <img alt="C++" src="https://img.shields.io/badge/C%2B%2B-00599C?style=flat&amp;logo=cplusplus&amp;logoColor=white"> <img alt="Python" src="https://img.shields.io/badge/Python-326C99?style=flat&amp;logo=python&amp;logoColor=white"> <img alt="MySQL" src="https://img.shields.io/badge/MySQL-336884?style=flat&amp;logo=mysql&amp;logoColor=white"> <img alt="OpenCV" src="https://img.shields.io/badge/OpenCV-5150BA?style=flat&amp;logo=opencv&amp;logoColor=white"> <img alt="PyTorch" src="https://img.shields.io/badge/PyTorch-BA4226?style=flat&amp;logo=pytorch&amp;logoColor=white"></p>

<p align="center"><a href="https://github.com/woozz-517">프로필</a> · <a href="#languages">언어 기초</a> · <a href="#desktop">Windows와 통신</a> · <a href="#database">데이터베이스</a> · <a href="#vision">영상 처리와 딥러닝</a></p>

모블교육센터평생교육원에서 머신비전과 제조 장비 제어 소프트웨어 개발을 배우며 작성한 실습 코드입니다.

<a name="languages"></a>

## 💻 언어 기초

| 언어 | 배운 내용 |
| --- | --- |
| **[C](C/C/)** | 조건문과 반복문, 함수, 배열을 익혔습니다. 함수에 변수의 주소를 전달해 [포인터](C/C/131.%20포인터%20데이터%20교환.c)로 원본 값을 바꾸고, 입력 크기에 맞춰 [메모리를 할당하고 해제](C/C/166.%20동적메모리%20할당.c)했습니다. |
| **[C# 기본 문법](CSharp/Hello/)** | [열거형](CSharp/Hello/022_enum.cs)으로 값에 이름을 붙이고 [조건문](CSharp/Hello/037_switch.cs)으로 실행 흐름을 나눴습니다. [2차원 배열](CSharp/Hello/062_GetLength.cs)의 행과 열을 중첩 반복문으로 순회했습니다. |
| **[C# 객체와 자료구조](CSharp/CH7/)** | [추상 클래스와 인터페이스](CSharp/CH7/099_interface.cs)를 사용해 공통 동작과 일부 클래스에만 필요한 기능을 구분했습니다. 같은 순서로 값을 넣어도 [큐](CSharp/CH7/110_Queue.cs)와 [스택](CSharp/CH7/111_Stack.cs)에서 꺼내는 순서가 어떻게 달라지는지 비교했습니다. |
| **[C++](Cpp/)** | 생성자와 소멸자의 역할을 익히고, [순수 가상 함수](Cpp/Doc/021_Pure_virtual.cpp)를 파생 클래스마다 다르게 구현했습니다. [벡터](Cpp/Doc/026_vector.cpp)에 원소를 추가하고 반복자로 순회했습니다. |
| **[Python](Python/)** | 리스트에서 조건에 맞는 값을 골라 [딕셔너리](Python/134_dictionary_comprehension.py)를 만들었습니다. 자식 클래스에서 [메서드를 재정의](Python/156_inheritance_override.py)하고 `super()`로 부모 클래스의 구현을 호출하는 법을 배웠습니다. |

<a name="desktop"></a>

## 🖥️ Windows 프로그래밍과 TCP 통신

### [C# · 이벤트와 WinForms](CSharp/FirstForm/)

[델리게이트](CSharp/CH7/115_MultiDelegate.cs)에 여러 메서드를 연결해 호출 순서를 확인하고, [별도 스레드](CSharp/CH7/119_Thread.cs)에서 실행한 작업과 메인 스레드의 실행 흐름을 비교했습니다.

WinForms에서는 [버튼 클릭과 타이머 이벤트](CSharp/FirstForm/Form025.cs#L50-L69)를 각각 처리했습니다. 버튼을 누르면 타이머를 시작하고 `Tick`이 발생할 때마다 진행률을 갱신했습니다.

### [C++ · MFC](MFC/)

[TCP 클라이언트](MFC/workspace/mfc_TCPClient2/TCPClient2Dlg.cpp#L164-L215)에서 서버에 연결하고 소켓으로 문자열을 보내는 법을 익혔습니다. [서버](MFC/workspace/mfc_0904_ex5/mfc_0904_ex5Doc.cpp#L199-L235)에서는 연결 요청, 데이터 수신, 접속 종료를 각각의 이벤트로 처리했습니다.

<a name="database"></a>

## 🗄️ 데이터베이스와 화면 연동

- **[MySQL](MySQL/)**에서는 [내부 조인과 외부 조인](MySQL/sql2.sql#L7-L29)의 결과를 비교하며 연결할 행이 없을 때 어떤 데이터가 결과에 남는지 확인했습니다. [단일 열 인덱스와 복합 인덱스](MySQL/sql_index.sql#L79-L105)를 만드는 법도 익혔습니다.
- **[C# · MySQL 연동](CSharp/StudentManager/)**에서는 [화면의 입력 검증](CSharp/StudentManager/Froms/MainForm.cs#L187-L227)과 [데이터베이스 조회·저장](CSharp/StudentManager/Data/StudentRepository.cs#L28-L122)을 별도 클래스로 나눴습니다. 비동기 저장이 끝나면 목록을 다시 조회해 화면에 반영했습니다.

<a name="vision"></a>

## 🔬 영상 처리와 딥러닝

### [C++ · OpenCV](OpenCV/)

| 주제 | 배운 내용 |
| --- | --- |
| 이진화 | 영상 전체에 [같은 임계값](OpenCV/Workspace/OpenCV/opencv_0910/047_trackbar_threshold.cpp)을 적용하는 방식과 주변 밝기에 따라 기준을 정하는 [적응형 이진화](OpenCV/Workspace/OpenCV/opencv_0910/049_adaptiveThreshold_trackbar.cpp)의 차이를 익혔습니다. |
| 잡음 제거 | 침식과 팽창의 순서에 따라 결과가 달라집니다. [열기](OpenCV/Workspace/OpenCV/opencv_0915/102_morphologyEx_OPEN.cpp)로 작은 흰 점을 없애고, [닫기](OpenCV/Workspace/OpenCV/opencv_0915/103_morphologyEx_CLOSE.cpp)로 흰 영역 안의 작은 틈을 메우는 법을 익혔습니다. |
| 영역 분석 | [HSV 색상 범위](OpenCV/Workspace/OpenCV/opencv_0917/test9.cpp#L6-L47)를 지정해 카메라 영상에서 녹색 영역을 분리했습니다. [연결 요소 분석](OpenCV/Workspace/OpenCV/opencv_0917/123_connectedComponentsWithStats.cpp#L19-L58)으로 각 영역의 면적과 중심 좌표를 구했습니다. |

### [PyTorch](DeepLearning/) · [YOLO](DeepLearning_YOLO/)

- **이미지 분류**에서는 [MNIST](DeepLearning/003_MNIST.py)의 학습용 데이터와 평가용 데이터를 구분했습니다. 손글씨 이미지를 28×28 픽셀로 맞추고 정규화한 뒤, [학습된 CNN으로 숫자를 예측](DeepLearning/007_CNN_COLAB.py#L38-L62)하는 과정을 익혔습니다.
- **[객체 검출](DeepLearning_YOLO/ch7_yolo.ipynb)**에서는 물체의 종류와 위치가 담긴 PASCAL VOC 라벨을 YOLO 형식으로 변환하고, 이미지와 라벨을 짝지어 학습용과 검증용으로 나누는 법을 배웠습니다.

<details>
<summary>🧰 실습 코드 실행 방법</summary>

- **C#** 기초 실습은 .NET 6을 사용합니다. Visual Studio에서 [Hello](CSharp/Hello/Hello.sln) 또는 [CH7](CSharp/CH7/CH7.sln) 솔루션을 열고 실행할 파일의 주석을 해제합니다. 한 프로젝트에서 `Main`은 하나만 활성화합니다.
- **WinForms**의 [학생 관리 프로그램](CSharp/StudentManager/)은 .NET 8과 MySQL이 필요합니다. SQL 파일은 실습용 데이터베이스에서 실행합니다.
- **C · C++ · MFC · OpenCV**는 각 폴더의 Visual Studio 프로젝트를 사용합니다. 주석 처리된 코드는 실행할 예제만 활성화하고, 영상 처리 예제에 따라 입력 이미지나 카메라를 준비합니다.
- **Python** 기초 실습은 Python 3으로 실행합니다. 딥러닝 실습은 파일에 따라 데이터셋, 모델 가중치, Colab 환경이 필요합니다.

</details>
