////	문자 포인터 배열
//
//#include <stdio.h>
//
//int main()
//{
//	int i;
//	char menu[5][10] = {			// char* menu[5]  == 문자 포인터 배열
//		"init",
//		"open",
//		"close",
//		"read",
//		"write"
//	};
//
//	for (i = 0; i < 5; i++)
//		printf("%d번째 메뉴 : %s \n", i, menu[i]);
//
//	//==========================================================
//
//	char arr[] = "apple";				// 포인터 변수라 값이 변경이 가능하다
//
//	printf("변경 전 = %s\n", arr);
//		arr[1] = 'a';
//	printf("변경 후 = %s\n", arr);
//}