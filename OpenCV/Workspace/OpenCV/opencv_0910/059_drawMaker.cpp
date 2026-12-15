//#include <opencv2/opencv.hpp>
//#include <iostream>
//using namespace cv;
//using namespace std;
//int main()
//{
//	//컬러 이미지를 위한 빈 Mat 객체를 생성(행렬생성)
//	int width = 640;
//	int height = 480;
//	Mat img(height, width, CV_8UC3);
//
//	//이미지의 높이, 너비, 채널수를 가져옴,BGR이라 3채널 사용
//	int img_h = img.rows;
//	int img_w = img.cols;
//	int img_bpp = img.channels();
//	cout << img_h << " " << img_w << " " << img_bpp << endl;
//
//	//그리기 함수에서는 좌표를 (x,y)순으로 적음    
//	//기본 마커사이즈 20, 두께 1, 마커사이즈를 바꾸면 크기가 커지게 됨
//	drawMarker(img, Point(50, 350), Scalar(0, 0, 255), MARKER_CROSS);
//	drawMarker(img, Point(100, 350), Scalar(0, 0, 255), MARKER_TILTED_CROSS);
//	drawMarker(img, Point(150, 350), Scalar(0, 0, 255), MARKER_STAR);
//	drawMarker(img, Point(200, 350), Scalar(0, 0, 255), MARKER_DIAMOND);
//	drawMarker(img, Point(250, 350), Scalar(0, 0, 255), MARKER_SQUARE);
//	drawMarker(img, Point(300, 350), Scalar(0, 0, 255), MARKER_TRIANGLE_UP);
//	drawMarker(img, Point(350, 350), Scalar(0, 0, 255), MARKER_TRIANGLE_DOWN);
//
//	imshow("drawing", img);
//	waitKey(0);
//}
