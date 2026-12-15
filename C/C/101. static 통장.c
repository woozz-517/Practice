//////	통장 만들기 정적변수 static 활용
//
//#include <stdio.h>
//
//// amount가 양수이면 입금이고 음수이면 출금으로 생각한다.
//void save(int amount)
//{
//	static long balance = 0;
//
//	if (amount >= 0)
//		printf("%d\t\t", amount);
//	else
//		printf("\t%d\t", -amount);
//
//	balance += amount;			// 입금 및 출금
//
//	if (balance < 0)
//	{
//		printf("잔고가 부족합니다.\n");
//		balance -= amount;		// 출금 취소 balance += amount; 무효화
//	}
//	else
//	printf("%d\n", balance);
//}
//
//int main()
//{
//	int amount;
//
//	printf("=============================\n");
//	printf("입금\t출금\t잔고\n");
//	printf("=============================\n");
//
//	while (1)
//	{
//		scanf("%d", &amount);
//		if (amount == 0)
//		{
//			printf("종료합니다.\n");
//			printf("=============================\n");
//			break;
//		}
//		else
//		{
//			save(amount);
//			printf("=============================\n");
//		}
//	}
//
//}