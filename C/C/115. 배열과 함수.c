//// 배열과 함수
//
//#include <stdio.h>
//#define STUDENTS 5
//int get_average(int scores[], int n);	// 1 함수의 원형
//
//int main()
//{
//	int scores[STUDENTS] = { 1,2,3,4,5 };
//	int avg;
//
//	avg = get_average(scores, STUDENTS);	// 배열이 인수인 경우, 참조에 의한 호출
//	printf("평균은 %d입니다. \n", avg);		// 배열의 이름이 전달
//	return 0;
//}
//
//int get_average(int scores[], int n)	// 2 배열의 원본이 score[]로 전달
//{
//	int i;
//	int sum = 0;
//
//	for (i = 0; i < n; i++)
//	sum += scores[i];
//	
//	return sum / n;
//	
//}
//// ★ 배열도 변수다.
////		하나의 인덱스 요소는 변수 1개의 데이터와 같다
////		int a == b[0]
//
////	함수 호출시 배열의 이름을 인자로 전달하면,
////	배열의 주소값(0번 인덱스의 시작 주소)이 전달됨
////	원본이 전달되어 요소(데이터)를 수정할 수 있음 == call by reference 방식 (참조에 의한 호출)
//
////	함수에서 받을 때는 배열의 타입으로 받아줘야 함 (단, 포인터 방식도 존재)
////	(예, int get_sum(int scores[], int n)
////	하지만 함수를 받을때 const(기호 상수)를 사용하면 변경 불가
////	(예, int get_sum(const int scores[], int n)
//
