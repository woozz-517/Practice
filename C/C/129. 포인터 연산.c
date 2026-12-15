////	포인터 연산
//
//#include <stdio.h>
//
//int main()
//{
//	char* pc;
//	int* pi;
//	double* pd;
//
//	//	( * ) 형변환을 통해 10000은 주소값이 되어버림
//	pc = (char*)10000;
//	pi = (int*)10000;
//	pd = (double*)10000;
//	printf("증가 전 pc = %d, pi = %d, pd = %d\n", pc, pi, pd);
//
//	pc++;
//	pi++;
//	pd++;
//	printf("증가 후 pc = %d, pi = %d, pd = %d\n", pc, pi, pd);
//
//	//	Byte의 크기만큼씩 증가
//	printf("pc+2 = %d, pi+2 = %d, pd+2 = %d\n", pc + 2, pi + 2, pd + 2);
//}
//
//// 증감, 덧셈, 뺄셈만 가능 (주소값을 가지고 연산하기 때문에 곱셈, 나눗셈은 안됨)