//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//vector<Point> detectedObjects;
//
//bool notInList(Point newObject)
//{
//	for (int i = 0; i < detectedObjects.size(); i++)
//	{
//		float a = detectedObjects[i].x - newObject.x; // 두 점의 x 좌표 차이
//		float b = detectedObjects[i].y - newObject.y; // 두 점의 y 좌표 차이
//		// 유클리드 거리 계산 (두 점 사이의 직선 거리)
//		if (sqrt(a * a + b * b) < 5.0)
//			return false;
//	}
//	return true;
//
//}
//
//int main()
//{
//	Mat img_rgb = imread("../images/blue.jpg");
//	Mat img_gray;
//	cvtColor(img_rgb, img_gray, COLOR_BGR2GRAY);
//	Mat img_template = imread("../images/template.jpg", IMREAD_GRAYSCALE);
//	int w = img_template.cols;
//	int h = img_template.rows;
//	Mat result;
//	
//	matchTemplate(img_gray, img_template, result, TM_CCOEFF_NORMED);
//
//	int count = 0;
//	for (int x = 0; x < result.cols; x++) 
//		for (int y = 0; y < result.rows; y++) 
//		{
//			// 리스트에 없는지 확인(true 또는 false를 반환)
//			if (result.at<float>(y, x) > 0.9 && notInList(Point(x, y)))
//			{
//				// 새로운 좌표로 리스트에 추가함
//				detectedObjects.push_back(Point(x, y));
//				rectangle(img_rgb, Point(x, y), Point(x + w, y + h), Scalar(0, 0, 255), 1);
//				count++; //발견된 템플릿의 개수를 카운트함
//			}
//		}
//cout << "발견된 갯수" << count << endl;
//imshow("result", img_rgb);
//waitKey(0);
//return 0;
//}