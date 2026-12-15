////	문자열 검색 함수 strchr
//
//#include <stdio.h>
//#include <string.h>
//
//int main()
//{
//	char s[] = "language";
//	char c = 'g';
//	char* p;
//	int loc;
//
//	p = strchr(s, c);
//
//	if (p == NULL)
//		printf("%c가 발견되지 않았음\n", c);
//	else
//	{
//		loc = (int)(p - s + 1);
//		printf("%s에서 첫 번째 %c가 %d번째에서 발견되었음\n", s, c, loc);
//	}
//}
//
////	s 문자열에서 찾은 문자 c의 주소 3번지
////	s의 0번째 인덱스의 시작주소 0번지
////	(int)(p - s) 정수형으로 형변환 하면
////	
////	(int)(3번지 - 0번지) == 정수형으로 3 - 0 == 3