////	구조체와 포인터
////	1. 구조체 변수를 가리키는 경우
//
//#include <stdio.h>
//
//struct student {
//	int number;
//	char name[20];
//	double grade;
//};
//
//int main()
//{
//	struct student s = { 24, "kim", 4.3 };
//	struct student* p;
//
//	p = &s;
//
//	
//	printf("학번=%d 이름=%s 학점=%lf \n", s.number, s.name, s.grade);
//
//	printf("학번=%d 이름=%s 학점=%lf \n", (*p).number, (*p).name, (*p).grade);
//	//	-> 연산자를 사용해, '*', '.' 생략
//	printf("학번=%d 이름=%s 학점=%lf \n", p->number, p->name, p->grade);
//}
//
//// 대괄호가 없으면 배열이 아니다.
