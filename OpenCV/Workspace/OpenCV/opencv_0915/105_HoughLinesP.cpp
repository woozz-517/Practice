//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_edge, img_result;
//	Mat img_src = imread("../images/houghlines.jpg", IMREAD_GRAYSCALE);
//	if (img_src.empty())
//	{
//		cout << "이미지를 불러올 수 없음" << endl;
//		return -1;
//	}
//
//	Canny(img_src, img_edge, 50, 150);
//	cvtColor(img_edge, img_result, COLOR_GRAY2BGR);
//
//	vector<Vec4i> linesP;
//
//	HoughLinesP(img_edge, linesP, 1, CV_PI / 180, 50, 50, 3);
//
//	for (size_t i = 0; i < linesP.size(); i++)
//	{
//		Vec4i I = linesP[i];
//
//		line(img_result, Point(I[0], I[1]), Point(I[2], I[3]), 
//			Scalar(0, 0, 255), 1, LINE_AA);
//	}
//
//	imshow("Source", img_src);
//	imshow("Probabilistic Line Transform", img_result);
//
//	waitKey();
//}