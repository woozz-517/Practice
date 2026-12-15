#include <iostream>
using namespace std;

// ======================================================
// 문제 1
// 정수형 참조자를 매개변수로 전달받아
// 전달받은 값에 1을 증가시키는 함수를 작성하세요.
// ======================================================
void test1(int& val)
{
	val++;
}

// ======================================================
// 문제 2
// 정수형 참조자를 매개변수로 전달받아
// 전달받은 값의 부호를 반대로 바꾸는 함수를 작성하세요.
// ======================================================
void test2(int& val)
{
	val = -val;
}

// ======================================================
// 문제 3
// 다음 상수를 선언하세요.
//
// const int num = 12;
//
// num의 주소를 저장하는 포인터 변수를 선언하세요.
//
// 그리고 그 포인터 변수를 참조하는
// 참조자를 하나 더 선언하세요.
//
// 포인터 변수와 참조자를 각각 이용하여
// num의 값을 출력하세요.
// ======================================================
void test3()
{
	const int num = 12;
	const int* p = &num;
	const int*& ref = p;

	cout << "포인터변수: " << *p;
	cout << "참조자: " << *ref;
}

// ======================================================
// 문제 4
// 길이를 매개변수로 전달받아
// 해당 길이의 문자열을 저장할 수 있는
// 동적 배열을 생성하세요.
//
// 생성한 배열의 시작 주소를 반환하는
// 함수를 작성하세요.
//
// 작성한 함수를 테스트하는 코드도 작성하세요.
// ======================================================
char* strAddress(int len)
{
	char* str = new char[len];
	return str;
}

void test4()
{
	int len;
	char* str;

	cout << "문자열의 길이 입력: ";
	cin >> len;

	str = strAddress(len);

	delete[] str;
}

// ======================================================
// 문제 5
// 다음 Point 구조체를 작성하세요.
//
// xpos : int
// ypos : int
//
// 두 개의 Point 구조체를 const 참조자로 전달받아
// 각각의 xpos끼리 더하고,
// ypos끼리 더한 새로운 Point를 생성하세요.
//
// 새로운 Point는 new 연산자를 사용해 생성하고,
// 생성한 Point를 참조형으로 반환하는
// PntAdder 함수를 작성하세요.
// ======================================================
typedef struct {
	int xpos;
	int ypos;
} Point;

Point& PntAdder(const Point& p1, const Point& p2)
{
	Point* p = new Point;

	p->xpos = p1.xpos + p2.xpos;
	p->ypos = p1.ypos + p2.ypos;

	return *p;
}

void test5()
{
	Point* p1 = new Point;
	Point* p2 = new Point;

	p1->xpos = 10;
	p1->ypos = 20;
	p2->xpos = 30;
	p2->ypos = 40;

	Point& p3 = PntAdder(*p1, *p2);

	delete p1;
	delete p2;
	delete& p3;
}

int main()
{

}