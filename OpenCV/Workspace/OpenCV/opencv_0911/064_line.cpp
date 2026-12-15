//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	int width = 600;
//	int height = 600;
//
//	Mat img(height, width, CV_8UC3, Scalar(0, 0, 0));
//
//	while (true)
//	{
//		for (int x1 = width - 1, y1 = 0, x2 = 0, y2 = height - 1;
//			x1 >= 0 && y2 >= 0;
//			x1 -= 5, y1 += 5, x2 += 5, y2 -= 5)
//		{
//			line(img, Point(x1, y1), Point(x2, y2), Scalar(0, 255, 0), 3);
//			line(img, Point(y1, x2), Point(x1, y2), Scalar(0, 0, 255), 3);
//
//			imshow("result", img);
//			waitKey(30);
//
//			img = Scalar(0, 0, 0);
//		}
//	}
//}