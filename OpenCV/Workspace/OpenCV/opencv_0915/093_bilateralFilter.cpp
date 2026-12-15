//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat src = imread("../images/lena.png", IMREAD_GRAYSCALE);
//	if (src.empty())
//	{
//		cout << "이미지를 불러올 수 없습니다." << endl;
//		return -1;
//	}
//	imshow("src", src);
//
//	Mat noise(src.size(), CV_32SC1);
//
//	randn(noise, 0, 5);
//	add(src, noise, src, Mat(), CV_8U);
//
//	Mat dst1;
//	GaussianBlur(src, dst1, Size(), 5);
//
//	imshow("src", src);
//	imshow("dst1", dst1);
//
//	Mat dst2;
//	bilateralFilter(src, dst2, -1, 40, 3);
//	imshow("dst_c40_s3", dst2);
//
//	bilateralFilter(src, dst2, -1, 40, 50);
//	imshow("dst_c40_s50", dst2);
//
//	bilateralFilter(src, dst2, -1, 10, 3);
//	imshow("dst2_c10_s3", dst2);
//
//	bilateralFilter(src, dst2, -1, 80, 3);
//	imshow("dst_c80_s3", dst2);
//
//	waitKey();
//	destroyAllWindows();
//}