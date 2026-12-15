//// 600 X 800 크기의 초록색이미지를 만드는 코드
//
//#include <opencv2/opencv.hpp>
//#include <iostream>
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat M(600, 800, CV_8UC3, Scalar(0, 255, 0));		// BGR 순서
//	if(M.empty())
//	{
//		cout << "영상을 읽을 수 없음" << endl;
//			return -1;
//	}
//
//	cout << M << endl;
//	
//	imshow("img", M);
//
//	waitKey(0);
//}