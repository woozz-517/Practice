//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int pointer = 1;
//Mat draw(480, 640, CV_8UC3);
//
//void mousepoint(int event, int x, int y, int flag, void* username)
//{
//	if (event == EVENT_MOUSEMOVE && flag == EVENT_FLAG_LBUTTON)
//	{
//		if (pointer == 1)
//		{
//			circle(draw, Point(x, y), 3, Scalar(255, 255, 0), -1);
//			imshow("img", draw);
//		}
//		else if (pointer == 2)
//		{
//			drawMarker(draw, Point(x, y), Scalar(0, 255, 255), MARKER_SQUARE, 6);
//			imshow("img", draw);
//		}
//		else if (pointer == 3)
//		{
//			drawMarker(draw, Point(x, y), Scalar(255, 0, 255), MARKER_CROSS, 6);
//			imshow("img", draw);
//		}
//	}
//}
//
//int main()
//{
//	namedWindow("img");
//	setMouseCallback("img", mousepoint, 0);
//
//	while (true)
//	{
//		imshow("img", draw);
//
//		int key = waitKey(1) & 0xFF;
//		if (key == 'r')
//			pointer = 1;
//		else if (key == 's')
//			pointer = 2;
//		else if (key == 'c')
//			pointer = 3;
//		if (key == 27)
//			break;
//	}
//	destroyAllWindows();
//}
