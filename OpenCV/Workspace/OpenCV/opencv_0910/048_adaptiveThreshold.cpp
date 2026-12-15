//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/copy.png", IMREAD_COLOR);
//
//	if (img_color.empty())
//	{
//		cout << "이미지 파일을 읽을 수 없습니다." << endl;
//		return -1;
//	}
//
//	Mat img_gray;
//	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//	Mat img_mean;
//	adaptiveThreshold(img_gray, img_mean, 255, ADAPTIVE_THRESH_MEAN_C,
//		THRESH_BINARY, 5, 4);
//
//	Mat img_gaussian;
//	adaptiveThreshold(img_gray, img_gaussian, 255, ADAPTIVE_THRESH_GAUSSIAN_C,
//		THRESH_BINARY, 5, 2.8);
//	
//	imshow("Gray", img_gray);
//	imshow("Mean", img_mean);
//	imshow("Gaussian", img_gaussian);
//
//	waitKey();
//	destroyAllWindows();
//}