////	구조체 반환형 함수
//
//#include <stdio.h>
//
//struct simple {
//	int data1;
//	int data2;
//};
//
//void show(struct simple ts)
//{
//	printf("data1: %d, data2: %d\n", ts.data1, ts.data2);
//}
//
//struct simple getdata(void)
//{
//	struct simple temp;
//	printf("두 개의 정수 입력: ");
//	scanf("%d %d", &temp.data1, &temp.data2);
//	return temp;
//}
//
//int main()
//{
//	struct simple s = getdata();
//	show(s);					// s의 멤버 출력
//}