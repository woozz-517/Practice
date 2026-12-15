//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//void on_trackbar(int pos, void* userdata)
//{
//	Mat src = *(Mat*)userdata;
//	int bsize = pos;
//
//	if (bsize % 2 == 0)
//		bsize--;
//
//	if (bsize < 3)
//		bsize = 3;
//
//	Mat dst;
//	adaptiveThreshold(src, dst, 255, ADAPTIVE_THRESH_GAUSSIAN_C,
//		THRESH_BINARY, bsize, 5);
//
//	imshow("dst", dst);
//}
//
//int main()
//{
//	Mat src = imread("../images/sudoku.jpg", IMREAD_GRAYSCALE);
//
//	if (src.empty())
//	{
//		cout << "이미지 파일을 불러올 수 없습니다" << endl;
//		return -1;
//	}
//
//	imshow("srd", src);
//	namedWindow("dst");
//
//	createTrackbar("Block Size", "dst", 0, 200, on_trackbar, (void*)&src);
//
//	setTrackbarPos("Block Size", "dst", 11);
//
//	waitKey();
//}