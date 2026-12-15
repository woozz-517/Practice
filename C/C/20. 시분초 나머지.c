////	시분초를 구하는 나머지 연산자 프로그램
//
//#include <stdio.h>
//#define SEC_PER_MINUTE 60	// 1분은 60초
//#define SEC_PER_HOUR 3600	// 1시간은 3600초
//
//int main(void)
//{
//	int input, minute, second, hour;
//
//	printf("초를 입력하시오 : ");
//	scanf("%d", &input); // 초 단위의 시간을 읽는다.
//
//	hour = input / SEC_PER_HOUR; // 몇 시간
//	minute = (input % SEC_PER_HOUR) / SEC_PER_MINUTE; // 몇 분
//	second = input % SEC_PER_MINUTE; // 몇 초
//
//	printf("%d초는 %d시간 %d분 %d초입니다. \n", input, hour, minute, second);
//
//	return 0;
//}
//
////	시분초 변수값을 하나 더 만들어서 뺀 값을 교환하는게 아니라
////	나머지 연산자를 써서 편하게 수식 만들기
////