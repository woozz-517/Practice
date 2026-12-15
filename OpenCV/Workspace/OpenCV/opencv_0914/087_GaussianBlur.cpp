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
//	Mat img_gaussian1;
//	GaussianBlur(img, img_gaussian1, Size(3, 3), 0);
//
//	Mat img_gaussian2;
//	GaussianBlur(img, img_gaussian2, Size(5, 5), 0);
//
//	Mat img_gaussian3;
//	GaussianBlur(img, img_gaussian3, Size(7, 7), 0);
//
//	imshow("Original", img);
//	imshow("blur1", img_blur1);
//	imshow("blur2", img_blur2);
//	imshow("blur3", img_blur3);
//
//	imshow("GaussianBlur1", img_gaussian1);
//	imshow("GaussianBlur2", img_gaussian2);
//	imshow("GaussianBlur3", img_gaussian3);
//
//	waitKey();
//	destroyAllWindows();
//}