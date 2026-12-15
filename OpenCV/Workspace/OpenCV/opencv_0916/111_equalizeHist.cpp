//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//using namespace std;
//
//Mat draw_histogram(Mat img)
//{
//	int hist_h = img.rows;
//	int hist_w = 256;
//	Mat img_histogram1(hist_h, hist_w, CV_8UC1, Scalar::all(0));
//
//	// 계산된 히스토그램 값을 저장할 Mat 객체
//	Mat hist_item;
//	int histSize[] = { 256 };
//	float range[] = { 0, 256 };
//	const float* histRange = { range };
//	bool uniform = true;
//	bool accumulate = false;
//
//	calcHist(&img, 1, 0, Mat(), hist_item, 1, histSize, &histRange, uniform, accumulate);
//	normalize(hist_item, hist_item, 0, 255, NORM_MINMAX);
//
//	for (int i = 1; i < 256; i++)
//	{
//		line(img_histogram1, Point(i, hist_h - cvRound(hist_item.at<float>(i))),
//			Point(i, hist_h), Scalar(255, 255, 255));
//	}
//
//	// 누적 히스토그램을 그릴 비어있는 이미지를 생성
//	Mat img_histogram2(hist_h, hist_w, CV_8UC1, Scalar::all(0));
//
//	Mat c_hist(hist_item.size(), hist_item.type());
//
//	c_hist.at<float>(0) = hist_item.at<float>(0);
//
//	for (int i = 1; i < hist_item.rows; i++)
//	{
//		c_hist.at<float>(i) = hist_item.at<float>(i) + c_hist.at<float>(i - 1);
//	}
//	normalize(c_hist, c_hist, 0, 255, NORM_MINMAX);
//
//	vector<Point> contour;
//	for (int i = 1; i < *histSize; ++i)
//	{
//		contour.clear(); // 이전 점들 클리어
//		// 현재 점을 추가(현재 픽셀 값, 누적 히스토그램 높이)
//		contour.push_back(Point(i, hist_h - cvRound(c_hist.at<float>(i))));
//		// 이전 점을 추가 (이전 픽셀 값, 이전 누적 히스토그램 높이)
//		contour.push_back(Point((i - 1), hist_h - cvRound(c_hist.at<float>(i - 1))));
//		// polylines 함수에 전달할 형식으로 점들을 변환
//		const Point* pts = (const cv::Point*)Mat(contour).data; // 점 데이터 포인터
//		int npts = Mat(contour).rows; // 점의 개수
//		//연속된 누적 히스토그램 곡선을 시각화
//		for (int i = 1; i < *histSize; ++i)
//			line(img_histogram2, Point(i - 1, hist_h - cvRound(c_hist.at<float>(i - 1))),
//				Point(i, hist_h - cvRound(c_hist.at<float>(i))), Scalar(255, 255, 255));
//	}
//
//	Mat result;
//	hconcat(img_histogram1, img_histogram2, result);
//	return result;
//}
//
//int main()
//{
//	Mat img_gray = imread("../images/histo_test1.png", IMREAD_GRAYSCALE);
//	Mat img_histo1 = draw_histogram(img_gray);
//	Mat result1;
//	hconcat(img_gray, img_histo1, result1);
//	
//	imshow("source", result1);
//
//	Mat img_equ;
//	equalizeHist(img_gray, img_equ);
//	Mat img_histo2 = draw_histogram(img_equ);
//	Mat result2;
//	hconcat(img_equ, img_histo2, result2);
//
//	imshow("result2", result2);
//
//	waitKey();
//	destroyAllWindows();
//}