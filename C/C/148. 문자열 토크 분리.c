////	문자열 토크 분리 strtok 함수
//
//#include <string.h>
//#include <stdio.h>
//
//char s[] = "Man is immortal, because he has a soul";
//char seps[] = " ,\t\n";					// 분리자 (공백, 탭, 뉴라인, 콤마)
//char* token;
//
//int main()
//{
//	// 문자열을 전달하고 다음 토큰을 얻는다.
//	token = strtok(s, seps);
//	while (token != NULL)
//	{
//		// 문자열 s에 토큰이 있는 동안 반복한다.
//		printf("토큰: %s\n", token);
//		// 다음 토큰을 얻는다.
//		token = strtok(NULL, seps);
//	}
//}
//
////	strtik() 함수를 사용하면 문장에서 단어를 쉽게 분리
////	공백, \n, \t 등을 분리자로 사용해서