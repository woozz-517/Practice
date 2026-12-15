//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_frame;
//
//	// 카메라에서 이미지를 캡처하기 위해 VideoCapture 객체를 생성하여 카메라와 연결
//	// 카메라의 인덱스를 전달인자로 사용
//	// PC에 처음 연결한 카메라의 인덱스는 0, 2번째로 연결한 카메라의 인덱스는 1...
//	// 이런 식으로 PC에 카메라를 연결한 순서에 맞추어 카메라에 접근할 때 사용하는 인덱스가 부여됨
//	// 카메라가 빨리 켜지도록 하는 설정
//	VideoCapture cap(0, CAP_DSHOW);
//
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없습니다." << endl;
//		return -1;
//	}
//
//	// 카메라에서 이미지 캡처와 윈도우에 이미지를 보여주는 것을 반복하면 
//	// 동영상처럼 보이게 됨, 무한반복
//	while (1)
//	{
//		// 카메라에서 이미지를 읽어옴, 재생되는 비디오의 한 프레임씩 읽음
//		// 비디오 프레임을 제대로 읽었다면 ret값이 True가 되고, 실패하면 False가 됨
//		bool ret = cap.read(img_frame);
//
//		// ret==false, 프레임을 제대로 읽지 못했을 경우
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//
//		imshow("Color", img_frame);
//
//		// 1ms동안 키입력 기다림
//		// 프레임 표시와 키 입력 처리를 동시에 하기 위해 매우 자주 사용
//		int key = waitKey(1);
//
//		// ESC키가 입력되었다면 반복을 중지
//		if (key == 27)
//			break;
//	}
//
//	// 카메라 연결 해제
//	cap.release();
//}