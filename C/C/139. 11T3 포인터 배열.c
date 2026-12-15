//// 내가 작성한 코드 출력 화면만 회전되는것 처럼 보임
//
//#include <stdio.h>
//#define ROWS 4
//#define COLS 4
//
//void arr_print(int arr[ROWS][COLS], int rows, int cols)
//{
//	int i, j;
//
//	printf("처음 출력 되는 배열\n");
//	for (i = 0; i < rows; i++)
//	{
//		for (j = 0; j < cols; j++)
//			printf("%4d", arr[i][j]);
//
//		printf("\n");
//	}
//	printf("\n");
//}
//
//void arr_change(int arr[ROWS][COLS], int rows, int cols)
//{
//	int i, j;
//
//	printf("출력 되는 배열\n");
//	for (j = 0; j < cols; j++)
//	{
//		for (i = rows - 1; i >= 0; i--)
//				printf("%4d", arr[i][j]);
//
//		printf("\n");
//	}
//	printf("\n");
//	printf("출력 되는 배열\n");
//	for (i = rows - 1; i >= 0; i--)
//	{
//		for (j = cols - 1; j >= 0; j--)
//				printf("%4d", arr[i][j]);
//
//		printf("\n");
//	}
//	printf("\n");
//	printf("출력 되는 배열\n");
//	for (j = cols - 1; j >= 0; j--)
//	{
//		for (i = 0; i < rows; i++)
//				printf("%4d", arr[i][j]);
//
//		printf("\n");
//	}
//	printf("\n");
//	printf("출력 되는 배열\n");
//	for (i = 0; i < rows; i++)
//	{
//		for (j = 0; j < cols; j++)
//			printf("%4d", arr[i][j]);
//
//		printf("\n");
//	}
//	printf("\n");
//}
//
//int main()
//{
//	int arr[ROWS][COLS] = { 
//		{1,2,3,4},
//		{5,6,7,8},
//		{9,10,11,12},
//		{13,14,15,16} };
//
//	arr_print(arr, ROWS,COLS);
//	arr_change(arr, ROWS, COLS);
//}