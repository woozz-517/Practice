#include <iostream>
#include <cstring>
using namespace std;

class Card
{
private:
	char Shape[30];		// 카드에 적힌 모양
	int number;			// 카드에 적힌 숫자

public:
	void printCard() { cout << Shape << ", " << number << endl; }

	// 프라이빗 멤버 변수를 입출력하는 메서드
	void setNumber(int num) { number = num; }
	int getNumber() { return number; }
	void setShape(const char* shape) { strcpy(this->Shape, shape); }
	char* getShape() { return Shape; }
};

int main()
{
	Card c1, c2, c3;

	//strcpy(c1.Shape, "diamond");
	//c1.number = 7;
	c1.setShape("diamond");
	c1.setNumber(7);
	cout << c1.getShape() << ", " << c1.getNumber() << endl;

	//strcpy(c2.Shape, "heart");
	//c2.number = 3;
	c2.setShape("heart");
	c2.setNumber(3);
	cout << c2.getShape() << ", " << c2.getNumber() << endl;

	//strcpy(c3.Shape, "clover");
	//c3.number = 11;
	c3.setShape("clover");
	c3.setNumber(11);
	cout << c3.getShape() << ", " << c3.getNumber() << endl;

	//c1.printCard();
	//c2.printCard();
	//c3.printCard();
}