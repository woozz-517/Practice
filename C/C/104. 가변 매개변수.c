////	가변 매개 변수
//
//#include <stdio.h>
//#include <stdarg.h>
//int sum(int, ...);		// 가변 매개변수 선언 방식
//int main()
//{
//	int answer = sum(4, 4, 3, 2, 1);		// 맨 앞의 4 == 매개 변수의 개수
//	printf("합은 %d입니다.\n", answer);		//	뒤에 따라오는 매개변수의 수를 맨 앞에 적음
//	return (0);
//}
//
//int sum(int num, ...)
//{
//	int answer = 0;
//	va_list argptr;
//	va_start(argptr, num);
//	for (num; num > 0; num--)
//	{
//		answer += va_arg(argptr, int);
//	}
//	va_end(argptr);
//	return (answer);
//
//}
//
////	가변 매개 변수 : 매개변수의 개수가 가변적으로 변할 수 있는 기능
////	함수 호출 시 (매개 변수의 개수, 매개변수, 매개변수, 매개변수)
////		(예, sum(4, 4, 3, 2, 1))
////		매개변수개수 : 4개, 매개변수 : 4, 3, 2, 1