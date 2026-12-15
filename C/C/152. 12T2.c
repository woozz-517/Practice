////	12장 Test2 문자열에서 문자 찾기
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
//	gets_s(str, SIZE);						
//
//	for (ch = 'a'; ch <= 'z'; ch++)			// a~z까지 몇개가 있는지 
//	{
//		printf("%c: %d\n", ch, str_chr(str, ch));
//	}
//}						
//
//
//
//// 널 문자를 뺀 99개만 입력 받을 수 있다