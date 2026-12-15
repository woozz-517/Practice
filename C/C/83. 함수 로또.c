////	로또번호 함수 난수 활용
//
//#include <stdio.h>
//#include <stdlib.h>
//#include <time.h>
//
//#define max 45
//int main()
//{
//	int i;
//
//	srand((unsigned)time(NULL));			// 그냥 rand 함수만 쓰게 되면 한 번 램덤으로 나온 결과값이
//	for (i = 0; i < 6; i++)					//	다시 출력해도 똑같은 값이 나오므로 srand를 사용해 현재 시각을 시드로 사용함
//	{
//		printf("%d     ", 1 + rand()%max);
//	}
//	return 0;
//}