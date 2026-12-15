////	성적 평균 while 활용
//
//#include <stdio.h>
//
//int main()
//{
//	int grade, n;
//	float sum, average;
//
//	// 필요한 변수들을 초기화한다.
//	n = 0;
//	sum = 0;
//	grade = 0;
//
//	printf("종료 시 음수 입력\n");
//	
//	//	성적을 입력받아서 합계를 구하고 학생 수를 센다.
//
//	while (grade >= 0)
//	{
//		printf("성적을 입력하시오: ");
//		scanf("%d", &grade);
//
//		sum += grade;
//		n++;
//	}
//
//	sum = sum - grade;	//	마지막 데이터를 제거한다.
//	n--;				//	마지막 데이터를 제거한다.
//						//	(n++로 마지막에 +1이 됐으므로)
//	
//	average = sum / n;
//	printf("성적의 평균은 %f입니다.\n", average);
//	
//	return 0;
//}
//
//// 센티널 적용이 안됨