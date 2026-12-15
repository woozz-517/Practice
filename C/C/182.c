//#include <stdio.h>
//
//struct employee {
//	int num;
//	char name[100];
//	char phone[100];
//	int age;
//};
//
//typedef struct employee EM;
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
//		scanf("%s", &arr[i].name);
//		printf("나이 입력");
//		scanf("%d", &arr[i].age);
//		printf("전화번호 입력");
//		scanf("%s", &arr[i].phone);
//	}
//
//	for (i = 0; i < 3; i++)
//	{
//		if (arr[i].age >= 20 && arr[i].age <= 30)
//			printf("조건에 만족하는 직원 : 이름=%s 나이=%d", arr[i].name, arr[i].age);
//	}
//}