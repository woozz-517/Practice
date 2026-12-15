////	데이터 값이 아닌 인덱스
////	배열 이진 탐색
//
//#include <stdio.h>
//#define SIZE 16
//int binary_search(int list[], int n, int key);
//
//int main()
//{
//	int key;
//	int grade[SIZE] = { 2, 6, 11, 13, 18, 20, 22, 27, 29, 30, 34, 38, 41, 42, 45, 47 };
//	printf("탐색할 값을 입력하시오 : ");
//	scanf("%d", &key);
//	printf("탐색 결과 = %d\n", binary_search(grade, SIZE, key));
//}
//
//int binary_search(int list[], int n, int key)
//{
//	int low, high, middle;
//	low = 0;
//	high = n - 1;							// 마지막 인덱스 == 배열의 크기 - 1
//	while (low <= high)						// 아직 숫자들이 남아있으면
//	{										
//		printf("[%d %d]\n", low, high);		// 첫 인덱스와 마지막 인덱스를 출력한다
//		middle = (low + high) / 2;			// 중간 위치를 계산한다
//		if (key == list[middle])			// 일치하면 탐색 성공
//			return middle;					// 탐색키가 중간 원소와 같다면 중간원소 반환
//		else if (key > list[middle])		// 탐색키가 중간 원소보다 크면
//			low = middle + 1;				// low를 중간값 +1로 변경하여 다시 탐색
//		else
//			high = middle - 1;				// 탐색키가 중간 원소보다 작다면로
//	}										// high를 중간값 -1로 변경하여 다시 탐색
//}
//
////	이진 탐색 : 중간을 기준으로 절반씩 줄여가며 탐색키와 비교
////	정렬이 완료되어 있어야한다.
////	순차 탐색 보다 반복을 훨씬 줄일 수 있다 ( 빠르다 )