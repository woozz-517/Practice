//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img;
//	img = imread("../images/grayscale.png", IMREAD_GRAYSCALE);
//
//	if (img.empty())
//	{
//		cout << "이미지 파일을 읽을 수 없습니다." << endl;
//		return -1;
//	}
//
//	Mat binary;
//	double thresh_val = threshold(img, binary, 0, 255, THRESH_BINARY | THRESH_TRIANGLE);
//	
//	cout << "Triangle Threshold 값: " << thresh_val << endl;
//
//	imshow("원본 이미지", img);
//	imshow("Triangle 이진화 결과", binary);
//
//	waitKey();
//	destroyAllWindows();
//}