#include <iostream>
#include <vector>
#include <algorithm>
#include <cstring>
#include <set>
#include <map>

using namespace std;

// set : 중복된 값이 저장 안된다
void ch5_stl_set_1()
{
	set<int> s;

	s.insert(10);
	s.insert(20);
	s.insert(3);
	// 중복된 값 자동으로 제거 위에 부터
	s.insert(10);
	s.insert(20);

	set<int>::iterator itr = s.begin();
	while (itr != s.end())
	{
		cout << *itr++ << endl;
	}
}

// set 응용 로또 번호 생성기
void ch5_stl_set_2()
{
	set<int> s;
	int random;

	srand(time(0));
	while (s.size() < 5)
	{
		// 1부터 44까지 랜덤값
		random = rand() % 45 + 1;
		s.insert(random);
	}

	set<int>::iterator itr = s.begin();
	while (itr != s.end())
	{
		cout << *itr++ << "\t";
	}
	cout << endl;
}

// map : 키와 밸류로 저장
void ch5_strl_map()
{
	map<string, string> m;
	m.insert({ "사과", "apple" });
	m.insert({ "자동차", "car" });
	m.insert({ "하늘", "sky" });

	// 이터레이터 활용 키로 밸류 찾기
	map<string, string> ::iterator itr = m.find("사과");
	if (itr != m.end())
	{
		// first -> 키
		// second -> 밸류
		cout << itr->second << endl; // apple
	}

	// find 활용 키로 밸류 찾기
	/*if (m.find("사과") != m.end())
	{
		cout << m.at("사과") << endl;
	}*/
}

int main()
{
	ch5_stl_set_2();
}