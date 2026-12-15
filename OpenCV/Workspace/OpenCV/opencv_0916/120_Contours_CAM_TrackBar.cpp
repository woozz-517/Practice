//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//using namespace std;
//
//static void on_trackbar(int, void*) { }
//
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없음" << endl;
//		return -1;
//	}
//
//	Mat img_color;
//	namedWindow("result", WINDOW_NORMAL);
//	createTrackbar("threshold", "result", 0, 255, on_trackbar);
//	setTrackbarPos("threshold", "result", 150);
//
//	while (1)
//	{
//		bool ret = cap.read(img_color);
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//		if (img_color.empty())
//		{
//			cout << "이미지를 읽을 수 없음" << endl;
//			return -1;
//		}
//
//		Mat img_gray;
//		cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//		Mat img_binary;
//		int value = getTrackbarPos("threshold", "result");
//		threshold(img_gray, img_binary, value, 255, THRESH_BINARY_INV);
//
//		Mat kernel = getStructuringElement(MORPH_RECT, Size(5, 5));
//		morphologyEx(img_binary, img_binary, MORPH_CLOSE, kernel);
//
//		vector<vector<Point>> contours;
//		findContours(img_binary, contours, RETR_LIST, CHAIN_APPROX_SIMPLE);
//		drawContours(img_color, contours, -1, Scalar(0, 255, 0), 2);
//
//		imshow("result", img_color);
//		if (waitKey(1) == 27)
//			break;
//	}
//	cap.release();
//	return 0;
//}