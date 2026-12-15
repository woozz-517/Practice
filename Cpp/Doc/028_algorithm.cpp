#include <iostream>
#include <vector>
#include <algorithm>
#include <cstring>

using namespace std;

int main()
{
	vector<char> vec;
	vec.push_back('e');
	vec.push_back('b');
	vec.push_back('a');
	vec.push_back('d');
	vec.push_back('c');

	vector<char> ::iterator it;

	for (it = vec.begin(); it != vec.end(); ++it)
		cout << *it;

	sort(vec.begin(), vec.end());

	cout << "\nvector Á¤·Ä ÈÄ\n";

	for (it = vec.begin(); it != vec.end(); ++it)
		cout << *it;
}
