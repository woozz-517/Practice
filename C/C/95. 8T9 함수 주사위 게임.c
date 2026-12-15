////	8장 Test9 주사위 게임 함수 활용

//#include <stdio.h>
//#include <time.h>
//#include <stdlib.h>
//
//int roll_dice()
//{
//	return (rand() % 6) + 1;
//}
//
//void roll_result(int user, int computer)
//{
//	if (user > computer)
//	{
//		printf("승리");
//	}
//	else if (user < computer)
//	{
//		printf("패배");
//	}
//	else
//		printf("무승부");
//}
//
//int main()
//	{
//		int x, user, computer;
//		char error;
//		user = 0;
//		computer = 0;
//
//		srand((unsigned)time(NULL));
//
//		printf("주사위를 굴리려면 '0' 을 입력하시오.\n");
//		scanf("%d", &x);
//		scanf("%c", &error);
//
//		while (x)
//		{
//			printf("'0' 을 입력해야 실행됩니다. 다시 입력하세요\n");
//			scanf("%d", &x);
//			scanf("%c", &t);
//		}
//
//		if (x == 0)
//		{
//			for (x = 1; x <= 3; x++)
//			{
//				int u = roll_dice();
//				int c = roll_dice();
//				user += u;
//				computer += c;
//
//				printf("유저 %d번 : %d\t컴퓨터 %d번 : %d\n", x, u, x, c);
//
//			}
//			printf("합산결과\n유저 : %d\t컴퓨터 : %d\n", user, computer);
//			roll_result(user, computer);
//		}
//	}