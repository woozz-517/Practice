//// XOR를 이용한 암호화
//
//#include <stdio.h>
//
//int main(void)
//{
//	char data = 'a';
//	char key = 0xff;
//	char e_data, o_data;
//
//	printf("원래의 문자=%c\n", data);
//
//	e_data = data ^ key;
//	printf("암호화된 문자 = %c\n", e_data);
//
//	o_data = data ^ key;
//	printf("복호화된 문자 = %c\n", o_data);
//
//	return 0;
//}
//
////	하나의 문자를 암호화하기 위해서는 x = x ^ key; 하면된다
////	복호화도 마찬가지