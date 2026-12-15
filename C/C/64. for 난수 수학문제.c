////	수학문제 자동 출제 반복문 for, 난수 활용
//
//#include <stdio.h>
//#include <stdlib.h>
//#include <time.h>
//
//int main()
//{
//	int x, y, answer, i;
//	srand(time(NULL));		//현재의 시각을 시드로 사용하는것(가장 일반적인 방법 srand)
//
//	for (i = 0; i < 3; i++) {
//		x = rand() % 10;
//		y = rand() % 10;
//		printf("%d + %d = ", x, y);
//		scanf("%d", &answer);
//		if (x + y == answer)
//			printf("맞았습니다. \n");
//		else
//			printf("틀렸습니다. \n");
//	}
//	return 0;
//}