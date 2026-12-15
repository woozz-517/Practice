////	typedef
//
//#include <stdio.h>
//
//typedef struct point {
//	int x;
//	int y;
//}POINT;
//
//POINT translate(POINT p, POINT delta);	// 반환형이 POINT, 매개변수도 POINT
//
//int main()
//{
//	POINT p = { 2, 3 };
//	POINT delta = { 10, 10 };
//	POINT result;
//
//	result = translate(p, delta);
//	printf("새로운 점의 좌표는(%d, %d)입니다.\n", result.x, result.y);
//}
//
//POINT translate(POINT p, POINT delta)
//{
//	POINT new_p;
//
//	new_p.x = p.x + delta.x;
//	new_p.y = p.y + delta.y;
//
//	return new_p;
//}
//
////	typedef(타입디파인)은 새로운 자료형을 정의하는것 (자료형 이름 바꾸기)
////	구조체 이름이 매우 길기 때문에 구조체에서 많이 사용