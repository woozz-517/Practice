#include "card.h"
#include <iostream>
#include <cstring>
using namespace std;

Card::Card() : Card("no shape", 0) {

}

Card::Card(const char* shape, int number) : number(number)
{
	int len = strlen(shape) + 1;
	this->shape = new char[len];

	strcpy(this->shape, shape);
}

Card::~Card() {

}

void Card::printCard()
{
	cout << shape << ", " << number << endl;
}

void Card::setNumber(int number)
{
	this->number = number;
}

int Card::getNumber()
{
	return number;
}

void Card::setShape(const char* shape)
{
	strcpy(this->shape, shape);
}

 char* Card::getShape()
{
	 return shape;
}