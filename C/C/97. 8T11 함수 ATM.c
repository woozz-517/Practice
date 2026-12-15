////	8장 Test11 은행 ATM 장치 프로그램 함수 활용
//
//#include <stdio.h>
//
//void choice_num()
//{
//	int choice, money;
//	int total_money = 0;
//	char error;
//	do
//	{
//		printf("<1> 잔액 \n<2> 입금 \n<3> 출금 \n<4> 종료 \n메뉴를 선택하시오: ");
//		scanf("%d", &choice);
//		scanf("%c", &error);
//		switch (choice)
//		{
//		case 1:
//			printf("잔고는 %d원입니다.\n", total_money);
//			break;
//		case 2:
//			printf("입금 금액을 입력하시오: ");
//			scanf("%d", &money);
//			total_money = deposit(total_money, money);
//			printf("잔고는 %d원입니다.\n", total_money);
//			break;
//		case 3:
//			printf("출금 금액을 입력하시오: ");
//			scanf("%d", &money);
//			total_money = withdraw(total_money, money);
//			printf("잔고는 %d원입니다.\n", total_money);
//			break;
//		case 4:
//			printf("감사합니다.\n");
//			break;
//		default:
//			printf("잘못 입력하셨습니다. \n");
//			break;
//		}
//	} while (choice != 4);
//}
//
//int deposit(int total_money, int deposit_money)
//{
//	return total_money + deposit_money;
//}
//
//int withdraw(int total_money, int withdraw_money)
//{
//	if (total_money < withdraw_money)
//	{
//		printf("잔고가 부족합니다.\n");
//		return total_money;
//	}
//	else
//	{
//		return total_money - withdraw_money;
//	}
//}
//
//int main()
//{
//	printf("********** Welcome to Express ATM **********\n");
//	choice_num();
//}