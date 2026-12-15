//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/cat_9_1.jpg", IMREAD_COLOR);
//	if (img_color.empty())
//	{
//		cout << "이미지를 불러올 수 없습니다" << endl;
//		return -1;
//	}
//	imshow("color", img_color);
//
//	int height = img_color.rows;
//	int width = img_color.cols;
//
//	Mat M = getRotationMatrix2D(Point(width / 2.0, height / 2.0), -38, 1);
//
//	Mat img_rotated;
//	warpAffine(img_color, img_rotated, M, Size(width, height));
//
//	imshow("rotation", img_rotated);
//	waitKey();
//	destroyAllWindows();
//}