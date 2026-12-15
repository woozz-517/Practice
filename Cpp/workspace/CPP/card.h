#pragma once

class Card
{
private:
	char* shape;		// 카드에 적힌 모양
	int number;			// 카드에 적힌 숫자

public:
	Card();
	Card(const char*, int);

	void printCard();
	void setNumber(int);
	int getNumber();
	void setShape(const char*);
	char* getShape();
};