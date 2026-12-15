//// 결합 규칙
//
//#include <stdio.h>
//
//int main(void)
//{
//	int x = 0, y = 0;
//	int result;
//
//	result = 2 > 3 || 6 > 7;
//	printf("%d\n", result);
//
//	result = 2 || 3 && 3 > 2;
//	printf("%d\n", result);
//
//	result = x = y = 1;
//	printf("%d\n", result);
//
//	result =- ++x + y--;
//	printf("%d\n", result);
//	printf("%d\n", y);
//
//	return 0;
//}
//
////	연산자 우선순위		교재 5장 88 ~ 90 페이지 참고
////	콤마 < 대입 < 논리 < 관계 < 산술 < 단항
////	콤마 연산자를 제외하고 대입 연산자가 가장 우선순위가 낮다