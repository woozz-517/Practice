//#include <opencv2/opencv.hpp>		// OpenCV2 헤더파일 포함
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//int main()
//{
//	// 이미지를 저장할 객체를 선언
//	// Mat 객체인 img_color에 불러온 이미지가 저장됨
//	Mat img = imread("../images/cat on laptop.jpg", IMREAD_COLOR); // or GRAYSCALE
//	if (img.empty())
//	{
//		cout << "영상을 읽을 수 없음" << endl;
//		return -1;
//	}
//
//	// WINDOW_NORMAL 창 크기 변경 가능
//	// default 값 = WINDOW_AUTOSIZE (이미지에 맞게 창크기 자동 변경, 창크기 변경 불가)
//	namedWindow("Color",WINDOW_NORMAL);
//
//	//imshow("img", img);
//	imshow("Color", img);
//
//	cout << img << endl;
//	waitKey(0);	
//
//	destroyAllWindows();
//}