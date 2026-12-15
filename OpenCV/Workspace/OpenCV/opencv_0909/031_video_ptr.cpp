//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없습니다." << endl;
//		return -1;
//	}
//
//	while (1)
//	{
//		bool ret = cap.read(img_color);
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//
//		int height = img_color.rows;
//		int width = img_color.cols;
//
//		for (int y = 0; y < height; y++)
//		{
//			uchar* pointer_input = img_color.ptr<uchar>(y);
//
//			for (int x = 0; x < width; x++)
//			{
//				uchar b = pointer_input[x * 3 + 0];
//				uchar g = pointer_input[x * 3 + 1];
//				uchar r = pointer_input[x * 3 + 2];
//			}
//		}
//
//		Mat img_result = img_color.clone();
//
//		for (int y = 230; y < 480; y++)
//		{
//			uchar* pointer_input = img_result.ptr<uchar>(y);
//
//			for (int x = 180; x < 450; x++)
//			{
//				pointer_input[x * 3 + 0] = 0;  //b
//				pointer_input[x * 3 + 1] = 255;  //하나의 필섹에 bgr이 들어가게 되고 그중 G에만 255값을 넣어줌
//				pointer_input[x * 3 + 2] = 255;   //r
//			}
//		}
//
//		imshow("color", img_color);
//		imshow("result", img_result);
//		imshow("Color", img_color);
//
//		int key = waitKey(1);
//		if (key == 27)
//			break;
//	}
//
//	cap.release();
//	waitKey();
//}