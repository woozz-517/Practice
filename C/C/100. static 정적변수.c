//// 정적 변수 static (정적 지역 변수)
//
//#include <stdio.h>
//
//void sub() {
//	static int scount = 0;		// 정적지역변수 static을 붙이면 지역변수가 정적 변수로 된다
//	int acount = 0;
//
//	printf("scount = %d\t", scount);
//	printf("acount = %d\n", acount);
//	scount++;
//	acount++;
//}
//
//int main() {
//	sub();
//	sub();
//	sub();
//	return 0;
//}
//// 위 코드에서 static은 초기화를 1번만 하는 특성으로 인해
////		값이 증가하게 된다
//
////	정적 변수 (static)
////	1. 한 번만 초기화 한다(전역 변수의 특성)
////	2. 지역 변수에 사용시 중괄호가 끝나고도 메모리에 남아있는다
////	다른 소스 파일에서 사용하지 못함
