//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_background, img_object;
//
//	img_background = imread("../images/circle.jpg", IMREAD_GRAYSCALE);
//
//	img_object = imread("../images/lena1.jpg", IMREAD_GRAYSCALE);
//
//	Mat img_sub;
//	// 순서 바꿔도 결과는 똑같다
//	//absdiff(img_background, img_object, img_sub);
//	absdiff(img_object, img_background, img_sub);
//
//	Mat img_binary;
//	threshold(img_sub, img_binary, 50, 255, THRESH_BINARY);
//
//	Mat img_concat;
//	std::vector<Mat> v = { img_background ,img_object ,img_sub, img_binary };
//	hconcat(v, img_concat);
//
//	//imshow("object", img_object);
//	//imshow("background", img_background);
//	//imshow("sub", img_sub);
//	//imshow("binary", img_binary);
//	imshow("concat", img_concat);
//
//	waitKey();
//}