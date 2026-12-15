//#include <opencv2/opencv.hpp>
//#include <iostream>
//#include <vector>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/cat_9_1.jpg", IMREAD_COLOR);
//	if (img_color.empty())
//	{
//		cout << "이미지를 불러올 수 없습니다." << endl;
//		return -1;
//	}
//	imshow("color", img_color);
//
//	int height = img_color.rows;
//	int width = img_color.cols;
//
//	int angle = 1;
//	int angle2 = 1;
//
//	while(1)
//	{
//		Mat M = getRotationMatrix2D(Point(width / 2.0, height / 2.0), ++angle, 1);
//		Mat img_rotated;
//		warpAffine(img_color, img_rotated, M, Size(width, height));
//
//		Mat M2 = getRotationMatrix2D(Point(width / 2.0, height / 2.0), --angle2, 1);
//		Mat img_rotated2;
//		warpAffine(img_color, img_rotated2, M2, Size(width, height));
//
//		vector<Mat> mat = { img_rotated, img_rotated2 };
//		Mat cat_sum;
//		hconcat(mat, cat_sum);
//
//		vector<Mat> mat2 = { img_rotated2, img_rotated };
//		Mat cat_sum2;
//		hconcat(mat2, cat_sum2);
//
//		vector<Mat> mat_sum = { cat_sum, cat_sum2 };
//		Mat cat_result;
//		vconcat(mat_sum, cat_result);
//
//		imshow("rotation", cat_result);
//		waitKey(1);
//	}
//	destroyAllWindows();
//}