//#include <stdio.h>
//#include <stdlib.h>
//#include <time.h>
//
//int main()
//{
//	int i, j;
//	int rotto[6] = { 0 };
//	srand((unsigned)time(NULL));  //srand(time(0));로 현재 시간으로 랜덤 시드 설정해도됨
//	for (i = 0; i < 6; i++)
//	{
//		rotto[i] = rand() % 45 + 1;		// 요소값을 rand() 함수로 초기화, 1~45까지의 수가 입력됨
//		for (j = 0; j < i; j++)		// 이미 저장되어 있는 배열값과 인덱스 번호가 증가된 배열값 비교
//		{
//			if (rotto[i] == rotto[j])	// 만약 같은 값이 나온다면 i를 감소시켜 다시 입력받게 시킨다
//				i--;
//		}
//	}
//	for (i = 0; i < 6; i++)
//		printf("a[%d] = %d \n", i, rotto[i]);
//}