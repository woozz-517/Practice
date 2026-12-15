//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//static void on_trackbar(int, void*)
//{
//}
//
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없습니다.";
//		return -1;
//	}
//
//	Mat img_color;
//	Mat img_gray;
//	Mat img_binary;
//
//	namedWindow("Binary");
//	createTrackbar("threshold", "Binary", 0, 255, on_trackbar);
//	setTrackbarPos("threshold", "Binary", 127);
//
//	while (1)
//	{
//		bool ret = cap.read(img_color);
//
//		if (!ret)
//		{
//			cout << "캡처 실패" << endl;
//			break;
//		}
//
//		if (img_color.empty())
//		{
//			cout << "이미지 파일을 읽을 수 없습니다." << endl;
//			return -1;
//		}
//
//		cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//		int thresh = getTrackbarPos("threshold", "Binary");
//		threshold(img_gray, img_binary, thresh, 255, THRESH_BINARY);
//
//		imshow("Color", img_color);
//		imshow("Gray", img_gray);
//		imshow("Binary", img_binary);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//}