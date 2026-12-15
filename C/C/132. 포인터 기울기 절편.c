//// 포인터 기울기 절편
//
//#include <stdio.h>
//#include <windows.h>
//
//int get_line_parameter(int x1, int x2, int y1, int y2, float* slope, float* yinter)
//{
//	if (x1 == x2)
//		return -1;
//	else
//	{
//		*slope = (float)(y2 - y1) / (float)(x2 - x1);
//		*yinter = y1 - (*slope) * x1;
//		return 0;
//	}
//}
//
//int main()
//{
//	SetConsoleOutputCP(CP_UTF8);
//	float s, y;
//	int x1, x2, y1, y2;
//	x1 = 0;
//	x2 = 0;
//	y1 = 0;
//	y2 = 0;
//	while (1)
//	{
//		printf("정수 4개 입력: ");
//		scanf("%d %d %d %d", &x1, &x2, &y1, &y2);
//
//		if (x1 == 0 || x2 == 0 || y1 == 0 || y2 == 0)
//		{
//			printf("종료\n");
//			break;
//		}
//		if (get_line_parameter(x1, x2, y1, y2, &s, &y) == -1)
//			printf("에러\n");
//		else
//			printf("기울기는 %.2f, y절편은 %.2f\n", s, y);
//	}
//}
//
////	else if 를 사용하려면 연관된 조건에서만 사용
////	조건이 연관이 없다면 if 를 2개 사용	-> 가독성이 훨씬 좋다