//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	int width = 640;
//	int height = 480;
//
//	Mat img(height, width, CV_8UC3);
//
//	int img_h = img.rows;
//	int img_w = img.cols;
//	int img_bpp = img.channels();
//
//	cout << img_h << " " << img_w << " " << img_bpp << endl;
//
//	circle(img, Point(125, 200), 100, Scalar(255, 255, 0), 3, LINE_AA);
//	circle(img, Point(340, 200), 60, Scalar(0, 255, 255), 3, LINE_4);
//	circle(img, Point(525, 200), 80, Scalar(255, 0, 255), 3, LINE_8);
//
//	imshow("drawing", img);
//
//	waitKey();
//	destroyAllWindows();
//}