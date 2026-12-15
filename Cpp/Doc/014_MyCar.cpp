#include <iostream>
#include <cstring>
using namespace std;

class MyCar
{
private:
	char color[30];			// 차의 색깔
	int dorNum;				// 문의 개수

public:
	// 매개변수 없는 생성자
	//MyCar() {
	//	dorNum = 2;
	//	strcpy(color, "silver");
	//}

	// 이니셜라이저를 이용해 매개변수 없는 생성자 생성
	MyCar() : MyCar(2, "silver") {

	}

	// 매개변수 있는 생성자
	MyCar(int dorNum, const char* color) {
		this->dorNum = dorNum;
		strcpy(this->color, color);
	}

	void showCarInfo()
	{
		cout << "문 개수: " << dorNum << ", 자동차 색깔: " << color << endl;
	}

	void setDorNum(int dornum) { dorNum = dornum; }
	int getDorNum() { return dorNum; }
	void setColor(const char* color) { strcpy(this->color, color); }
	char* getColor() { return color; }
};

int main()
{
	MyCar bmw, porsche;

	//bmw.dorNum = 4;
	//strcpy(bmw.color, "white");
	bmw.setDorNum(4);
	bmw.setColor("white");
	cout << "문 개수: " << bmw.getDorNum() << ", 자동차 색깔: " << bmw.getColor() << endl;

	//porsche.dorNum = 3;
	//strcpy(porsche.color, "redred");
	porsche.setDorNum(3);
	porsche.setColor("red");
	cout << "문 개수: " << porsche.getDorNum() << ", 자동차 색깔: " << porsche.getColor() << endl;

	//bmw.showCarInfo();
	//porsche.showCarInfo();
}