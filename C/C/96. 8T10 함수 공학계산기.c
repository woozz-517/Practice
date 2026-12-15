////	8장 Test10 공학용 계산기 함수 활용

//#include <stdio.h>
//#include <math.h>
//
//int factorial(int fac_n)
//{
//	int fac_result = 1;
//	for (int fac_i = 1; fac_i <= fac_n; fac_i++)
//	{
//		fac_result *= fac_i;
//	}
//	return fac_result;
//}
//
//double sine(double sin_d)
//{
//	return sin((3.141592 * sin_d) / 180);
//}
//
//double log_base10 (double log_n)
//{
//	return log10(log_n);
//}
//
//double squareroot(double root_n)
//{
//	return sqrt(root_n);
//}
//
//int main()
//{
//	int c, n;
//	double m;
//	char error;
//	do
//	{
//		printf("1. 팩토리얼\n2. 싸인\n3. 로그 (base 10)\n4. 제곱근\n5. 종료\n");
//		printf("선택해주세요 :	");
//		scanf("%d", &c);
//		scanf("%c", &error);
//
//		switch (c)
//		{
//		case 1:
//			printf("정수를 입력하시오 : ");
//			scanf("%d", &n);
//			printf("결과 = %d\n", factorial(n));
//			break;
//
//		case 2:
//			printf("각도를 입력하시오 : ");
//			scanf("%lf", &m);
//			printf("결과 = %lf\n", sine(m));
//			break;
//		case 3:
//			printf("실수값을 입력하시오 : ");
//			scanf("%lf", &m);
//			printf("결과 = %lf\n", log_base10(m));
//			break;
//		case 4:
//			printf("실수값을 입력하시오 : ");
//			scanf("%lf", &m);
//			printf("결과 = %lf\n", squareroot(m));
//			break;
//		case 5:
//			printf("종료합니다.");
//			break;
//		default:
//			printf("잘못 입력하셨습니다. 다시 입력해주세요.\n");
//			break;
//		}
//	}
//	while (c < 1 || c > 5);
//}