//#include <iostream>
//#include <vector>
//
//using namespace std;
//
//class Point {
//	int x;
//	int y;
//};
//
//// 다양한 벡터를 생성
//void func_5_stl_0()
//{
//	vector<int> v1;
//	vector<int> v2(5);
//	vector<int> v3(5, 2);
//	vector<int> v4(v3);
//	
//	size_t size = v1.size();
//	size = v2.size();
//
//	vector<double> vd1;
//	vector<double> vd2(10, 0.1);
//
//	vector<Point> vc;
//}
//
//// 벡터를 이용해서 1부터 10까지 저장하세요
//// 벡터에 저장된 모든 값을 출력하세요. ar(int) 사용
//void func_5_vector_1()
//{
//	vector<int> vc;
//
//	for (int i = 0; i < 10; i++)
//	{
//		vc.push_back(i + 1);
//	}
//
//	for (int i = 0; i < vc.size(); i++)
//	{
//		cout << vc.at(i) << ", ";
//		//cout << vc[i] << ", ";
//	}
//}
//
//// iterator를 사용해
//// 1부터 10까지 저장한 벡터의 모든 값을 출력하세요
//void func_5_itr_1()
//{
//	vector<int> vc;
//
//	for (int i = 0; i < 10; i++)
//		vc.push_back(i + 1);
//
//	vector<int> ::iterator itr;
//	itr = vc.begin();
//
//	while (itr != vc.end())
//	{
//		cout << *itr << " ";
//		++itr;
//	}
//}
//
//void func_5_vector_2()
//{
//	vector<int> vc;
//
//	int size = vc.size();
//	cout << "벡터 크기: " << size << endl;
//
//	for (int i = 0; i < 10; i++)
//	{
//		vc.push_back(i + 1);
//	}
//
//	size = vc.size();
//	cout << "벡터 크기: (10개의 원소 추가 후) " << size << endl;
//
//	for (int i = 0; i < vc.size(); i++)
//	{
//		cout << vc.at(i) << ", ";
//		//cout << vc[i] << ", ";
//	}
//	cout << endl;
//
//	vc.pop_back();
//	size = vc.size();
//	cout << "벡터 크기: (pop_back 후) " << size << endl;
//
//	vc.clear();
//	size = vc.size();
//	cout << "벡터 크기: (clear 후) " << size << endl;
//}
//
//void func_5_alg2()
//{
//	string name;
//	string search;
//	vector <string> v;
//	vector <string> ::iterator it;
//
//	// 사용자로부터 이름 입력받아 저장
//	for (int i = 0; i < 5; i++)
//	{
//		cout << "이름 : ";
//		cin >> name;
//		v.push_back(name);
//	}
//	cout << endl;
//
//	// 출력
//	cout << "\n입력한 데이터를 출력합니다" << endl;
//	for (it = v.begin(); it != v.end(); it++)
//	{
//		cout << *it << " ";
//	}
//	cout << endl;
//}
//
//int main()
//{
//	func_5_alg2();
//}