////	배열 난수로 채우기 for문으로 입출력 활용
//
//#include <stdio.h>
//#include <time.h>
//#include <stdlib.h>
//#define SIZE 5
//
//int main()
//{
//	int i;
//	int scores[SIZE];
//
//	// 배열 난수로 채우기
//	srand((unsigned)time(NULL));
//	for (i = 0; i < SIZE; i++)		
//	{
//		scores[i] = rand() % 100;
//	}
//
//	//	배열의 값 출력
//	for (i = 0; i < SIZE; i++)
//	{
//		printf("scores[%d] = %d\n", i, scores[i]);
//	}
//}
//
////	배열의 복사
////	score2 = score 1;	-> 잘못된 방법
////	포인터 상수 때문에 (포인터 상수는 값 변경 불가)
//
////	for (i = 0; i < SIZE; i++)
////		score[2] = score[1];	-> for 활용으로 반복 복사