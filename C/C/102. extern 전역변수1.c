//// extern 전역 변수 선언 (함수 파일) 외부1
//
//extern int global;
////extern int global = 5;	// 초기화 불가 (다른 값 입력 불가)
//
//extern int all_files;
//
//void global_int(void)
//{
//	printf("외부연결 1 = %d\n", global);
//}
//
//void sub1()
//{
//	all_files = 10;
//}
//
//
////	extern이 붙은 곳에서는 초기화만 불가능!
////	변수를 입력하는 것은 가능