////	2차원 배열 함수 전달
//
//#include <stdio.h>
//
//#define YEARS 3
//#define PRODUCTS 5
//
//int sum(int scores[YEARS][PRODUCTS]);
//
//int main()
//{
//	int sales[YEARS][PRODUCTS] = { {1,2,3}, { 4,5,6 }, { 7,8,9 }};
//	int total_sale;
//
//	total_sale = sum(sales);
//	printf("총매출은 %d입니다.\n", total_sale);
//}
//
//int sum(int scores[YEARS][PRODUCTS])
//{
//	int y, p;
//	int total = 0;
//
//	for (y = 0; y < YEARS; y++)
//		for (p = 0; p < PRODUCTS; p++)
//			total += scores[y][p];
//	return total;
//}
//
////	덧셈은 같은 행렬 크기일때만 가능
////	곱셈은 a행렬의 행과 b행렬의 열의 크기가 같은 것도 가능
////		2 * 3 배열과 3 * 2 배열끼리 곱셈 가능 (행렬곱셈)
//
////	2차원 배열도 함수로 전달 가능, 전달시 배열 이름만 전달
////		-> 배열의 시작 주소 값부터 전달(집 문서)
////	함수에서 전달 받을때도 2차원 배열로 전달 받아야 한다
//
////	C언어에서 3차원 배열 등 n차원의 배열 차원의 수가 제한이 없다
////	차원의 크기가 커질수록 메모리 양이 급격하게 늘어나므로 특별한 경우 제외하고,
////		3차원 이상의 다차원 배열은 피하는 것이 좋다