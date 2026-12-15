//#include "card.h"
//#include <iostream>
//using namespace std;
//
//int main()
//{
//	int input, number;
//	char shape[20];
//
//	Card card;
//
//	while (1)
//	{
//		input = 0;
//
//		cout << "=========================================" << endl;
//		cout << "1. 카드 무늬 입력" << endl;
//		cout << "2. 카드 번호 입력" << endl;
//		cout << "3. 카드 정보 출력" << endl;
//		cout << "4. 종료" << endl;
//		cout << "=========================================" << endl;
//		cout << "원하는 메뉴 선택하시오: ";
//		cin >> input;
//
//		switch (input)
//		{
//		case 1:
//			cout << "카드 모양을 입력하세요: ";
//			cin >> shape;
//			card.setShape(shape);
//			break;
//
//		case 2:
//			cout << "카드 번호를 입력하세요: ";
//			cin >> number;
//			card.setNumber(number);
//			break;
//
//		case 3:
//			cout << "카드정보: ";
//			card.printCard();
//			break;
//
//		case 4:
//			cout << "종료합니다" << endl;
//			return 0;
//
//		default:
//			cout << "잘못된 입력입니다" << endl;
//		}
//	}
//}