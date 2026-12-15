//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_frame;
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없음" << endl;
//		return -1;
//	}
//
//	while (1)
//	{
//		bool ret = cap.read(img_frame);
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//		if (img_frame.empty())
//		{
//			cout << "이미지 읽기 실패" << endl;
//			return -1;
//		}
//
//		Mat img_hsv;
//		cvtColor(img_frame, img_hsv, COLOR_BGR2HSV);
//
//		Mat img_mask;
//		Vec3b lower_green = Vec3b(34, 80, 40);
//		Vec3b upper_green = Vec3b(85, 255, 255);
//		inRange(img_hsv, lower_green, upper_green, img_mask);
//
//		Mat img_result;
//		bitwise_and(img_frame, img_frame, img_result, img_mask);
//		//add(img_frame, img_frame, img_result, img_mask);
//
//		imshow("Color", img_frame);
//		imshow("Result", img_result);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//	destroyAllWindows();
//}