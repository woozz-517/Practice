//#include <iostream>
//#include <cstring>
//using namespace std;
//
//class Student
//{
//private:
//	char name[30];		// 학생이름
//	int ban;			// 반
//	int no;				// 번호
//	int kor;			// 국어점수
//	int eng;			// 영어점수
//	int math;			// 수학점수
//
//public:
//	// 이름과 반 번호가 있는 생성자
//	Student(const char* name, int ban, int no)
//	{
//		kor = -1;
//		eng = -1;
//		math = -1;
//	}
//
//	//  이름, 반, 번호, 국, 영, 수 점수가 있는 생성자
//	Student(const char* name, int ban, int no, int kor, int eng, int math)
//	{
//		strcpy(this->name, name);
//		this->ban = ban;
//		this->no = no;
//		this->kor = kor;
//		this->eng = eng;
//		this->math = math;
//	}
//
//	int getTotal() { return kor + eng + math; }
//	float getAverage() { return getTotal() / 3.0; }
//
//	void setName(const char* name) { strcpy(this->name, name); }
//	char* getName() { return name; }
//	void setBan(int ban) { this->ban = ban; }
//	int getBan() { return ban; }
//	void setNo(int no) { this->no = no; }
//	int getNo() { return no; }
//	void setKor(int kor) { this->kor = kor; }
//	int getKor() { return kor; }
//	void setEng(int eng) { this->eng = eng; }
//	int getEng() { return eng; }
//	void setMath(int math) { this->math = math; }
//	int getMath() { return math; }
//
//	void prtresult()
//	{
//		cout << name << " : 총점 - " << getTotal() << ", 평균 - " << getAverage() << endl;
//	}
//};
//
//int main()
//{
//	Student chulsoo;
//	Student yeonghui;
//
//	//chulsoo.kor = 80;
//	//chulsoo.eng = 80;
//	//chulsoo.math = 80;
//	//strcpy(chulsoo.name, "철수");
//
//	chulsoo.setKor(80);
//	chulsoo.setEng(80);
//	chulsoo.setMath(80);
//	chulsoo.setName("철수");
//	chulsoo.prtresult();
//	//cout << "철수 : 총점 - " << chulsoo.getTotal() << ", 평균 - " << chulsoo.getAverage() << endl;
//
//	//yeonghui.kor = 90;
//	//yeonghui.eng = 90;
//	//yeonghui.math = 90;
//	//strcpy(yeonghui.name, "영희");
//
//	yeonghui.setKor(90);
//	yeonghui.setEng(90);
//	yeonghui.setMath(90);
//	yeonghui.setName("영희");
//	yeonghui.prtresult();
//	//cout << "영희 : 총점 - " << yeonghui.getTotal() << ", 평균 - " << yeonghui.getAverage() << endl;
//}