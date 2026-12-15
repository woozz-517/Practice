////	팩토리얼 구하기 순환(재귀) 함수 활용
//
//#include <stdio.h>
//
//int fac(int x)		//	순환(재귀) 함수
//{
//	if (x == 0)		//	반복문 for 없이 팩토리얼을 구할 수 있음
//		return 1;
//	else
//		return x * (fac(x - 1)); 
//}
//int main()
//{
//	int x;
//	printf("정수 입력: ");
//	scanf("%d", &x);
//
//	printf("%d!의 값: %d", x, fac(x));
//}