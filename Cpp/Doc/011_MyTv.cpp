//// 정보 은닉과 캡슐화
//#include <iostream>
//#include <cstring>
//using namespace std;
//
//class MyTv
//{
//private:
//	char color[30];
//	int channel;
//	bool power;
//
//public:
//	MyTv() : MyTv("black") {
//
//	}
//
//	MyTv(const char* color)
//	{
//		strcpy(this->color, color);
//	}
//
//	void powerOnOff() { power = !power; }
//	void channelUp() { channel++; }
//	void channelDown() { channel--; }
//	void printTvInfo()
//	{
//		cout << "채널: " << channel << endl;
//		cout << "색깔: " << color << endl;
//	}
//
//	void setColor(const char* color) { strcpy(this->color, color); }
//	char* getColor() { return color; }
//	void setChannel(int channel) { this->channel = channel; }
//	int getChannel() { return channel; }
//	void setPower(bool power) { this->power = power; }
//	bool getPower() { return power; }
//
//	// 멤버 변수를 프라이빗으로 바꿨을 때 함수로 입출력 사용
//	void setTvInfo(int chn, const char* str)
//	{
//		channel = chn;
//		strcpy(color, str);
//	}
//};
//
//int main()
//{
//	MyTv t1;
//	//t1.channel = 7;
//	//strcpy(t1.color, "white");
//	// 함수를 이용해 멤버 변수 값 입력
//	t1.setTvInfo(7, "white");
//	t1.printTvInfo();
//
//	cout << endl;
//
//	MyTv t2;
//	//t2.channel = 11;
//	//strcpy(t2.color, "red");
//	// 함수를 이용해 멤버 변수 값 입력
//	t2.setTvInfo(11, "red");
//	t2.printTvInfo();
//}