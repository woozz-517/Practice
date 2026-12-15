//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img_color;
//
//	//이미지를 읽어서 그레이 스케일 이미지로 변환
//	img_color = imread("../images/cat on laptop.jpg", IMREAD_GRAYSCALE);
//
//	//복사 생성자
//	//img_color객체의 데이터를 공유하는 img_copyed1객체를 생성함
//	//복사지만 실제 픽셀 데이터는 공유됨(얕은 복사)
//	Mat img_copyed1(img_color);
//
//	//대입연산자
//	//img_color 객체의 데이터를 공유하는 img_copyed2객체를 생성함(얕은 복사)
//	Mat img_copyed2 = img_color;
//
//	//threshold(img_color, img_color, 127, 255, THRESH_BINARY);
//	threshold(img_copyed2, img_copyed2, 127, 255, THRESH_BINARY);
//
//	//하나의 Mat객체에 이진화를 적용
//	//img_copyed1과 img_copyed2는 img_color와 공유하고 있는 중
//	//threshold()는 기본 임계처리 함수, 임계값 (127)보다 크면 백, 작으면 흑이 됨
//	//기본임계처리는 사용자가 고정된 임계값을 결정하고 결과를 보여주는 단순한 형태
//	imshow("img_color", img_color);
//	imshow("img_copyed1", img_copyed1);
//	imshow("img_copyed2", img_copyed2);
//
//	waitKey(0);
//}