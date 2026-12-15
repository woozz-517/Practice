//#include <stdio.h>
//#define SIZE 6
//
//int main()
//{
//	int i, j;
//	int least, temp;
//	int list[SIZE] = { 5,4,9,6,1,3 };
//
//	for (i = 0; i < SIZE - 1; i++)
//	{
//		least = i;
//		for (j = i + 1; j < SIZE; j++)
//		{
//			if (list[j] < list[least])
//				least = j;
//		}
//		temp = list[i];
//		list[i] = list[least];
//		list[least] = temp;
//	}
//
//	for (i = 0; i < SIZE; i++)
//	{
//		printf("%d ", list[i]);
//	}
//}