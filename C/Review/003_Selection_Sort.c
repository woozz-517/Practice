//#include <stdio.h>
//
//#define SIZE 6
//
//int main(void)
//{
//	int list[SIZE] = { 5, 4, 9, 6, 1, 3 };
//	int min, temp;
//
//	for (int i = 0; i < SIZE - 1; i++)
//	{
//		min = i;
//
//		for (int j = i + 1; j < SIZE; j++)
//		{
//			if (list[min] > list[j])
//			{
//				min = j;
//			}
//		}
//
//		temp = list[i];
//		list[i] = list[min];
//		list[min] = temp;
//	}
//
//	for (int i = 0; i < SIZE; i++)
//	{
//		printf("%d ", list[i]);
//	}
//}