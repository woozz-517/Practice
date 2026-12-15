////	공용체
//
//#include <stdio.h>
//
//union example {				// 공용체 선언
//	int i;
//	char c;
//};
//
//int main()
//{
//	union example v;		//	공용체의 변수 선언
//
//	v.c = 'A';
//	printf("v.c: %c   v.i= %i\n", v.c, v.i);
//
//	v.i = 10000;
//	printf("v.c: %c   v.i= %i\n", v.c, v.i);
//}
//
////	같은 메모리 공간에 저장되어 있기 때문에 하나의 값을 입력하면
////	나머지의 값은 쓰레기값이 된다