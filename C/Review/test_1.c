//#include <stdio.h>
//
//int balance = 0;
//
//int deposit(money_d)
//{
//	balance += money_d;
//	return balance;
//}
//
//int withdraw(money_w)
//{
//	if (balance < money_w)
//	{
//		printf("잔고가 부족합니다.\n");
//	}
//	else
//	{
//		balance -= money_w;
//		return balance;
//	}
//}
//
//void choice_num()
//{
//	int select_menu = 0;
//	int money = 0;
//	while (1)
//	{
//		printf("<1> 잔액\n");
//		printf("<2> 입금\n");
//		printf("<3> 출금\n");
//		printf("<4> 종료\n");
//		printf("메뉴를 선택하시오: ");
//		scanf("%d", &select_menu);
//
//		if (select_menu == 1)
//		{
//			printf("잔고는 %d원 입니다.\n", balance);
//		}
//		else if (select_menu == 2)
//		{
//			printf("입금 금액을 입력하시오: ");
//			scanf("%d", &money);
//			printf("잔고는 %d원입니다.\n", deposit(money));
//		}
//		else if (select_menu == 3)
//		{
//			printf("출금 금액을 입력하시오: ");
//			scanf("%d", &money);
//			printf("잔고는 %d원입니다.\n", withdraw(money));
//		}
//		else if (select_menu == 4)
//		{
//			printf("종료되었습니다.\n");
//			break;
//		}
//		else
//		{
//			printf("잘못된 입력입니다.\n");
//		}
//	}
//}
//
//int main()
//{
//	choice_num();
//}