//#include <iostream>
//using namespace std;
//
//void func1()
//{
//	int num1, num2;
//
//	cout << "정수입력 : ";
//	cin >> num1;
//
//	cout << "정수입력 : ";
//	cin >> num2;
//
//	int sum=0;
//	if (num1 < num2)
//	{
//		for (int i = num1 + 1; i < num2; i++)
//		{
//			sum += i;
//		}
//		cout << "두 수 사이의 합: " << sum;
//	}
//
//	if (num1 > num2)
//	{
//		for (int i = num2 + 1; i < num1; i++)
//		{
//			sum += i;
//		}
//		cout << "두 수 사이의 합: " << sum;
//	}
//
//	if (num1 == num2)
//	{
//		cout << "두 수 사이의 합: " << sum;
//	}
//}
//
//void func2()
//{
//	char name[10];
//	char phone[20];
//
//	cout << "이름 입력 : ";
//	cin >> name;
//
//	cout << "전화번호 입력 : ";
//	cin >> phone;
//
//	cout << "이름: " << name << ", 전화번호: " << phone;
//}
//
//void func3()
//{
//	int num1, num2;
//	int result;
//
//	cout << "첫 번째 숫자 입력: ";
//	cin >> num1;
//
//	cout << "두 번째 숫자 입력: ";
//	cin >> num2;
//
//	cout << "연산결과" << endl << endl;
//	result = num1 + num2;
//
//	cout << num1 << " + " << num2 << " = " << result << endl;
//}
//
//void func4()
//{
//	int num;
//
//	cout << "2 부터 9 사이의 숫자 입력: ";
//	cin >> num;
//
//	while (num > 9 || num < 2)
//	{
//		cout << "다시 입력하세요";
//		cin >> num;
//	}
//
//	cout << "구구단 " << num << "단 출력" << endl;
//	for (int i = 1; i <= 9; i++)
//	{
//		cout << num << " * " << i << " = " << num * i << endl;
//	}
//}
//
//int main()
//{
//	func1();
//}