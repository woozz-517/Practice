//// 관심 영역
//
//#include <opencv2/opencv.hpp>
//using namespace cv;
//
//int main()
//{
//	Mat img_color;
//
//	img_color = imread("brain.bmp", IMREAD_COLOR);
//	imshow("img_color1", img_color);
//	Rect r(100, 100, 20, 20);// 크기가 20×20 인 사각형을 사용하여 관심 영역을 지정한다. 
//	Mat roi = img_color(r);
//	roi = Scalar(0, 0, 255);
//	imshow("ROI", img_color);
//	cout << "행의 수 = " << roi.rows << endl;
//	cout << "열의 수 = " << roi.cols << endl;
//	cout << "roi = " << endl << roi << endl << endl;
//	waitKey(0);
//}