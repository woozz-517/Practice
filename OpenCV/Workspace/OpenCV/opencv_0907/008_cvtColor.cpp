//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	Mat img_color;
//	img_color = imread("../images/cat on laptop.jpg", IMREAD_COLOR);
//	if (img_color.empty())
//	{
//		cout << "이미지 파일을 읽을 수 없습니다." << endl;
//		return -1;
//	}
//
//	namedWindow("Color");
//	imshow("Color", img_color);
//
//	//대기하다가 키보드 입력이 들어오면(컬러이미지 종료하면) 다음 줄 실행
//	waitKey(0);
//
//	Mat img_gray;
//
//	//컬러 이미지를 그레이 스케일 이미지로 변환
//	/* COLOR_BGR2GRAY는 BGR 채널을 가진 컬러 이미지를 그레이 스케
//	일로 변환하겠다고 지정해주는 것*/
//	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);
//
//	imshow("Grayscale", img_gray);
//
//	/*img_gray에 저장된 이미지를 첫번째 전달인자로 지정한 파일로 저장
//		이미지 포맷은 지정한 파일의 확장자에 따라 결정됨*/
//	imwrite("../images/grayscale.jpg", img_gray);
//
//	waitKey(0);
//	destroyAllWindows();
//}