//// 순수 가상함수 == 추상메서드
//#include <iostream>
//#include <cstring>
//
//using namespace std;
//
//class Student {
//protected :
//	char name[30];
//	int id;
//
//public:
//	Student(const char* name, int id) : id(id)
//	{
//		strcpy(this->name, name);
//	}
//
//	virtual void show_info() = 0;
//};
//
//class Student_Java : Student {
//public:
//	Student_Java(const char* name, int id) : Student(name, id)
//	{
//	}
//
//	void show_info()
//	{
//		cout << name << ", " << id << " : 자바기반 수업" << endl;
//	}
//};
//
//class Student_C : Student {
//public:
//	Student_C(const char* name, int id) : Student(name, id)
//	{
//	}
//
//	void show_info()
//	{
//		cout << name << ", " << id << " : C/C++ 수업" << endl;
//	}
//};
//
//int main()
//{
//	Student* pS1 = (Student*) new Student_C("우지훈", 1);
//	pS1->show_info();
//
//	Student* pS2 = (Student*) new Student_Java("우지훈", 1);
//	pS2->show_info();
//}