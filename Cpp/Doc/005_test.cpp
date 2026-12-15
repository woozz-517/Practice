//#include <iostream>
//#include <string.h>
//using namespace std;
//
//void func1()
//{
//	int* ptr = new int[10];
//
//	for (int i = 0; i < 10; i++)
//	{
//		*(ptr + i) = i + 1;
//	}
//
//	for (int i = 0; i < 10; i++)
//	{
//		cout << *(ptr + i) << " ";
//	}
//
//	delete[] ptr;
//}
//
//void func2()
//{
//	char* ptr = new char[32];
//
//	cout << "이름 입력: ";
//	cin >> ptr;
//
//	cout << ptr;
//
//	delete[] ptr;
//}
//
//void func3()
//{
//	int len;
//
//	cout << "배열의 길이 입력: ";
//	cin >> len;
//
//	int* ptr = new int[len];
//
//	for (int i = 0; i < len; i++)
//	{
//		*(ptr + i) = (i + 1) * 2;
//	}
//
//	for (int i = 0; i < len; i++)
//	{
//		cout << *(ptr + i) << " ";
//	}
//
//	delete[] ptr;
//}
//
//typedef struct {
//	char name[32];
//	char phone[64];
//	int age;
//} People;
//
//void func4()
//{
//	People* people = new People;
//
//	strcpy(people->name, "홍길동");
//	strcpy(people->phone, "010-0000-0001");
//	people->age = 26;
//
//	cout << people->name << endl;
//	cout << people->phone << endl;
//	cout << people->age << endl;
//
//	delete people;
//}
//
//char* MakeArray(int len)
//{
//	char* ptr = new char[len];
//	return ptr;
//}
//
//void func5()
//{
//	int len;
//	char* ptr;
//
//	cout << "문자열 길이 입력: ";
//	cin >> len;
//
//	ptr = MakeArray(len);
//
//	delete[] ptr;
//}
//
//void func6()
//{
//	int len;
//
//	cout << "문자열 길이 입력: ";
//	cin >> len;
//
//	char* ptr = MakeArray(len);
//
//	cout << "문자열 입력: ";
//	cin >> ptr;
//
//	cout << ptr;
//
//	delete[] ptr;
//}
//
//int main()
//{
//	func6();
//}