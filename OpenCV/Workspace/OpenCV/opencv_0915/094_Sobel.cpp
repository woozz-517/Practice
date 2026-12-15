//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/box1.png", IMREAD_COLOR);
//	if (img_color.empty())
//	{
//		cout << "이미지 불러오기 실패" << endl;
//		return -1;
//	}
//
//	Mat img_gray;
//	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//	Mat img_sobel_x;
//	Sobel(img_gray, img_sobel_x, CV_64F, 1, 0, 3);
//	convertScaleAbs(img_sobel_x, img_sobel_x);
//
//	Mat img_sobel_y;
//	Sobel(img_gray, img_sobel_y, CV_64F, 0, 1, 3);
//	convertScaleAbs(img_sobel_y, img_sobel_y);
//
//	Mat img_sobel;
//	addWeighted(img_sobel_x, 1, img_sobel_y, 1, 0, img_sobel);
//
//	imshow("Sobel X", img_sobel_x);
//	imshow("Sobel Y", img_sobel_y);
//	imshow("Sobel", img_sobel);
//
//	waitKey();
//	destroyAllWindows();
//}