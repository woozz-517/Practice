////	시간 맞추기 프로그램 함수 활용

//#include <stdio.h>
//#include <time.h>
//
//int main()
//{
//	time_t start, end; // time_t는 unsigned long과 동일하다.
//	start = time(NULL);
//	printf("10초가 되면 엔터키를 누르세요\n");
//	while (1)
//	{
//		if (getchar())
//			break;
//	}
//	printf("종료되었습니다. \n");
//	end = time(NULL);
//	printf("경과된 시간은 %1d 초입니다. \n", end - start); // long d -> %1d
//	return 0;
//}