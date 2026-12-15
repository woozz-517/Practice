//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img1, img2;
//	double alpha = 0.0;
//	double beta = 1.0;
//
//	while (alpha <= 1.0)
//	{
//		img1 = imread("../images/아련.jpg", IMREAD_COLOR);
//		img2 = imread("../images/서진.png", IMREAD_COLOR);
//
//		if (img1.empty())
//		{
//			cout << "이미지1 을 불러올 수 없습니다." << endl;
//			return -1;
//		}
//
//		if (img2.empty())
//		{
//			cout << "이미지2 을 불러올 수 없습니다." << endl;
//			return -1;
//		}
//
//		Mat dst;
//		addWeighted(img1, alpha, img2, beta, 0, dst);
//
//		cout << alpha << " " << beta << endl;
//
//		imshow("dst", dst);
//
//		waitKey();
//
//		alpha += 0.05;
//		beta -= 0.05;
//	}
//}