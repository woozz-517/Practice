////	산술 계산기
//
//#include <stdio.h>
////int result = 0;		// result는 필요 없음 printf(함수) 바로 결과값 출려
//
//// 각 함수의 count는 static을 사용해 이름만 같고 다 해당 범위내에서 값은 다 다름
//// static은 지역 변수라 모두 갖게 하려면 전역 변수 사용(main) 위에
//int add(int num1, int num2)
//{
//	static int count;
//	count++;
//	printf("덧셈은 총 %d번 실행되었습니다.\n", count);
//	return num1 + num2;
//}
//
//int sub(int num1, int num2)
//{
//	static int count;
//	count++;
//	printf("뺄셈은 총 %d번 실행되었습니다.\n", count);
//	return  num1 - num2;
//}
//
//int mul(int num1, int num2)
//{
//	static int count;
//	count++;
//	printf("곱셈은 총 %d번 실행되었습니다.\n", count);
//	return num1 * num2;
//}
//
//int div(int num1, int num2)
//{
//	static int count;
//	count++;
//	printf("나눗셈은 총 %d번 실행되었습니다.\n", count);
//	return num1 / num2;
//}
//
//int main()
//{
//	int num1, num2;
//	char t;
//	while (1)
//	{
//		printf("연산을 입력하시오 : ");
//		scanf("%d %c %d", &num1, &t, &num2);
//		if (t == '+')
//			printf("연산 결과 : %d\n\n", add(num1, num2));
//		else if (t == '-')
//			printf("연산 결과 : %d\n\n", sub(num1, num2));
//		else if (t == '*')
//			printf("연산 결과 : %d\n\n", mul(num1, num2));
//		else if (t == '/')
//			printf("연산 결과 : %d\n\n", div(num1, num2));
//		else
//			printf("잘못 입력\n\n");
//
//	}
//}