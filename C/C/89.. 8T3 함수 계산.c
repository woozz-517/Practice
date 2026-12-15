////	8장 Test3 계산 함수

//#include <stdio.h>
//
//int add(int a, int b)
//{
//	return a + b;
//}
//
//int max(int a, int b)
//{
//	if (a > b)
//	{
//		return a;
//	}
//	else
//		return b;
//}
//
//int min(int a, int b)
//{
//	if (a < b)
//	{
//		return a;
//	}
//	else
//		return b;
//}
//
//int get_int()
//{
//	int a;							//	결과값이 아니라 입력 받아 변수의 초기화를 위한 녀석
//	printf("정수 1개 입력: ");
//	scanf("%d", &a);
//
//	return a;
//
//}
//
//
//int main()
//{
//	int x, y;
//	
//	x = get_int();
//	y = get_int();
//	printf("1. 두 수의 합: %d\n", add(x, y));
//	printf("2. 큰 값: %d\n", max(x, y));
//	printf("3. 작은 값: %d\n", min(x, y));
//}