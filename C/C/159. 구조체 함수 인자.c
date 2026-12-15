////	구조체 변수를 함수의 인자로 전달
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
//void swap(struct simple* ps)
//{	// 구조체 변수를 포인터로 받고 있음, 구조체 변수의 주소값이 전달 받을 수 있도록
//	int temp;
//	temp = ps->data1;
//	ps->data1 = ps->data2;	// data2의 값이 data1에 대입됨
//	ps->data2 = temp;
//}
//
//int main()
//{
//	struct simple s = { 10,20 };
//
//	show(s);		// s의 멤버를 출력
//	swap(&s);		// s의 주소값을 출력, 주소값을 넘겼으므로 함수에서
//					//	값 변경시 원본의 값이 바뀐다
//	show(s);		// s의 변경된 멤버 출력
//}