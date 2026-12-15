//// bool 자료형
//
//#include <stdio.h>
//#include <stdbool.h>	//	bool, true, false만 define으로 선언되어 있음
//
//int main(void)
//{
//	bool abe = true;
//
//	printf("%d\n", true + 1);	//	true가 참이라면 연산이 안되어야 정상이지만 연산이 됨
//	printf("%d\n", abe + 1);	//	bool 때문에 true가 1로 계산이 됨
//	printf(abe ? "ture" : "false");
//	printf("\n%s", abe ? "ture" : "false");	//	%s('문자열' 형식지정자)
//											//	%c('문자 하나') 와는 다름
//
//	return 0;
//}
////	bool 자료형의 값은 참(1) 또는 거짓(2) 딱 두 가지
////	조건이 맞냐 / 아니냐 저장하는 용도