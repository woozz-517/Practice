////	5장 Test5 실수 사칙연산 음수만 출력 조건연산자 활용
//
//#include <stdio.h>
//
//int main(void)
//{
//	double N1 = 0, N2 = 0;
//
//	printf("실수1: ");
//	scanf("%lf", &N1);
//	printf("실수2: ");
//	scanf("%lf", &N2);
//
//	N1 + N2 < 0 ? printf("%lf + %lf = %lf\n", N1, N2, N1 + N2) : 0;
//	N1 - N2 < 0 ? printf("%lf - %lf = %lf\n", N1, N2, N1 - N2) : 0;
//	N1 * N2 < 0 ? printf("%lf * %lf = %lf\n", N1, N2, N1 * N2) : 0;
//	N1 / N2 < 0 ? printf("%lf / %lf = %lf\n", N1, N2, N1 / N2) : 0;
//}