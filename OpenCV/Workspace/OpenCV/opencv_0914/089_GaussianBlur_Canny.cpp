//// 캠에 평균 블러링, 가우시안 블러링 후 캐니 에지
//
//#include <opencv2/opencv.hpp>
//#include <iostream>
//#include <vector>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없습니다." << endl;
//		return -1;
//	}
//
//	Mat img;
//	int point = 1;
//	while (1)
//	{
//		bool ret = cap.read(img);
//		Mat img_blur = img.clone();
//		Mat img_gblur = img.clone();
//		blur(img, img_blur, Size(point, point));
//		GaussianBlur(img, img_gblur, Size(point, point), 0);
//
//		Mat img_gray;
//		cvtColor(img, img_gray, COLOR_BGR2GRAY);
//		cvtColor(img_blur, img_blur, COLOR_BGR2GRAY);
//		cvtColor(img_gblur, img_gblur, COLOR_BGR2GRAY);
//
//		Canny(img_blur, img_blur, 50, 255);
//		Canny(img_gblur, img_gblur, 50, 255);
//
//		imshow("Original", img);
//		imshow("Blur", img_blur);
//		imshow("G_blur", img_gblur);
//
//		int key = waitKey(1);
//		if (key == 'w')
//		{
//			point += 2;
//			cout << point << endl;
//		}
//		else if (key == 's')
//		{
//			point -= 2;
//
//			if (point < 1)
//			{
//				point = 1;
//				cout << point << endl;
//			}
//		}
//		else if (key == 27)
//			break;
//	}
//	cap.release();
//	destroyAllWindows();
//}