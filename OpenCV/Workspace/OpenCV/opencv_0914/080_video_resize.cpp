//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//using namespace std;
//int main()
//{
//	VideoCapture cap(0, CAP_DSHOW);
//	if (!cap.isOpened())
//	{
//		cout << "카메라를 열 수 없습니다." << endl;
//		return -1;
//	}
//
//	Mat img_color;
//
//	while (1)
//	{
//		bool ret = cap.read(img_color);
//		if (!ret)
//		{
//			cout << "캡쳐 실패" << endl;
//			break;
//		}
//
//		if (img_color.empty())
//		{
//			cout << "이미지 파일을 읽을 수 없습니다." << endl;
//			return -1;
//		}
//
//		int width = img_color.cols;
//		int height = img_color.rows;
//		imshow("original", img_color);
//
//		Mat img_result;
//		resize(img_color, img_result, Size(), 2, 2, INTER_CUBIC);
//		imshow("x2 INTER_CUBIC", img_result);
//
//		resize(img_color, img_result, Size(1.5 * width, 1.5 * height), INTER_LINEAR);
//		imshow("x1.5 INTER_LINEAR", img_result);
//
//		resize(img_color, img_result, Size(), 0.5, 0.5, INTER_AREA);
//		imshow("x0.5 INTER_AREA", img_result);
//
//		if (waitKey(1) == 27)
//			break;
//	}
//}