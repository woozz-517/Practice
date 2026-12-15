////	소문자를 대문자로 변경하는 프로그램 break, continue 활용
//
//#include <stdio.h>
//
//int main()
//{
//	char letter;
//
//	while (1)
//	{
//		printf("소문자를 입력하시오: ");
//		scanf(" %c", &letter);
//
//		if (letter == 'Q')
//			break;							//	빠져 나갈때
//		if (letter < 'a' || letter >'z')
//			continue;						//	다시 반복을 시작할 때
//
//		letter -= 32;						// 아스키 코드 대문자와 소문자의 차이
//		printf("변환된 대문자는 %c입니다.\n", letter);
//	}
//	return 0;
//}
//
//// "   " 안에 들어있기 때문에 문자열로 인식
////	형식 지정자 앞에 공백 (NULL 문자) : 문자열을 끊어주는, 구분을 해주는 역할
////	구분을 해주지 않으면 문자열이 중복되어 출력 (예, 소문자~ 소문자~ 하시오: )
////	아스키 코드 0번 null문자
////	문자열의 끝을 알리는 