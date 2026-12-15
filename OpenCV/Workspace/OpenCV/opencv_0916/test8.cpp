//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color = imread("../images/logo.png", IMREAD_COLOR);
//	if (img_color.empty())
//	{
//		cout << "이미지를 불러올 수 없음" << endl;
//		return -1;
//	}
//
//	Mat img_gray;
//	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//	Mat img_binary;
//	threshold(img_gray, img_binary, 150, 255, THRESH_BINARY_INV);
//
//	Mat kernel = getStructuringElement(MORPH_RECT, Size(7, 7));
//	Mat img_morph;
//	morphologyEx(img_binary, img_morph, MORPH_OPEN, kernel);
//
//	vector<vector<Point>> contours;
//
//	findContours(img_morph, contours, 0, CHAIN_APPROX_NONE);
//	drawContours(img_color, contours, -1, Scalar::all(0), 2);
//
//	imshow("binary", img_binary);
//	imshow("morphologEX", img_morph);
//	imshow("result", img_color);
//	waitKey();
//	destroyAllWindows();
//}