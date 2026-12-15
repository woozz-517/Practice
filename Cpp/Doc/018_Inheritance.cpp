//#include <iostream>
//#include <cstring>
//
//using namespace std;
//
//class Member 
//{
//private:
//	char name[30];				// 이름
//	char phone[30];				// 연락처
//	int MontlyFee = 0;;			// 월회비
//	int id = 0;					// 아이디
//
//public:
//	Member(const char* name, const char* phone, int id)
//	{
//		strcpy(this->name, name);
//		strcpy(this->phone, phone);
//		this->id = id;
//	}
//
//	void setFee(int Fee)
//	{
//		MontlyFee = Fee;
//	}
//
//	void showMemberShip()
//	{
//		cout << "이름 : " << name << ", 연락처: " << phone << ", 월회비: " 
//			<< MontlyFee << endl;
//	}
//};
//
//class SwimMember : public Member {
//private:
//	char swimId[30];
//
//public:
//	SwimMember(const char* name, const char* phone, int id) : Member(name, phone, id)
//	{
//		char temp[30];
//		itoa(id, temp, 10);
//		strcpy(this->swimId, "swim_");
//		strcat(swimId, temp);
//	}
//
//	void showMemberShip()
//	{
//		cout << "수영 아이디: " << swimId << ", ";
//		Member::showMemberShip();
//	}
//
//	void swim()
//	{
//		cout << "수영을 합니다" <<endl;
//	}
//};
//
//class GolfMember : public Member {
//private:
//	char golfId[30];
//
//public:
//	GolfMember(const char* name, const char* phone, int id) : Member(name, phone, id)
//	{
//		char temp[30];
//		itoa(id, temp, 10);
//		strcpy(this->golfId, "golf_");
//		strcat(golfId, temp);
//	}
//
//	void showMemberShip()
//	{
//		cout << "골프 아이디: " << golfId << ", ";
//		Member::showMemberShip();
//	}
//
//	void golf()
//	{
//		cout << "골프를 합니다" << endl;
//	}
//};
//
//// 원장님
//void AddMember() {
//
//	SwimMember s1("홍길동", "010-0000-0002", 1);
//	s1.setFee(50000);
//	s1.showMemberShip();
//
//	GolfMember g1("제임스", "010-0000-0003", 1);
//	g1.setFee(1000000);
//	g1.showMemberShip();
//}
//
//int main()
//{
//	SwimMember sm1("우지훈", "010-0000-0004", 517);
//	GolfMember gm1("김철수", "010-0000-0001", 163);
//
//	sm1.setFee(50);
//	gm1.setFee(100);
//
//	sm1.showMemberShip();
//	gm1.showMemberShip();
//
//	AddMember();
//}