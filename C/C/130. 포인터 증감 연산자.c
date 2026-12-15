//#include <stdio.h>
//
//int main()
//{
//	int i = 10;
//	int* pi = &i;
//
//	//printf("i = %d, pi = %d\n", i, *pi);
//	//printf("&i = %p, pi = %p\n", &i, pi);
//	//(*pi)++;									// i++과 같은 의미
//	//printf("i = %d, pi = %d\n", i, *pi);
//	//printf("&i = %p, pi = %p\n", &i, pi);		// 주소 값은 변화가 없다
//
//	//printf("i = %d, pi = %d\n", i, *pi);
//	//printf("&i = %p, pi = %p\n", &i, pi);
//	//*pi++;									// 후위를 먼저 계산
//	//printf("i = %d, pi = %d\n", i, *pi);		// pi == 쓰레기 값
//	//printf("&i = %p, pi = %p\n", &i, pi);		// 주소값 4Byte 증가
//	
//	//printf("i = %d, pi = %d\n", i, *pi);
//	//printf("&i = %p, pi = %p\n", &i, pi);
//	//*++pi;
//	//printf("i = %d, pi = %d\n", i, *pi);		// pi == 쓰레기 값
//	//printf("&i = %p, pi = %p\n", &i, pi);		// 주소값 4Byte 증가
//
//	printf("i = %d, pi = %d\n", i, *pi);
//	printf("&i = %p, pi = %p\n", &i, pi);
//	++*pi;
//	printf("i = %d, pi = %d\n", i, *pi);		// i값 1 증가
//	printf("&i = %p, pi = %p\n", &i, pi);		// 주소 값 변화 X
//}