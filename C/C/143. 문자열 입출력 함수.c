////	문자열 입출력 라이브러리 함수 gets_s, puts
//
//#include <stdio.h>
//
//int main()
//{
//	char name[100];
//	char address[100];
//
//	printf("이름을 입력하시오: ");	// 문자열(한 단어 이상)을 입력할 때 사용
//	gets_s(name, sizeof(name));		// 문자 사이의 공백도 포함시킴
//	printf("현재 거주하는 주소를 입력하시오: ");
//	gets_s(address, sizeof(address));
//	puts(address);
//	puts(name);
//
//	// 문자열의 이름만 
//	printf("안녕하세요, %s에 사는 %s씨. \n", address, name);	
//}