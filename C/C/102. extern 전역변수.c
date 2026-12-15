//// extern 전역 변수 선언 (main 파일)
//
//#include <stdio.h>
//int global = 1;			//	전역 변수
//
//// static int all_files;	// static을 사용하면 다른 소스파일에서 사용 불가 현재 파일에서만
//
//int all_files;	//	0으로 자동 초기화
//
//int main()
//{
//	printf("전역변수 선언 = %d\n", global);
//	global_int();
//	global_int2();
//
//	printf("==============================================\n");
//	printf("sub1()함수 호출전 all_files값 = %d\n", all_files);
//	printf("sub2()함수 호출전 all_files값 = %d\n", all_files);
//	sub1();
//	printf("sub1()함수 호출후 all_files값 변화 = %d\n", all_files);
//	sub2();
//	printf("sub2()함수 호출후 all_files값 변화 = %d\n", all_files);
//}
//
////	전역 변수를 연결할 때 main이 있는 곳에만 헤더 파일을 선언하면 된다
////	변수를 초기화 하는 것은 변수가 정의된 파일(main)에서만 가능