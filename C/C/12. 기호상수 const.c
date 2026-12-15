////	기호 상수 const
//
//#include <stdio.h>
//#define TAX_RATE 0.2	// 기호 상수
//
//int main(void)
//{
//	const int MONTHS = 12;	// 기호 상수
//	int m_salary, y_salary; // 변수 선언
//
//	// MONTHS = 15; // const로 상수 선언을 했기 때문에 바꾸려고 하면
//					// 'l-value가 const 개체를 지정합니다.' 와 같은 오류 발생
//
//	printf("월급을 입력하시오:"); // 입력 안내문
//	scanf("%d", &m_salary);
//	y_salary = MONTHS * m_salary; // 순수입 계산
//	printf("연봉은 %d입니다.\n", y_salary);
//	printf("세금은 %f입니다.", y_salary*TAX_RATE);
//
//	return 0;
//}
//
////	const int MONTHS = ~;	변수 값을 변경할 수 없게 한다
////  기호상수 : 기호를 이용하여 상수 표현
////				3.141592	->	PI (기호)
////				-0.15		->	TAX_RATE (기호)
//
////	기호상수의 장점
////		1. 가독성이 높아짐
////		2. 값을 쉽게 변경 가능
////