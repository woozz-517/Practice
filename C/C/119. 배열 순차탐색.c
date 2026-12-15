//// 배열 순차 탐색 몇 번째 '인덱스'를 찾는 코드
//
//#include <stdio.h>
//#define SIZE 10
//
//int main()
//{
//	int key, i;
//	int list[SIZE] = { 1,2,3,4,5,6,7,8,9 };
//
//	printf("탐색할 값을 입력하시오 : ");
//	scanf("%d", &key);
//
//	for (i = 0; i < SIZE; i++)
//		if (list[i] == key)
//
//	printf("탐색 성공 인덱스 = %d\n", i);
//	printf("탐색 종료\n");
//	return 0;
//}
//
////	순차 탐색 : 원소를 순서대로 하나씩 비교하여 탐색
////	정리되지 않은 배열에서도 사용 가능
////	배열이 크기만큼 반복하여 시간이 오래 걸림