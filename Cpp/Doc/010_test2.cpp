#include <iostream>
using namespace std;

// ======================================================
// 문제 1
// 정수형 참조자를 인자로 전달받아
// 전달받은 참조자의 값을 1씩 증가시키는 함수를 작성하세요.
// ======================================================
void addValue(int& num)
{
	num++;
}

void test1()
{
	int num = 1;

	addValue(num);
}

// ======================================================
// 문제 2
// 정수형 참조자를 인자로 전달받아
// 전달받은 참조자의 부호를 바꾸는 함수를 작성하세요.
// ======================================================
void minusValue(int& num)
{
	num = -num;
}

void test2()
{
	int num = 1;

	minusValue(num);
}
// ======================================================
// 문제 3
// 다음 num의 주소값을 저장하는 포인터 변수를 선언하세요.
//
// const int num = 12;
//
// 그리고 그 포인터 변수를 참조하는 참조자를 선언하세요.
// 포인터 변수와 참조자를 각각 이용하여
// num에 저장된 값을 출력하세요.
// ======================================================
void test3()
{
	const int num = 12;
	const int* ptr1 = &num;
	const int*& ptr2 = ptr1;

	cout << "ptr1: " << *ptr1 << endl;
	cout << "ptr2: " << *ptr2 << endl;
}
// ======================================================
// 문제 4
// 길이를 매개변수로 전달받아
// 해당 길이의 문자열을 저장할 수 있는 배열을 생성하고,
// 생성한 배열의 주소값을 반환하는 함수를 작성하세요.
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

	cout << "배열의 길이 입력: ";
	cin >> len;

	str = strAddress(len);

	delete[] str;
}

// ======================================================
// 문제 5
// 다음 Point 구조체를 정의하세요.
//
// typedef struct {
//     int xpos;
//     int ypos;
// } Point;
//
// Point 구조체 2개를 매개변수로 전달받는
// PntAdder 함수를 작성하세요.
//
// 두 Point의 xpos끼리 더하고,
// ypos끼리 더하여 새로운 Point를 생성하세요.
//
// 새로운 Point는 new 연산자를 이용해 생성하고,
// 생성한 Point를 참조형으로 반환하세요.
// ======================================================
typedef struct {
	int xpos;
	int ypos;
} Point;

Point& PntAdder(const Point& p1, const Point& p2)
{
	Point *p3 = new Point;
	p3->xpos = p1.xpos + p2.xpos;
	p3->ypos = p1.ypos + p2.ypos;

	return *p3;
}

int main()
{
	test3();
}