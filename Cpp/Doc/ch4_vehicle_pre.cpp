//#include <iostream>
//#include <cstring>
//
//using namespace std;
//
//// 클래스명 : Vehicle
//// 멤버변수 : 상표명을 저장할 수 있는 길이가 50인 char 배열(private)
//// 생성자 : 상표명을 초기화
//// 멤버함수 : start()순수가상함수
////            stop() 운행을 멈춥니다 라는 문장을 콘솔에 출력
//class Vehicle {
//private:
//	char product[50];
//
//public:
//	Vehicle(const char* product)
//	{
//		strcpy(this->product, product);
//	}
//
//	virtual void start() = 0;
//
//	void stop()
//	{
//		cout << "운행을 멈춥니다" << endl;
//	}
//};
//
//// 클래스명 : Car
//// 조상클래스 : Vehicle
//// 멤버변수 : 모델명을 저장할 수 있는 길이가 50인 char 배열(private)
//// 생성자 : 상표명과 모델명을 초기화
//// 멤버함수 : start() - " 운행을 시작합니다"라는 문장과 모델명을 출력
//class Car : public Vehicle {
//private:
//	char model[50];
//
//public:
//	Car(const char* product, const char* model) : Vehicle(product)
//	{
//		strcpy(this->model, model);
//	}
//
//	virtual void start()
//	{
//		cout << "모델명: " << model << " 운행을 시작합니다" << endl;
//	}
//};
//
//
//// 클래스명 : Bike
//// 조상클래스 : Vehicle
//// 멤버변수 : 자전거에 알림벨이 있는지 확인 할 수 있는 bool 변수(private)
//// 생성자 : 상표명과 알림벨 여부를을 초기화
//// 멤버함수 : start() - " 자전거 운행을 시작합니다" 출력
////            ringBell() - 알림벨이 있으면 "따르릉 따르릉" 출력, 없으면 "벨이 없습니다" 출력
//class Bike : public Vehicle {
//private:
//	bool alarm = '\0';
//
//public:
//	Bike(const char* product, bool alarm) : Vehicle(product), alarm(alarm)
//	{
//	}
//
//	virtual void start()
//	{
//		cout << "자전거 운행을 시작합니다" << endl;
//	}
//
//	void ringBell()
//	{
//		if (alarm)
//		{
//			cout << "따르릉 따르릉" << endl;
//		}
//		else
//		{
//			cout << "벨이 없습니다" << endl;
//		}
//	}
//};
//
////테스트 코드를 만드세요
//int main() {
//	//Car car("Toyota", "Camry");
//	//Bike bike("Schwinn", true);
//
//	//car.start();
//	//car.stop();
//
//	//bike.start();
//	//bike.stop();
//	//bike.ringBell();
//
//	Car* car = new Car("BMW", "m340i");
//	car->start();
//	car->stop();
//
//	cout << endl;
//
//	Bike* bike = new Bike("moble", true);
//	bike->start();
//	bike->stop();
//	bike->ringBell();
//
//	delete car;
//	delete bike;
//
//	return 0;
//}
