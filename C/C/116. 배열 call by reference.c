//// 배열 함수 call by reference 방식 (참조에 의한 호출)
//
//#include <stdio.h>
//#define SIZE 7
//
//void square_array(int a[], int size);
//void print_array(int a[], int size);
//
//int main()
//{
//	int list[SIZE] = { 1, 2, 3, 4, 5, 6, 7 };
//
//	print_array(list, SIZE);		
//	square_array(list, SIZE);		// 1. 배열의 원본이 전달
//	print_array(list, SIZE);		// 3. 배열의 값이 바뀜 출력
//}
//
//void square_array(int a[], int size)
//{
//	int i;
//
//	for (i = 0; i < size; i++)		// 2. 배열의 값을 제곱으로 변경
//		a[i] = a[i] * a[i];
//}
//
//void print_array(int a[], int size)
//{
//	int i;
//
//	for (i = 0; i < size; i++)
//		printf("%3d", a[i]);
//	printf("\n");
//}
//
////	ci