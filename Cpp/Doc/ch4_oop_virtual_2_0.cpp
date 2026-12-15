//#include<iostream>
//
//using namespace std;
//
//class Student {
//protected :
//	char name[30];
//	int id;
//
//public:
//	Student(const char* name, int id):id(id) {
//		strcpy(this->name, name);
//	}
//
//	void show_info() {
//		cout << name << ", " << id << endl;
//	}
//
//};
//
//class Student_Java : Student{
//public:
//	Student_Java(const char* name, int id) : Student(name, id) {
//
//	}
//
//	void show_info() {
//		cout << name << ", " << id << " : 자바기반 프로그래밍 수업" << endl;
//	}
//
//};
//
//class Student_C : Student {
//
//public : 
//	Student_C(const char* name, int id) : Student(name, id) {
//
//	}
//
//	void show_info() {
//		cout << name << ", " << id << " : C/C++ 프로그래밍 수업" << endl;
//	}
//
//};
//
//int main() {
//
//	Student_C* pS = new Student_C("제니퍼", 1);
//	pS->show_info();
//
//	Student_Java* pS2 = new Student_Java("제니퍼", 1);
//	pS2->show_info();
//
//
//	Student * pS3 = (Student*) new Student_C("제니퍼", 1);
//	pS3->show_info();
//
//	Student* pS4 = (Student*) new Student_Java("제니퍼", 1);
//	pS4->show_info();
//
//}
