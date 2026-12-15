//// 자료형의 크기 sizeof 활용 byte로 계산
//
//#include <stdio.h>
//
//int main(void)
//
//{
//	int x;
//	printf("변수 x의 크기: %d byte\n", sizeof(x));
//	printf("char형의 크기: %d byte\n", sizeof(char));
//	printf("int형의 크기: %d byte\n", sizeof(int));
//	printf("short형의 크기: %d byte\n", sizeof(short));
//	printf("long형의 크기: %d byte\n", sizeof(long));
//	printf("long long형의 크기: %d byte\n", sizeof(long long));
//	printf("float형의 크기: %d byte\n", sizeof(float));
//	printf("double형의 크기: %d byte\n", sizeof(double));
//
//	return 0;
//}
//
////	sizeof() : 변수나 자료형의 크기를 바이트 단위로 구하는 연산자
////	1 Byte = 8 Bit
//
////	작은 따옴표로 문자를 표현할때는 문자 하나만 쓸 수 있다 (예, 'a' = O / 'ab' = X)
//
////	int는 CPU 용량에 따라 메모리 차지 공간이 변한다 (가변성)
////		현재는 4 Byte지만 과거에는 2 Byte 였다 (현재는 short가 2 Byte)
////	long long은 자료형 중 가장 크다
////		교재 4장 16페이지 표 참고
//
////	자료형 -> 크게 나누면 정수형, 부동소수점형(실수형), 문자형으로 나뉜다
//
////	많은 종류의 정수형이 있는 이유
////	비트 수를 늘리면 정수의 범위는 확대시킬 수 있지만, 메모리 공간을 더 많이 필요로 한다