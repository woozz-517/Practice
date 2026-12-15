////	16. 직원을 나타내는 구조체 employee가 사번(정수형), 이름(문자 배열), 전화번호(문자 배열),
////	나이(정수형)등으로 구성되도록 하고, typedef를 사용해서 EM으로 구조체 타입을
////	재정의하시오. 배열의 길이가 3인 구조체 배열을 선언하고 직원 3명의 데이터를
////	입력받아 나이가 20이상 30이하인 직원을 찾아서 출력하도록 하시오.(60점)
//
//#include <stdio.h>
//
//typedef struct employee
//{
//	int num;
//	char name[20];
//	char phone[20];
//	int age;
//}EM;
//
//
//int main()
//{
//	int i;
//	EM arr[3];
//
//	for (i = 0; i < 3; i++)
//	{
//		printf("사번 입력");
//		scanf("%d", &arr[i].num);
//		printf("이름 입력");
//		scanf("%s", arr[i].name);
//		printf("나이 입력");
//		scanf("%d", &arr[i].age);
//		printf("전화번호 입력");
//		scanf("%s", arr[i].phone);
//	}
//	for (i = 0; i < 3; i++)
//	{
//		if (arr[i].age >= 20 && arr[i].age <= 30)
//			printf("조건에 만족하는 직원: 이름=%s 나이=%d\n", arr[i].name, arr[i].age);
//	}
//}