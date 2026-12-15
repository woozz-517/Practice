////	산술 계산기 조건문 switch 활용
//
//#include <stdio.h>
//
//int main(void)
//{
//	char op;
//		int x, y;
//	
//		printf("수식을 입력하시오: \n");
//		printf("(예: 2+5) \n");
//		printf(">>\n");
//		scanf("%d %c %d", &x, &op, &y);
//
//		switch (op)			// case 조건에 맞는 값 (제어식)
//		{
//		case'+':
//			printf("%d %c %d = %d\n", x, op, y, x + y);
//			break;
//		case'-':
//			printf("%d %c %d = %d\n", x, op, y, x - y);
//			break;
//		case'*':
//			printf("%d %c %d = %d\n", x, op, y, x * y);
//			break;
//		case'/':
//			printf("%d %c %d = %d\n", x, op, y, x / y);
//			break;
//		case'%':
//			printf("%d %c %d = %d\n", x, op, y, x % y);
//			break;
//		default:
//			printf("지원되지 않는 연산자입니다. \n");
//		}
//
//		return 0;
//
//}
//
////	switch 에서는 "무조건" 중괄호
////	case 정수와 문자만 콜론( : )	-> C언어에서만
////	(예, case 'a': )
////	변수, 변수가 들어간 수식, 실수, 문자열 사용 불가
// 
////	break == 탈출
////	break가 생략되면 잘못된 결과값이 출력될 수 있다
////		의도적으로 생략하는 경우도 있음 (예, 두 서너개)
// 
////	defalut : 입력한 값이 case 외에 모든것
//
////	else if문과 똑같이 쓸 수 있다 (동작도 같음) -> 하드웨어 제어쪽에서는 주로 case 사용
//
////	go to문 : 아무 조건 없이 "label"로 이동 -> 컴파일러에게 부담이 많이 가서 잘 사용하지 않음