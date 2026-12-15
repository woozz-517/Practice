//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//bool mouse_is_pressing = false;
//
//int start_x, start_y, end_x, end_y;
//
//int step = 0;
//
//Mat img_color;
//
//// 드래그 방향에 상관없이 사각형의 왼쪽 위 좌표가 항상 시작점이 되도록 조정하는 함수
//void swap(int* v1, int* v2)
//{
//	int temp = *v1;
//	*v1 = *v2;
//	*v2 = temp;
//}
//
//void mouse_callback(int event, int x, int y, int flags, void* param)
//{
//	if (event == EVENT_LBUTTONDOWN)
//	{
//		step = 1;
//		mouse_is_pressing = true;
//		start_x = x;
//		start_y = y;
//	}
//	else if (event == EVENT_MOUSEMOVE)
//	{
//		if (mouse_is_pressing)
//		{
//			step = 2;
//			end_x = x;
//			end_y = y;
//		}
//	}
//	else if (event == EVENT_LBUTTONUP)
//	{
//		mouse_is_pressing = false;
//		step = 3;
//		end_x = x;
//		end_y = y;
//	}
//}
//
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "에러 - 카메라를 열 수 없습니다" << endl;
//		return -1;
//	}
//	namedWindow("Color");
//
//	setMouseCallback("Color", mouse_callback);
//
//	while (true)
//	{
//		cap.read(img_color);
//		if (img_color.empty())
//		{
//			cout << "캡처 실패" << endl;
//			break;
//		}
//
//		switch (step)
//		{
//		case 1:
//			circle(img_color, Point(start_x, start_y), 10, Scalar(0, 255, 0), -1);
//			break;
//		case 2:
//			rectangle(img_color, Point(start_x, start_y), Point(end_x, end_y),
//				Scalar(0, 255, 0), 3);
//			break;
//		case 3:
//			if (start_x > end_x)
//				swap(&start_x, &end_x);
//
//			if (start_y > end_y)
//				swap(&start_y, &end_y);
//
//			if (start_x == end_x) end_x += 1;
//			if (start_y == end_y) end_y += 1;
//
//			Mat ROI(img_color, Rect(start_x, start_y, end_x - start_x, end_y - start_y));
//
//			cvtColor(ROI, ROI, COLOR_BGR2GRAY);
//			Canny(ROI, ROI, 150, 50);
//			cvtColor(ROI, ROI, COLOR_GRAY2BGR);
//
//			ROI.copyTo(img_color(Rect(start_x, start_y, end_x - start_x, end_y - start_y)));
//			break;
//		}
//
//		imshow("Color", img_color);
//		if (waitKey(25) > 0)
//			break;
//	}
//}