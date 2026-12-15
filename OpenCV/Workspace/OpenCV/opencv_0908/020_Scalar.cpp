//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	// Scalar 객체 생성
//	Scalar gray(128);
//	Scalar blue(255, 0, 0);
//	Scalar green(0, 255, 0);
//	Scalar red(0, 0, 255);
//	Scalar transparent(0, 0, 255, 128);
//
//	// Scalar 값 출력
//	cout << "Gray: " << gray << endl;
//	cout << "Blue: " << blue << endl;
//	cout << "Green: " << green << endl;
//	cout << "Red: " << red << endl;
//	cout << "Transparent: " << transparent << endl;
//
//	// Scalar를 사용하여 이미지 생성
//	Mat img1(100, 100, CV_8UC3, blue);
//	imshow("Blue Image", img1);
//	waitKey(0);
//}