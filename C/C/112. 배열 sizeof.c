////	배열 원소의 개수 계산
//
//#include <stdio.h>
//
//int main()
//{
//	int scores[] = { 1,2,3,4,5,6 };
//	int i, size;
//
//	//	sizeof : 배열의 크기를 나타내는 함수
//	//	배열 원소 개수 자동 계산
//	size = sizeof(scores) / sizeof(scores[0]);	//	배열의 총 크기 / 인덱스 0의 배열의 크기
//
//	for (i = 0; i < size; i++)
//	{
//		printf("%d  ", scores[i]);
//	}
//}
//
////	배열의 원소 개수를 계산할 때 sizeof 유용
////	sizeof(배열 이름) / sizeof(배열의 0번 인덱스)