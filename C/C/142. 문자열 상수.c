//// 문자열 상수
//
//#include <stdio.h>
//#include <string.h>				// strcpy 함수 쓰기 위해
//
//int main()
//{
//	char* p = "HelloWorld";
//	printf("%s \n", p);
//
//	p = "Welcome to C World!";
//	printf("%s \n", p);
//
//	p = "Goodbye";
//	printf("%s \n", p);
//
//	// 포인터 상수라 값을 변경하려 하면 오류 발생
//	//p[0] = 'a';				// p[0] 인덱스의 값 'G'를 'a'로 변경
//
//	strcpy(p, "Hello");	//	스트링 카피 : p의 값("Goodbye")을 "Hello"로 변경
//}
//
////	문자열 상수는 값의 변경이 불가능하다
////	포인터 형으로 되어 있으면 문자열 상수
