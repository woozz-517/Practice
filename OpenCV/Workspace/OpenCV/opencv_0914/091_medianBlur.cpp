//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat src = imread("../images/lena.png", IMREAD_GRAYSCALE);
//	if (src.empty())
//	{
//		cout << "이미지를 불러올 수 없음" << endl;
//		return -1;
//	}
//	imshow("src", src);
//
//	Mat img_noise = imread("../images/lenanoise.png");
//	if (img_noise.empty())
//	{
//		cout << "이미지를 불러올 수 없음" << endl;
//		return -1;
//	}
//	imshow("img_noise", img_noise);
//
//
//	Mat img_blur1;
//	medianBlur(src, img_blur1, 5);
//	imshow("img_blur1", img_blur1);
//
//	Mat img_blur2;
//	medianBlur(img_noise, img_blur2, 5);
//	imshow("img_blur2", img_blur2);
//
//	waitKey();
//	destroyAllWindows();
//}