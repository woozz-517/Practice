//// 모폴로지 닫기 (팽창 후 침식)
//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_gray = imread("../images/test3.png", IMREAD_GRAYSCALE);
//	imshow("Input", img_gray);
//
//	Mat kernel = getStructuringElement(MORPH_RECT, Size(5, 5));
//	Mat img_result;
//	morphologyEx(img_gray, img_result, MORPH_CLOSE, kernel);
//	imshow("Result_5", img_result);
//
//	kernel = getStructuringElement(MORPH_RECT, Size(7, 7));
//	morphologyEx(img_gray, img_result, MORPH_CLOSE, kernel);
//	imshow("Result_7", img_result);
//
//	kernel = getStructuringElement(MORPH_RECT, Size(11, 11));
//	morphologyEx(img_gray, img_result, MORPH_CLOSE, kernel);
//	imshow("Result_11", img_result);
//
//	waitKey();
//	destroyAllWindows();
//}