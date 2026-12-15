//// 구조체  두 점 사이의 거리 함수 활용
//
//#include <stdio.h>
//#include <math.h>
//struct point {
//	int x;
//	int y;
//};
//
//double po_f(struct point p1, struct point p2)
//{
//	int xdiff, ydiff;
//	double dist;
//
//	xdiff = p1.x - p2.x;
//	ydiff = p1.y - p2.y;
//
//	dist = sqrt((double)(xdiff * xdiff + ydiff * ydiff));
//
//	return dist;
//}
//
//int main()
//{
//	struct point p1, p2;
//	//int xdiff, ydiff;
//	//double dist;
//
//	printf("점의 좌표를 입력하시오(x y): ");
//	scanf("%d %d", &p1.x, &p1.y);
//
//	printf("점의 좌표를 입력하시오(x y): ");
//	scanf("%d %d", &p2.x, &p2.y);
//
//	//xdiff = p1.x - p2.x;									// 함수로 변경
//	//ydiff = p1.y - p2.y;
//
//	//dist = sqrt((double)(xdiff * xdiff + ydiff * ydiff));
//
//	printf("두 점 사이의 거리는 %lf입니다.\n", po_f(p1,p2));
//}