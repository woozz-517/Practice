//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/cell.jpg", IMREAD_COLOR);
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
//	Mat img_binary_90;
//	threshold(img_gray, img_binary_90, 90, 255, THRESH_BINARY);
//
//	Mat img_binary_127;
//	threshold(img_gray, img_binary_127, 127, 255, THRESH_BINARY);
//
//	Mat img_binary_150;
//	threshold(img_gray, img_binary_150, 150, 255, THRESH_BINARY);
//
//	Mat img_triangle;
//	threshold(img_gray, img_triangle, 0, 255, THRESH_BINARY | THRESH_TRIANGLE);
//
//	Mat img_otsu;
//	threshold(img_gray, img_otsu, 0, 255, THRESH_BINARY | THRESH_OTSU);
//
//	imshow("Color", img_color);
//	imshow("Gray", img_gray);
//	imshow("Binary_90", img_binary_90);
//	imshow("Binary_127", img_binary_127);
//	imshow("Binary_150", img_binary_150);
//	imshow("Triangle", img_triangle);
//	imshow("OTSU", img_otsu);
//
//	waitKey();
//	destroyAllWindows();
//}