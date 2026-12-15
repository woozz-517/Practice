//#include <iostream>
//#include <cstring>
//using namespace std;
//
//class SimpleClass
//{
//public:
//	int num1;
//	int num2;
//
//	SimpleClass()
//	{
//		num1 = 0;
//		num2 = 0;
//	}
//
//	SimpleClass(int n)
//	{
//		num1 = n;
//		num2 = 0;
//	}
//
//	SimpleClass(int n1, int n2)
//	{
//		num1 = n1;
//		num2 = n2;
//	}
//
//	void ShowData() const
//	{
//		cout << num1 << ' ' << num2 << endl;
//	}
//};
//
//
//
//int main()
//{
//	SimpleClass sc1;
//	sc1.ShowData();
//
//	SimpleClass sc2(100);
//	sc2.ShowData();
//
//	SimpleClass sc3(100, 3);
//	sc3.ShowData();
//
//	SimpleClass sc4();
//	sc3.ShowData();
//
//	SimpleClass* ptr1 = new SimpleClass;
//	ptr1->ShowData();
//
//	SimpleClass* ptr2 = new SimpleClass();
//	ptr2->ShowData();
//
//	SimpleClass* ptr3 = new SimpleClass(3);
//	ptr3->ShowData();
//
//	SimpleClass* ptr4 = new SimpleClass(4, 5);
//	ptr4->ShowData();
//
//	delete ptr1; SimpleClass* ptr1 = new SimpleClass;
//	ptr4->ShowData();
//
//	delete ptr1;
//	delete ptr2;
//	delete ptr3;
//	delete ptr4;
//}