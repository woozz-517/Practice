//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat image1(300, 400, CV_8U, Scalar(255));	//흰색바탕 영상 생성
//	Mat image2(300, 400, CV_8U, Scalar(100));	//회색바탕 영상 생성
//
//	string title1 = "white창 제어";
//	string title2 = "gray창 제어";
//
//	//윈도우 이름 지정, imshow()함수에 입력되는 행렬의 크기에 맞춰 생성, 창크기 변경 불가
//	namedWindow(title1, WINDOW_AUTOSIZE);
//	//창의 크기가 임의로 생성, 사용자가 마우스로 창의 크기 변경 가능
//	namedWindow(title2, WINDOW_NORMAL);
//
//	moveWindow(title1, 100, 200);	//윈도우 이동, 모니터의 가로100,세로200위치로 윈도우 이동
//	moveWindow(title2, 300, 200);	//모니터의 300,200위치로 윈도우 이동
//
//	imshow(title1, image1);	//행렬원소를 영상으로 표시
//	imshow(title2, image2);
//
//	waitKey(0);		//키이벤트 처리, 키입력 될때까지 무한대기
//	destroyAllWindows();		//열린 모든 윈도우 제거
//}