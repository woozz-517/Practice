////	signed, unsigned 수식자 차이 및 오버플로우
//
//#include <stdio.h>
//#include <limits.h>  // SHRT_MAX 와 USHRT_MAX 를 사용하기 위해
//
//int main(void)
//
//{
//	short s_money = SHRT_MAX;			// 최대값으로 초기화 = 32767
//	unsigned short u_money = USHRT_MAX; // 최대값으로 초기화 = 65535
//
//	s_money = s_money + 1;				// 오버플로우 발생 = -32768
//	printf("s_money=%d\n ", s_money);
//
//	u_money = u_money + 1;				// 오버플로우 발생 = 0
//	printf("u_money = %d", u_money);
//
//	return 0;
//}
//
////	부호가 있는 타입과 없는 타입(unsigned)의 차이
////		부호 있음 : -3, -2, -1, 0, 1, 2, 3...)
////		부호 없음 :  0,	 1,  2,	3, 4, 5, 6...) -> unsigned
////		unsigned는 음수를 쓰지 않기 때문에 '그만큼' 양수를 더 쓸 수 있다
////	정수형, 문자형에만 unsigned가 존재
////	부동소수점형(실수형)에는 unsigned가 없다
////	그냥 'unsigned'만 사용하면 'unsigned int'가 출력된다
//
////	부동소수점형 ('아닐 부'가 아니라 '뜰 부' 소수점이 고정되어 있지 않고 움직이면서 수를 표현)
//
////	오버플로우 : 변수가 나타낼 수 있는 범위를 넘는 숫자를 저장하려고 할 때 발생
////		넘쳐 버려서	처리가 중지되어 버림 -> 표현 가능한 최소 수치부터 시작
//
////	SHRT_MAX 와 USHRT_MAX 는 매크로이기 때문에 반드시 '대문자'
////	