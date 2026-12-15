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
//		cout << "카메라를 열 수 없습니다." << endl;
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
//			cout << "이미지 파일을 읽을 수 없습니다." << endl;
//			return -1;
//		}
//
//		imshow("original", img_color);
//
//		int height = img_color.rows;
//		int width = img_color.cols;
//		Mat M(2, 3, CV_64F, Scalar(0, 0, 0));
//		M.at<double>(0, 0) = 1;
//		M.at<double>(1, 1) = 1;
//		M.at<double>(0, 2) = 150;
//		M.at<double>(1, 2) = 100;
//
//		Mat img_translation;
//		warpAffine(img_color, img_translation, M, Size(width, height));
//
//		imshow("translation", img_translation);
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//}