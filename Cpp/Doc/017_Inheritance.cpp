//// 상속
//
//#include <iostream>
//#include <cstring>
//
//using namespace std;
//
//class MyCar
//{
//public:
//	int dorNum;
//	char color[30];
//
//public:
//	MyCar() : MyCar(2, "black")
//	{
//	}
//
//	MyCar(int num, const char* str)
//	{
//		dorNum = num;
//		strcpy(color, str);
//	};
//
//	void showCarInfo()
//	{
//		cout << "문 개수: " << dorNum << ", 자동차 색깔: " << color << endl;
//	}
//};
//
//class MySunRoofCar : public MyCar
//{
//private:
//	bool bSunRoof;
//
//public:
//	MySunRoofCar(int num, const char* str, bool sunRoof) : MyCar(num, str)
//	{
//		bSunRoof = sunRoof;
//	}
//
//	bool isSunRoof()
//	{
//		return bSunRoof;
//	}
//
//	void showCarInfo()
//	{
//		if (bSunRoof) cout << "썬루프, ";
//		MyCar::showCarInfo();
//	}
//};
//
//int main()
//{
//	MyCar car1(4, "white");
//	car1.showCarInfo();
//
//	MyCar car2(2, "red");
//	car2.showCarInfo();
//
//	//MySunRoofCar car3;
//	MySunRoofCar car3(4, "black", true);
//	car3.showCarInfo();
//	cout << car3.isSunRoof();
//}