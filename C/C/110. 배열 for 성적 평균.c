////	성적 평균 계산 배열 for 활용
//
//#include <stdio.h>
//#define STUDENTS 5		// 변수의 길이를 매크로로 설정하면 변수의 길이를 수정하기 편하다
//
//int main()
//{
//	int scores[STUDENTS];
//	int sum = 0;
//	int i, average;
//
//	for (i = 0; i < STUDENTS; i++)
//	{
//		printf("학생들의 성적을 입력하시오: ");		// 배열의 값 입력 반복
//		scanf("%d", &scores[i]);
//	}
//	for (i = 0; i < STUDENTS; i++)					// 배열의 합 반복
//	{
//		sum += scores[i];
//	}
//	average = sum / STUDENTS;
//	printf("성적 평균 = %d\n", average);
//}