//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없음" << endl;
//		return -1;
//	}
//
//	Mat img_color;
//	while (1)
//	{
//		bool ret = cap.read(img_color);
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//		if (img_color.empty())
//		{
//			cout << "이미지 파일을 읽을 수 없음" << endl;
//			return -1;
//		}
//
//		Mat img_gray;
//		cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//		Mat img_edge;
//		blur(img_gray, img_edge, Size(3, 3));
//
//		Canny(img_edge, img_edge, 50, 150, 3);
//
//		imshow("Original", img_gray);
//		imshow("Canny Edge", img_edge);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//	destroyAllWindows();
//}