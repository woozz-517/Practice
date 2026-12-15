#include <iostream>
#include <string.h>
using namespace std;

// STUDENT의 레퍼런스변수와 국어와 영어 점수를 인자로 전달받아
// 인자로 전달된 STUDENT의 국어와 영어 점수를 kor, eng로 저장하는 함수
// 이를 테스트 하는 코드를 작성
typedef struct {
	char name[100];
	int kor;
	int eng;
} STUDENT;

void setScore(STUDENT& student, int korS, int engS)
{
	student.kor = korS;
	student.eng = engS;
}

void test1()
{
	int kor, eng;
	STUDENT* s1 = new STUDENT;

	cout << "국어점수 입력: ";
	cin >> kor;
	cout << "영어점수 입력: ";
	cin >> eng;

	setScore(*s1, kor, eng);

	cout << "점수" << endl;
	cout << "국어: " << s1->kor <<endl;
	cout << "영어: " << s1->eng <<endl;

	delete s1;
}

//인자로 전달받은 카드 구조체의 참조자에
//사용자로부터 입력받은 카드 모양과 번호를 저장
//이를 테스트 하세요
typedef struct {
	char shape[100];
	int number;
} CARD;

void setCard(CARD& card, const char* shape, const int* num)
{
	strcpy(card.shape, shape);
	card.number = *num;
}

void test2()
{
	char shape[100], int num;
	CARD c;

	cout << "카드모양 입력: ";
	
}

int main()
{
	test1();
}
