////	수학적인 조합 값을 구하는 예제
//#include <stdio.h>
//
////	팩토리얼 값을 반환 / 반환형 O, 매개변수 X
//int fac(int n)
//{
//	int i, result = 1;
//
//	for (i = 1; i <= n; i++)
//		result *= i;		// result = result * i
//	return result;
//}
//
////	팩토리얼 값을 이용하여 조합값을 계산
//int combination(int n, int r)
//{
//	return (fac(n) / (fac(r) * fac(n - r)));
//}
//
////	사용자로부터 값을 입력 받아서 반환
//int get_int()
//{
//	int n;
//
//	printf("정수를 입력하시오: ");
//	scanf("%d", &n);
//	return n;
//}
//
//int main()
//{
//	int a, b;
//	a = get_int();
//	b = get_int();
//
//	printf("C(%d, %d)) = %d \n", a, b, combination(a, b));
//
//	return 0;
//}