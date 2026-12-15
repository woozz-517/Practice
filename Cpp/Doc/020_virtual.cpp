//// 조상 타입의 참조변수로 자식 타입의 객체를 다루면,
//// 조상의 함수가 호출이 된다
//// 자식의 함수를 호출하려면 virtual 사용해야함
//
//#include <iostream>
//#include <cstring>
//
//using namespace std;
//
//class Point {
//public:
//	int x = 0, y = 0;
//
//	Point(int x, int y)
//	{
//		this->x = x;
//		this->y = y;
//	}
//
//	virtual void show()
//	{
//		cout << "x좌표: " << x << ", y좌표: " << y << endl;
//	}
//};
//
//class Point3D : public Point {
//public:
//	int z = 0;
//
//	Point3D(int x, int y, int z) : Point(x, y)
//	{
//		this->z = z;
//	}
//
//	virtual void show()
//	{
//		cout << "x좌표: " << x << ", y좌표: " << y << ", z좌표: " << z << endl;
//	}
//};
//
//int main()
//{
//	Point* p1 = new Point(3, 5);
//	p1->show();
//
//	Point3D* p2 = new Point3D(1, 2, 3);
//	p2->show();
//
//	Point* p3 = (Point*)p2;
//	p3->show();
//}