//#include <opencv2/opencv.hpp>
//
//
//using namespace cv;
//
//static void on_trackbar(int, void*)
//{
//}
//
//int main()
//{
//	namedWindow("Canny");
//
//	int lowThreshold = 0;
//
//	createTrackbar("low threshold", "Canny", &lowThreshold, 100, on_trackbar);
//	createTrackbar("high threshold", "Canny", &lowThreshold, 100, on_trackbar);
//
//	setTrackbarPos("low threshold", "Canny", 50);
//	setTrackbarPos("high threshold", "Canny", 150);
//
//	Mat img_color;
//	img_color = imread("../images/orange.png", IMREAD_COLOR);
//	imshow("orange", img_color);
//	Mat img_gray;
//	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//	//트랙바가 조정시 캐니함수에 반영되도록 무한루프 사용
//	while (1)
//	{
//		// getTrackbarPos(트랙바의 이름, 트랙바를 적용할 winname)는 
//		// 현재 트랙바의 위치를 가져옴
//		int low = getTrackbarPos("low threshold", "Canny");
//		int high = getTrackbarPos("high threshold", "Canny");
//
//		Mat img_canny;
//
//		//입력 이미지,출력이미지,최소값,최대값
//		Canny(img_gray, img_canny, low, high);
//
//		imshow("Canny", img_canny);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//	destroyAllWindows();
//}