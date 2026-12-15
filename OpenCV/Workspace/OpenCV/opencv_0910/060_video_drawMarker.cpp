//#include <opencv2/opencv.hpp>
//#include <iostream>
//#include <ctime>
//#include <cstdlib>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	int width = 640;
//	int height = 480;
//	Mat img;
//
//	const int snow_count = 80;
//	vector<Point> snow_pos(snow_count);
//	vector<int> snow_speed(snow_count);
//
//	for (int i = 0; i < snow_count; i++)
//	{
//		snow_pos[i] = Point(rand() % width, rand() % height);
//		snow_speed[i] = 2 + rand() % 4;
//	}
//
//	while (true)
//	{
//		img = Mat(height, width, CV_8UC3, Scalar(70, 0, 0));
//
//		for (int i = 0; i < snow_count; i++)
//		{
//			Point up_pos(snow_pos[i].x, snow_pos[i].y - 3);
//			Point down_pos(snow_pos[i].x, snow_pos[i].y + 3);
//
//			drawMarker(img, up_pos, Scalar(255, 255, 255), MARKER_TRIANGLE_UP, 20, 1);
//			drawMarker(img, down_pos, Scalar(255, 255, 255), MARKER_TRIANGLE_DOWN, 20, 1);
//
//			snow_pos[i].y += snow_speed[i];
//
//			if (snow_pos[i].y > height)
//			{
//				snow_pos[i].x = rand() % width;
//				snow_pos[i].y = 0;
//				snow_speed[i] = 2 + rand() % 4;
//			}
//		}
//
//		imshow("drawing", img);
//		int key = waitKey(30);
//		if (key == 27)
//			break;
//	}
//	destroyAllWindows();
//}