//// 행렬R의 모든픽셀에 0~255 사이의 균등분포난수를 생성하여 채우기
//// 0 ≤ pixelvalue ≤ 255
//
//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat R = Mat(400, 600, CV_8UC3);
//	// randu는 Random Number를 발생하여 이를 이미지화
//	randu(R, Scalar::all(0), Scalar::all(255));
//
//	imshow("img", R);
//	waitKey(0);
//}