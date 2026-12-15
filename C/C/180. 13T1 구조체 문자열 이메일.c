////	13장 Test1 구조체 문자열 구조체 이메일
//
//#include <stdio.h>
//
//struct Email { char title[100];
//	char sender[100];
//	char receiver[100];
//	char content[100]; };
//
//int main()
//{
//	struct Email email;
//
//	printf("메일제목 : ");
//	scanf("%s", email.title);
//	printf("수신자 : ");
//	scanf("%s", email.sender);
//	printf("발신자 : ");
//	scanf("%s", email.receiver);
//	printf("내용 : ");
//	getchar();							// 이전 엔터 제거
//	scanf("%[^\n]", email.content);		// 엔터 입력하기 전까지 하나의 문자열로 취급
//
//	printf("메일제목 : %s\n", email.title);
//	printf("수신자 : %s\n", email.sender);
//	printf("발신자 : %s\n", email.receiver);
//	printf("내용 : %s\n", email.content);
//}