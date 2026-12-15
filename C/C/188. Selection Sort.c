////	17. 선택정렬방식을 이용하여 list[6]={5,4,9,6,1,3}을 정렬하시오.
////	단, 배열의 길이는 매크로로 선언하여 사용하시오.
//
//#include <stdio.h>
//#define SIZE 6
//
//int main()
//{
//	int list[SIZE] = { 5,4,9,6,1,3 };
//	int i, j;
//	int least, temp;
//
//	for (i = 0; i < SIZE - 1; i++)
//	{
//		least = i;
//		for (j = i + 1; j < SIZE; j++)
//		{
//			if (list[least] > list[j])
//				least = j;
//		}
//		temp = list[i];
//		list[i] = list[least];
//		list[least] = temp;
//	}
//	for (i = 0; i < SIZE; i++)
//		printf("%d ", list[i]);
//}
//
//// j == 비교만 하는 역할
//// least == 가장 작은 값의 위치를 기억하는 역할