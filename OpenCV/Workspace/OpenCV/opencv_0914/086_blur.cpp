//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img;
//	img = imread("../images/lena2.jpg");
//
//	Mat img_blur1;
//	blur(img, img_blur1, Size(3, 3));
//
//	Mat img_blur2;
//	blur(img, img_blur2, Size(5, 5));
//
//	Mat img_blur3;
//	blur(img, img_blur3, Size(7, 7));
//
//	imshow("Original", img);
//	imshow("Result1", img_blur1);
//	imshow("Result2", img_blur2);
//	imshow("Result3", img_blur3);
//
//	waitKey();
//}