//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img;
//	img = imread("../images/lena2.jpg");
//
//	Mat kernel = Mat(5, 5, CV_32F, Scalar(1 / 25.0));
//	Mat dst;
//
//	Mat kernel2 = Mat(3, 3, CV_32F, Scalar(1 / 9.0));
//	Mat dst2;
//
//	filter2D(img, dst, -1, kernel);
//	filter2D(img, dst2, -1, kernel2);
//
//	imshow("Original", img);
//	imshow("Result", dst);
//	imshow("Result2", dst2);
//	waitKey();
//}