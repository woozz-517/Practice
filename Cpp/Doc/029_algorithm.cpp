//#include <iostream>
//#include <vector>
//#include <algorithm>
//#include <cstring>
//
//using namespace std;
//
//// 배열 정렬
//void func_5_alg_arr()
//{
//	char arr[5] = { 'd', 'c', 'b', 'a', 'e' };
//
//	sort(arr, arr + 5);
//
//	for (int i = 0; i < 5; i++)
//	{
//		cout << arr[i];
//	}
//}
//
//// 문자열 클래스 string을 저장하는 벡터를 생성
//// 사용자로부터 5개의 이름을 입력받아 저장
//// 사용자로부터 삭제할 이름을 입력받아 삭제
//void func_5_alg_2()
//{
//	string name;
//	string search;
//	vector<string> v;
//	vector<string>::iterator it;
//
//	// 사용자로부터 이름 입력받아 저장
//	for (int i = 0; i < 5; i++)
//	{
//		cout << "이름: ";
//		cin >> name;
//		v.push_back(name);
//	}
//	cout << endl;
//
//	// 특정 요소의 삭제
//	cout << "삭제할 이름을 입력하세요: ";
//	cin >> search;
//
//	it = find(v.begin(), v.end(), search);
//	it = v.erase(it);
//
//	// 출력
//	cout << "\n삭제 후 벡터에 남은 데이터" << endl;
//	for (it = v.begin(); it != v.end(); ++it)
//	{
//		cout << *it << " ";
//	}
//	cout << endl;
//}
//
//int main()
//{
//	func_5_alg_2();
//}