//#include <iostream>
//using namespace std;
//
//// 014_default_value
//// 디폴트 밸류를 함수의 오버로딩으로 표현(실행결과가 같음)
//
//int BoxVolume(int length, int width, int height)
//{
//	return length * width * height;
//}
//
//int BoxVolume(int length, int width)
//{
//	int height = 1;
//	return length * width * height;
//}
//
//int BoxVolume(int length)
//{
//	int width = 1;
//	int height = 1;
//
//	return length * width * height;
//}
//
//int main()
//{
//	cout << "[3, 3, 3]: " << BoxVolume(3, 3, 3) << endl;
//	cout << "[5, 5, D]: " << BoxVolume(5, 5) << endl;
//	cout << "[7, D, D]: " << BoxVolume(7) << endl;
//	//cout << "[D, D, D]: " << BoxVolume() << endl;		//에러
//}