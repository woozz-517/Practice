//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_color;
//
//	//img_color = imread("cat on laptop.jpg", IMREAD_GRAYSCALE);
//	img_color = imread("../images/cat on laptop.jpg", IMREAD_COLOR);
//
//	Mat img_sub1;
//	img_sub1 = img_color(Rect(50, 20, 150, 150));
//	img_sub1 = ~img_sub1;		// 이미지 반전
//
//	Mat img_sub2 = img_color(Range(100, 150), Range::all());
//
//	imshow("img_color", img_color);
//	imshow("~img_sub1", img_sub1);
//	imshow("img_sub2", img_sub2);
//
//	waitKey(0);
//}