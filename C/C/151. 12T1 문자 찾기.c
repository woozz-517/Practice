////	12장 Test1 문자열에서 문자 찾기
//
//#include <stdio.h>
//#include <string.h>
//#define SIZE 100
//
//int str_chr(char* s, char c)
//{
//	int i;
//	int count = 0;
//	for (i = 0; i < strlen(s); i++)			// 문자열의 길이보다 작게
//	{
//		if (s[i] == c)				// 입력한 문자와 해당 인덱스의 문자가 같으면
//			count++;						// count 하나 증가시켜라	
//	}
//	return count;
//}
//
//int main()
//{
//	char str[SIZE];
//	char ch;
//	printf("문자열을 입력하시오: ");
//	gets_s(str, SIZE);						// 문자열을 입력 받고
//
//	printf("개수를 셀 문자를 입력하시오: ");
//	ch = getchar();							// 문자 '하나'를 입력 받고 ch에 저장
//	printf("%c의 개수 : %d\n", ch, str_chr(str, ch));
//}						//	입력한 문자열과 개수를 셀 문자 하나 함수로 전달
//
//
//
//// 널 문자를 뺀 99개만 입력 받을 수 있다