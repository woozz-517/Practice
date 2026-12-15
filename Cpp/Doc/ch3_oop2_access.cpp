#include<iostream>

using namespace std;

class Base {
private:
	int num1 = 1;
protected:
	int num2 = 2;
public:
	int num3 = 3;
	void showData() {
		cout << num1 << ", " << num2 << ", " << num3;
	}
};

//class Derived : public Base
//{
//public:
//	void showBaseMember() {
//		//cout << num1 << ", ";		// num1이 private라 자식에서도 접근 불가능
//		cout << num2 << ", ";
//		cout << num3 << ", ";
//	}
//};

class Derived : protected Base
{
public:
	void showBaseMember() {
		//cout << num1 << ", ";
		cout << num2 << ", ";
		cout << num3 << ", ";
	}
};

int main() {

	Derived d;
	d.showBaseMember();
	
	//cout << d.num1;				// num1이 private 이라서 외부에서도 접근 불가능
	//cout << d.num2;				// num2이 protected 라서 외부에서 접근 불가능(상속 관계만 접근 가능)
	//cout << d.num3;				// num1이 public 이라서 아무곳에서나 접근 가능

	//cout << d.num3; // 상속을 protected로 하게 되면 public이였던 멤버 변수도 protected로 바뀜
					  // 상속 관계에서만 사용할 수 있게됨
}