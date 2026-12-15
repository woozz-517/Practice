////	6장 Test1 가위바위보 if 활용
//
//#include <stdio.h>
//#include <stdlib.h>
//#include <time.h>
//
//int main()
//{
//	int com = 0;
//	int user = 0;
//
//	srand(time(NULL));
//	com = (rand() % 3) + 1;
//	printf("가위 바위 보\n");
//	scanf("%d", &user);
//
//	if (com == 1)
//		printf("컴퓨터: 가위\n");
//	else if (com == 2)
//		printf("컴퓨터: 바위\n");
//	else if (com == 3)
//		printf("컴퓨터: 보\n");
//	else
//		printf("컴퓨터: 오류\n");
//
//	if (user == 1)
//		printf("유저: 가위\n");
//	else if (user == 2)
//		printf("유저: 바위\n");
//	else if (user == 3)
//		printf("유저: 보\n");
//	else
//		printf("유저: 잘못 입력\n");
//
//	if (com == 1 && user == 2)
//		printf("승리\n");
//	else if ((com == 1 && user == 3))
//		printf("패배\n");
//	if (com == 2 && user == 3)
//		printf("승리\n");
//	else if ((com == 2 && user == 1))
//		printf("패배\n");
//	if (com == 3 && user == 1)
//		printf("승리\n");
//	else if ((com == 3 && user == 2))
//		printf("패배\n");
//	else
//		printf("무승부\n");
//
//	return 0;
//
//}