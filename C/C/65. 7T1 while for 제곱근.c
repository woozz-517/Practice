////	7장 Test1 무한반복문 제곱구하는 프로그램 while, for문 사용
//
//#include <stdio.h>
//#include <math.h>
//
//int main(void)
//{
//	double x;
//	int n, i;
//	while (1)
//	{
//		printf("구하고자 하는 제곱근의 밑수와 지수입력: ");
//		scanf("%lf %d", &x, &n);
//		if (x == 0)							//	밥 먹었어?
//			break;							//	예		->	밥 안먹는다	(break)
//		if (n <= 0 || x <= 0)				//	아니요	->	배고파?	(if)
//			continue;						//	예		->	밥 먹는다 (printf)
//		for (i = 1; i <= n; i++)			
//		{
//			printf("%.0lf의 %d제곱 = %.0lf\n", x, i, pow(x, i));
//		}
//		
//	}
//}