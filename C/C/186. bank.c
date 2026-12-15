////	15. 은행에 설치되어 있는 ATM장치를 프로그램으로 구현해보자. 프로그램이 시작하고 첫 잔고는 0으로 설정하시오.
////	(1) 입금함수 -> deposit(), 입금된 잔고를 출력하시오.
////	(반환형이 있고 매개변수가 있는 함수)
////	(2) 출금함수-> withdraw(), 잔고가 부족할때는 부족하다는 메시지를 출력하시오.
////	(반환형이 있고 매개변수가 있는 함수)
////	(3) 1. 잔액, 2. 입금, 3. 출금, 4. 종료를 선택하는 코드는 choice_num()함수로 만들어
////	 입금함수(deposit())와 출금함수(withdraw())를 호출하도록 하시오.(반환형도 없고 매개변수가 없는 함수)
////	(4) main() 함수에서 choice_num()을 호출하도록 하시오.
//
//#include <stdio.h>
//
//int deposit(int sum)
//{
//	int cash;
//	printf("입금 금액을 입력하시오: ");
//	scanf("%d", &cash);
//	if (cash > 0)
//	{
//		sum += cash;
//		return sum;
//	}
//	else
//	{
//		printf("잘못된 입금 금액입니다.\n");
//		return sum;
//	}
//}
//
//int withdraw(int sum)
//{
//	int cash;
//	printf("출금 금액을 입력하시오: ");
//	scanf("%d", &cash);
//	if (cash > sum)
//	{
//		printf("잔고가 부족합니다.\n");
//		return sum;
//	}
//	else
//	{
//		sum -= cash;
//		return sum;
//	}
//}
//
//void choice_num(void)
//{
//	int sum = 0;
//
//	while (1)
//	{
//		int n;
//
//		printf("<1> 잔액\n");
//		printf("<2> 입금\n");
//		printf("<3> 출금\n");
//		printf("<4> 종료\n");
//		printf("메뉴를 선택하시오: ");
//		scanf("%d", &n);
//		
//		if (n == 1)
//			printf("잔고는 %d원입니다.\n", sum);
//
//		else if (n == 2)
//		{
//			sum = deposit(sum);
//			printf("잔고는 %d원입니다.\n", sum);
//		}
//
//		else if (n == 3)
//		{
//			sum = withdraw(sum);
//			printf("잔고는 %d원입니다.\n", sum);
//		}
//		else if (n == 4)
//		{
//			printf("종료합니다.\n");
//			break;
//		}
//		else
//			printf("잘못된 입력입니다.\n");
//	}
//}
//
//int main()
//{
//	choice_num();
//}