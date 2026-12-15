////	포인터 대상 변경
//
//#include <stdio.h>
//
//int main()
//{
//	int x = 10, y = 20;
//	int* p = NULL;
//	//int* p;						// 이런 방식으로 선언하는건 지양
//
//	p = &x;
//	printf("*p = %d\n\n", *p);
//	*p = 100;
//	printf("*p = %d\n\n", *p);
//
//	p = &y;
//	printf("*p = %d\n\n", *p);
//	*p = 200;
//	printf("*p = %d\n\n", *p);
//}
//
////	포인터 변수 선언시 초기화도 항상 같이 초기화 값이 없으면 NULL로 초기화