//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	int width = 900;
//	int height = 900;
//
//	Mat img(height, width, CV_8UC3, Scalar(0, 0, 0));
//
//	int x1 = width - 1, y1 = 0;
//	int x2 = 0, y2 = height - 1;
//	bool direction = true;
//
//	while (true)
//	{
//		for (int x1 = width - 1, y1 = 0, x2 = 0, y2 = height - 1;
//			x1 >= 0 && y2 >= 0;
//			x1 -= 5, y1 += 5, x2 += 5, y2 -= 5)
//		{	
//			Scalar color1(rand() & 255, rand() & 255, rand() & 255);
//			Scalar color2(rand() & 255, rand() & 255, rand() & 255);
//
//			line(img, Point(x1, y1), Point(x2, y2), color1, 3);
//			line(img, Point(y1, x2), Point(x1, y2), color2, 3);
//
//			if (direction)
//			{
//				x1 -= 5;
//				x2 += 5;
//				y1 += 5;
//				y2 -= 5;
//			}
//			else
//			{
//				x1 += 5;
//				x2 -= 5;
//				y1 -= 5;
//				y2 += 5;
//			}
//			direction = !direction;
//
//			imshow("result", img);
//
//			int key = waitKey(10);
//			if (key == 27)
//			{
//				destroyAllWindows();
//				return 0;
//			}
//
//			img = Scalar(0, 0, 0);
//		}
//	}
//}