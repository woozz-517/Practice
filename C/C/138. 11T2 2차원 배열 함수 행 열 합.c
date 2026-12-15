//#include <stdio.h>
//
//void row_sum(int data[3][5], int row, int col)		// 함수 반환형 int로 적음
//{
//	int i, j, sum;
//	for (i = 0; i < row; i++) {
//		sum = 0;
//		for (j = 0; j < col; j++)
//			sum += data[i][j];
//		printf("%d행의 합계 : %d\n", i, sum);		// 줄바꿈 빼먹음
//	}
//}
//
//void col_sum(int data[3][5], int row, int col)		// 함수 반환형 int로 적음
//{
//	int i, j, sum;
//	for (j = 0; j < col; j++) {
//		sum = 0;
//		for (i = 0; i < row; i++)
//			sum += data[i][j];
//		printf("%d열의 합계 : %d\n", j, sum);		// 줄바꿈 빼먹음
//	}
//}
//
//int main()
//{
//	int data[3][5] = {			//	배열 선언에 세미콜론 빼먹음
//		{12,56,32,16,98},
//		{99,56,34,41,3},	
//		{65,3,87,78,21}
//	};
//
//	row_sum(data, 3, 5);		//	함수 호출을 row_sum(data[3][5], 3, 5); 
//	col_sum(data, 3, 5);		//	이따구로 함 및 세미콜론 빼먹음
//}
//
//
//// 5번 temp 변수에 포인터