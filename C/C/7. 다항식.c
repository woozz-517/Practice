////	다항식 계산 pow 함수 활용
//
//#include<stdio.h>
//#include <math.h>	// pow 함수를 쓰기위해 사용
//
//int main(void)
//{
//	double x, y;
//	printf("실수 한 개 입력 ");
//	scanf("%lf", &x);
//
//	//y = 3 * x * x + 7 * x + 11; // pow 함수 사용 X
//
//	//y = 3 * pow(x, 2) + 7 * x + 11; // pow 함수 사용
//
//	//printf("% lf", y);
//
//	printf("다항식 = %lf", y = 3 * pow(x, 2) + 7 * x + 11); // y 변수를 printf 안에 포함하여 사용 (한 줄의 명령어로 처리)
//
//	return 0;
//}
//
////	제곱, 세제곱 등의 다항식은 컴파일러가 알아먹지 못하기 때문에
////	x * x, x * x * x 등으로 풀어주어야 한다.
////	pow (밑수, 지수)