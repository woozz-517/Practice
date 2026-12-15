//// 문자열 복사 및 정적 메모리 할당
//
//#include <stdio.h>
//
//int main()
//{
//	char src[] = "The worst things to eat before you sleep";
//	char dst[100];			//	정적 메모리 할당
//	int i;
//
//	printf("원본 문자열 = %s\n", src);
//
//	for (i = 0; src[i] != '\0'; i++) 	// 널문자를 만나면 반복 종료
//		dst[i] = src[i];
//	
//
//	dst[i] = '\0';		// 널문자를 만나면 반복 종료라 널문자가 포함되어 있지 않기 때문에
//							// 널문자 추가 / 널문자가 없으면 뒤로부터 쭉 쓰레기 값 출력
//	printf("복사된 문자열 = %s\n", dst);
//}