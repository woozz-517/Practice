#include <stdio.h>

typedef struct employee
{
	int num;
	char name[30];
	char phone[30];
	int age;
} EM;

int main(void)
{
	EM emp[3];

	for (int i = 0; i < 3; i++)
	{
		printf("사번 입력: ");
		scanf("%d", &emp[i].num);
		printf("이름 입력: ");
		scanf("%s", emp[i].name);
		printf("나이 입력: ");
		scanf("%d", &emp[i].age);
		printf("전화번호 입력: ");
		scanf("%s", emp[i].phone);
	}

	for (int i = 0; i < 3; i++)
	{
		if (emp[i].age >= 20 && emp[i].age <= 30)
		{
			printf("조건에 만족하는 직원: 이름= %s 나이= %d",
				emp[i].name, emp[i].age);
		}
	}

	return 0;
}