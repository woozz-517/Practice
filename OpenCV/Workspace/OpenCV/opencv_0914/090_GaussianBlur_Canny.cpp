//// 트랙바로 마스크 크기 조절
//// 평균 블러링과 가우시안 블러링
//
//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//void cb_k(int, void*) {}
//
//int main()
//{
//	Mat img = imread("../images/lenanoise.png");
//	Mat dst;
//	Mat asd;
//
//	int low = 50, high = 100, mask = 3;
//
//	namedWindow("Gaussian");
//	createTrackbar("low", "Gaussian", &low, 500, cb_k);
//	createTrackbar("high", "Gaussian", &high, 500, cb_k);
//	createTrackbar("mask", "Gaussian", &mask, 50, cb_k);
//
//	while (1)
//	{
//		img = imread("../images/lenanoise.png");
//		if (mask <= 3)
//			mask = 3;
//		else if (mask % 2 == 0)
//			mask--;
//
//		blur(img, dst, Size(mask, mask));
//		GaussianBlur(img, asd, Size(mask, mask), 0);
//
//		imshow("Original", img);
//		imshow("Mean", dst);
//		imshow("Gaussian", asd);
//
//		cvtColor(img, img, COLOR_BGR2GRAY);
//		cvtColor(dst, dst, COLOR_BGR2GRAY);
//		cvtColor(asd, asd, COLOR_BGR2GRAY);
//
//		Canny(img, img, low, high);
//		Canny(dst, dst, low, high);
//		Canny(asd, asd, low, high);
//
//		imshow("Original_Canny", img);
//		imshow("Mean_Canny", dst);
//		imshow("Gaussian_Canny", asd);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	destroyAllWindows();
//}