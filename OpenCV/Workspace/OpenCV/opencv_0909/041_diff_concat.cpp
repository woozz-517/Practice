//// 크기가 달라 합치지 못하는 경우
//// 수평 또는 높이가 같아도 자료형(CV_8UC1 등)이 달라지면 합치지 못한다
//
//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_gray = imread("../images/ball.png", IMREAD_GRAYSCALE);
//
//	if (img_gray.empty())
//	{
//		cout << "이미지 파일을 읽을 수 없습니다." << endl;
//		return -1;
//	}
//
//	// 크기 변경 전 오렌지 이미지 파일
//	Mat img_orange = imread("../images/orange.png", IMREAD_GRAYSCALE);
//
//	// 크기 변경 후 오렌지 이미지 파일
//	Mat img_orange2;
//	resize(img_orange, img_orange2, Size(500, 500));
//
//	if (img_orange.empty())
//	{
//		cout << "이미지 파일을 읽을 수 없습니다." << endl;
//		return -1;
//	}
//
//	Mat img_canny;
//	Canny(img_gray, img_canny, 90, 180);
//
//	//vector<Mat> matrices = { img_orange, img_canny };
//	vector<Mat> matrices = { img_orange2, img_canny };
//
//	Mat img_result;
//
//	// 수평방향으로 matrices에 포함된 이미지를 연결
//	hconcat(matrices, img_result);
//
//	// 수직방향으로 matrices에 포함된 이미지 연결
//	//vconcat(matrices, img_result);
//
//	imshow("Result", img_result);
//
//	waitKey();
//	destroyAllWindows();
//}