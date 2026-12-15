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
//
//	time_t start_time = time(nullptr);
//	int update_interval = 5;
//
//	Scalar lower_green, upper_green;
//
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
//			cout << "이미지를 읽을 수 없음" << endl;
//			return -1;
//		}
//
//		Mat img_hsv;
//		Mat img_mask;
//		cvtColor(img_frame, img_hsv, COLOR_BGR2HSV);
//
//		time_t color_time = time(nullptr);
//		if (color_time - start_time >= update_interval)
//		{
//			start_time = color_time;
//			lower_green = Scalar(rand() % 180, 30, 30);
//			upper_green = Scalar(lower_green[0] + 60, 255, 255);
//		}
//		inRange(img_hsv, lower_green, upper_green, img_mask);
//
//		Mat img_result;
//		bitwise_and(img_frame, img_frame, img_result, img_mask);
//		imshow("Color", img_frame);
//		imshow("Result", img_result);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//	destroyAllWindows();
//}