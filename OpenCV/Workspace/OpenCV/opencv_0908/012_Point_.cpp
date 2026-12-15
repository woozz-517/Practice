//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//	// 본래 사용하는 템플릿 객체 생성 방식으로 객체 생성
//	Point_<int> pt1_0(1, 2);
//	Point_<int64>pt2_0(3333333333333333333, 3333333333333333333);
//	Point_<float>pt3_0(2.0, 2.5);
//	Point_<double>pt4_0(3.5, 3.8);
//
//	// 재정의된 방식으로 객체 생성
//	Point2i pt1_1(3, 4);
//	Point2l pt2_1(5555555555555555555, 5555555555555555555);
//	Point2f pt3_1(2.5, 2.0);
//	Point2d pt4_1(3.5, 2.3);
//
//	// int형만 재정의된 방식으로 객체 생성
//	Point pt1_2(3, 4);
//
//	// Point_ 인스턴스끼리 덧셈과 뺄셈
//	cout << pt1_0 + pt1_1 - pt1_2 << endl;
//	cout << pt2_0 + pt2_1 << endl;
//	cout << pt3_0 + pt3_1 << endl;
//	cout << pt4_0 + pt4_1 << endl;
//
//	// 내적 멤버 함수
//	cout << pt1_0.dot(pt1_1) << endl;
//
//	// 외적 멤버 함수
//	cout << pt1_0.cross(pt1_1) << endl;
//
//	// 점이 사각형 안에 포함되어 있는지 검사하는 멤버함수
//	cout << pt1_0.inside(Rect(0, 0, 3, 3)) << endl;
//}