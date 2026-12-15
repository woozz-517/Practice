//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	int width = 680;
//	int height = 480;
//
//	Mat img(height, width, CV_8UC3);
//
//	RNG rng(-1);
//
//	while (true)
//	{
//		for (int y = 0; y < height; y++)
//		{
//			uchar* ptr_in = img.ptr<uchar>(y);
//
//			for (int x = 0; x < width; x++)
//			{
//				ptr_in[x * 3 + 0] = rng.uniform(0, 255);
//				ptr_in[x * 3 + 1] = rng.uniform(0, 255);
//				ptr_in[x * 3 + 2] = rng.uniform(0, 255);
//			}
//		}
//
//		imshow("drawing", img);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//}