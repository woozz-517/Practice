////	구조체 선언 및 초기화 크기
//
//#include <stdio.h>
//struct student {
//	int number;					// 멤버를 어떤 순서에 두느냐에 따라 메모리 손실 발생
//	char name[10];				// 4 또는 8의 배수 크기로 데이터를 맞춰주는게 좋음
//	double grade;
//};
//
//int main()
//{
//	struct student s = { 24,"Kim",4.3 };	// 구조체 선언과 동시에 초기화
//
//	//s.number = 20190001;
//	//strcpy(s.name, "홍길동");
//	//s.grade = 4.3;
//
//	printf("학번: %d\n", s.number);
//	printf("이름: %s\n", s.name);
//	printf("학점: %lf\n", s.grade);
//	printf("구조체의 사이즈: %u\n",sizeof(s));		// 24Byte
//	printf("학번: %u\n", &s.number);
//	printf("이름: %u\n", &s.name);
//	printf("학점: %u\n", &s.grade);
//}
//
////	구조체 패딩
////	구조체 멤버드르이 데이터 크기를 합치면 22Byte 여야 하지만 24Byte 출력
////	컴파일러가 빈공간(패딩)을 넣어서 8의 배수가 되도록(64비트 개발환경에서 8바이트 단위로 메모리 접근)