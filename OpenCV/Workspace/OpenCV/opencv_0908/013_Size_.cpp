//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	// 본래 사용하는 템플릿 객체 생성 방식으로 객체 생성
//	Size_<int> sz1_0(100, 100);
//	Size_ <float> sz2_0(200.8, 300.2);
//	Size_ <double> sz3_0(300.22, 123.33);
//
//	// 재정의된 방식으로 객체 생성
//	Size2i sz1_1(200, 200);
//	Size2f sz2_1(100.4, 100.9);
//	Size2d sz3_1(0.9, 200.9);
//
//	// int형만 재정의된 방식으로 객체 생성
//	Size sz1_2(200, 300);
//
//	cout << "int형 재정의 객체의 가로 세로의 합: " << sz1_0 + sz1_1 + sz1_2 << endl;
//	cout << "float형 재정의 객체 생성 방식의 가로 세로의 합: " << sz2_0 + sz2_1 << endl;
//	cout << "double형 재정의 객체의 가로 세로의 합: " << sz3_0 + sz3_1 << endl;
//
//	// 멤버 변수로 width와 height가 있음
//	cout << "sz1_0의 가로 길이: " << sz1_0.width << ", " << "sz1_0의 세로 길이: "
//		<< sz1_0.height << endl;
//
//	// 멤버함수로는 영역의 넓이를 계산하는 area함수가 있음
//	cout << "sz1_0의 면적: " << sz1_0.area() << endl;
//}