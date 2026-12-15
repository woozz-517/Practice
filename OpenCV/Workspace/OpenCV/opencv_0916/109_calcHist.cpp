//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//int main()
//{
//	Mat src = imread("../images/apple.jpg", IMREAD_COLOR);
//
//	vector<Mat> bgr_planes;
//	split(src, bgr_planes);
//
//	// 히스토그램 계산을 위한 설정 
//	int histSize[] = { 256 };
//	// 픽셀값의 범위는 0~255
//	float range[] = { 0, 256 };
//	// `calcHist` 함수가 `const float*` 타입을 요구하므로 실수형 포인터로 설정
//	const float* histRange = range;
//	// 히스토그램 bin(데이터를 분류하는 구간 또는 막대를 의미)의 크기(true: 균일)
//	bool uniform = true;
//	// 새 이미지를 처리할 때마다 히스토그램을 재계산할지 여부
//	bool accumulate = false;
//
//	Mat b_hist, g_hist, r_hist;
//	calcHist(&bgr_planes[0], 1, 0, Mat(), b_hist, 1, histSize, &histRange,
//		uniform, accumulate);
//	calcHist(&bgr_planes[1], 1, 0, Mat(), g_hist, 1, histSize, &histRange,
//		uniform, accumulate);
//	calcHist(&bgr_planes[2], 1, 0, Mat(), r_hist, 1, histSize, &histRange,
//		uniform, accumulate);
//
//	int hist_w = 256 * 3;
//	int hist_h = 400;
//	Mat histImage(hist_h, hist_w, CV_8UC3, Scalar::all(0));
//
//	normalize(b_hist, b_hist, 0, hist_h * 7 / 8, NORM_MINMAX, -1, Mat());
//	normalize(g_hist, g_hist, 0, hist_h * 7 / 8, NORM_MINMAX, -1, Mat());
//	normalize(r_hist, r_hist, 0, hist_h * 7 / 8, NORM_MINMAX, -1, Mat());
//
//	for (int i = 0; i < 256; i++)
//	{
//		line(histImage, Point(i, hist_h - cvRound(b_hist.at<float>(i))),
//			Point(i, hist_h - 0), Scalar(255, 0, 0), 2);
//		line(histImage, Point(i + 256, hist_h - cvRound(g_hist.at<float>(i))),
//			Point(i + 256, hist_h - 0), Scalar(0, 255, 0), 2);
//		line(histImage, Point(i + 256 * 2, hist_h - cvRound(r_hist.at<float>(i))),
//			Point(i + 256 *2, hist_h - 0), Scalar(0, 0, 255), 2);
//	}
//
//	imshow("Source image", src);
//	imshow("Histogram", histImage);
//	waitKey();
//	destroyAllWindows();
//	return EXIT_SUCCESS;
//}