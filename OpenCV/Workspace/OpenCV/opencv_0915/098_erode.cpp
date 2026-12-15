//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_gray;
//	img_gray = imread("../images/test_Er.png", IMREAD_GRAYSCALE);
//	// 구조요소가 클수록 더 많이 침식된다
//	Mat kernel = getStructuringElement(MORPH_RECT, Size(3, 3));
//
//	Mat img_result;
//	//침식연산을 수행, 구조요소 중앙을 고정점으로 사용(-1,-1), 반복횟수는 1번
//	erode(img_gray, img_result, kernel, Point(-1, -1), 1);
//
//	/*namedWindow("Input", WINDOW_NORMAL);
//	namedWindow("Result", WINDOW_NORMAL);*/
//	imshow("Input", img_gray);
//	imshow("Result", img_result);
//
//	waitKey();
//	destroyAllWindows();
//}