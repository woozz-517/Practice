#include "card.h"
#include <iostream>
#include <cstring>
#include <cstdlib>
#include <ctime>
using namespace std;

int main()
{
	Card spadeCard[13];
	Card diamondCard[13];
	Card heartCard[13];
	Card cloverCard[13];

	char input;
	int cnt;

	for (int i = 0; i < 13; i++)
	{
		spadeCard[i].setShape("spade");
		spadeCard[i].setNumber(i + 1);
		diamondCard[i].setShape("diamond");
		diamondCard[i].setNumber(i + 1);
		heartCard[i].setShape("heart");
		heartCard[i].setNumber(i + 1);
		cloverCard[i].setShape("clover");
		cloverCard[i].setNumber(i + 1);
	}

	while (1)
	{
		input = '\0';
		cnt = 0;

		cout << "=========================================" << endl;
		cout << "1. 모든 카드를 보여줍니다" << endl;
		cout << "2. 카드를 섞습니다" << endl;
		cout << "3. 한 장의 카드를 선택합니다" << endl;
		cout << "4. 랜덤하게 한 장의 카드를 선택합니다" << endl;
		cout << "종료를 원하시면 q 또는 Q를 누르세요" << endl;
		cout << "=========================================" << endl;
		cout << "원하는 메뉴를 선택하세요: ";
		cin >> input;

		switch (input)
		{
		case '1':
			for (int j = 0; j < 13; j++)
			{
				cnt++;
				cout << cnt << "번 카드: ";
				spadeCard[j].printCard();
			}
			for (int j = 0; j < 13; j++)
			{
				cnt++;
				cout << cnt << "번 카드: ";
				diamondCard[j].printCard();
			}
			for (int j = 0; j < 13; j++)
			{
				cnt++;
				cout << cnt << "번 카드: ";
				heartCard[j].printCard();
			}
			for (int j = 0; j < 13; j++)
			{
				cnt++;
				cout << cnt << "번 카드: ";
				cloverCard[j].printCard();
			}
			break;

		case '2':
			srand((unsigned int)time(NULL));

			int randomNum = rand() % 52;
			
			break;
		}
	}
}