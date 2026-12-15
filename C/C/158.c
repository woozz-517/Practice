////	구조체와 포인터
////	2, 구조체의 멤버로 포인터 변수가 선언되는 경우
//
//#include <stdio.h>
//
//struct perInfo {
//	char addr[30];
//	char tel[20];
//};
//struct person {
//	char name[20];
//	char piD[20];
//	struct perInfo* info;	//perInfo를 가리키는 info라는 포인터 변수
//};
//int main()
//{
//	struct perInfo info = { "Seoul", "010-0000-0001" };
//	struct person man = { "Hong", "123456-1234567", &info };
//
//	//man.info = &info;		//man이라는 구조체 변수의 info멤버라는 info라는 구조체 변수를 가리킴
//
//	printf("name: %s\n", man.name);
//	printf("piD: %s\n", man.piD);
//	printf("addr: %s\n", man.info->addr);
//	printf("tel: %s\n", man.info->tel);
//}