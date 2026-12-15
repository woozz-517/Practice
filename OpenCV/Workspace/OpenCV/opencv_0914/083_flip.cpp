//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat src = imread("../images/cat_9_1.jpg");
//	if (src.empty())
//	{
//		cerr << "이미지를 불러올 수 없습니다." << endl;
//		return -1;
//	}
//
//	imshow("src", src);
//	Mat dst;
//
//	int flipCode[] = { 1,0,-1 };
//	for (int i = 0; i < 3; i++)
//	{
//		flip(src, dst, flipCode[i]);
//		string str = "dst" + to_string(i + 1);
//		imshow(str, dst);
//	}
//	waitKey();
//	destroyAllWindows();
//}