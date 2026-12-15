////	윤년 계산 관계 연산자 활용
//
////	윤년의 조건
////		연도가 4로 나누어 떨어진다.
////		100으로 나누어 떨어지는 연도는 제외한다.
////		400으로 나누어 떨어지는 연도는 윤년이다.
//
//#include <stdio.h>
//
//int main(void)
//{
//	int year, result;
//
//	printf("연도를 입력하시오: ");
//	scanf("%d", &year);
//
//	result = ((year % 4 == 0) && year % 100 != 0) || (year % 400 == 0);
//	printf("result=%d\n", result);
//
//	return 0;
//}
//
//// 앤드 괄호 잘 확인