//// 9장 Test1 1~n까지의 합 순환기법(재귀 함수)활용
//
//#include <stdio.h>
//
//int sum(int n)
//{
//	//	재귀함수
//	// if (n <= 1) return(1); 
//	if (n == 0)					// 재귀 함수 사용시 일반적인 방법
//		return 0;				// 함수 안에서 함수 호출
//	return (n + sum(n-1));
//}
//int main()
//{
//	int n;
//	printf("정수를 입력하시오 : ");
//	scanf("%d", &n);
//
//	printf("1부터 %d까지의 합 = %d",n, sum(n));
//}
//
////	n = 5 입력 sum(5) 호출		/	sum 5가 호출되면 입력된 'n = 5' + sum(5 - 1) 이 됨
////	5 + sum(4) 호출
////	4 + sum(3) 호출
////	3 + sum(2) 호출
////	2 + sum(1) 호출
////	1 + sum(0) 호출
////	if == 0 이 충족 -> return 0; 으로 종료.