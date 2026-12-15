//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_gray;
//	img_gray = imread("../images/test_Er.png", IMREAD_GRAYSCALE);
//
//	Mat kernel = getStructuringElement(MORPH_CROSS, Size(3, 3));
//
//	// 침식 연산 반복횟수 1회, 2회, 3회
//	Mat img_result1;
//	erode(img_gray, img_result1, kernel, Point(-1, -1), 1);
//
//	Mat img_result2;
//	erode(img_gray, img_result2, kernel, Point(-1, -1), 2);
//
//	Mat img_result3;
//	erode(img_gray, img_result3, kernel, Point(-1, -1), 3);
//
//	imshow("Input", img_gray);
//	imshow("Result1", img_result1);
//	imshow("Result2", img_result2);
//	imshow("Result3", img_result3);
//
//	waitKey();
//	destroyAllWindows();
//}