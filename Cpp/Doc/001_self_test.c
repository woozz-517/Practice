#include <stdio.h>
#include <stdlib.h>

// int형 변수 num을 선언하고 50으로 초기화
// 포인터 변수 ptr에 num의 주소를 저장
// 포인터를 이용하여 num의 값을 20 증가
// 포인터를 이용하여 결과 출력
void func0()
{
	int num = 50;
	int* ptr = &num;

	*ptr += 20;
	printf("%d", *ptr);
}

// 길이가 10인 정수 배열에 1부터 10까지 저장한다.
// 포인터 연산을 이용해 배열의 홀수 번째 인덱스의 값만 2배로 변경한다.
// 변경된 배열 전체를 포인터 연산을 이용해 출력한다.
void func1()
{
	int arr[10];
	int* ptr = arr;

	for (int i = 0; i < 10; i++)
	{
		arr[i] = i + 1;
	}

	for (int i = 0; i < 10; i++)
	{
		if (i % 2 == 0)
			continue;

		*(ptr + i) = *(ptr + i) * 2;
	}

	for (int i = 0; i < 10; i++)
	{
		printf("%d ", *(ptr + i));
	}
}

// 길이가 8인 정수 배열에 사용자로부터 8개의 정수를 입력받는다.
// 배열의 시작을 가리키는 포인터와 마지막 요소를 가리키는 포인터를 이용하여
// 앞과 뒤의 값을 번갈아 출력한다.
//
// 예)
// 입력 : 1 2 3 4 5 6 7 8
// 출력 : 1 8 2 7 3 6 4 5
//
// 배열 인덱스 []를 이용한 출력은 금지한다.
void func2()
{
	int arr[8];
	int len = sizeof(arr) / sizeof(arr[0]);
	int* start_ptr = arr;
	int* last_ptr = arr + len - 1;

	printf("정수 8개 입력 \n");
	for (int i = 0; i < len; i++)
	{
		scanf("%d", &arr[i]);
	}

	for (int i = 0; i < len / 2; i++)
	{
		printf("%d ", *(start_ptr + i));
		printf("%d ", *(last_ptr - i));
	}
}

// 정수 7개를 입력받아 배열에 저장한다.
// 포인터를 이용하여 가장 큰 값을 찾고,
// 가장 큰 값이 배열의 몇 번째 인덱스에 있는지 출력한다.
//
// 값을 탐색하는 과정에서는 [] 사용 금지.
void func3()
{
	int arr[7];
	int len = sizeof(arr) / sizeof(arr[0]);
	int* ptr = arr;
	int max = 0, max_index = 0;

	printf("정수 7개 입력\n");
	for (int i = 0; i < len; i++)
	{
		scanf("%d", &arr[i]);
	}

	max = *ptr;

	for (int i = 1; i < len; i++)
	{
		if (max < *(ptr + i))
		{
			max = *(ptr + i);
			max_index = i;
		}
	}

	printf("가장 큰 값: %d, 가장 큰 값의 인덱스: %d", max, max_index);
}

// 영어 단어 하나와 문자 하나를 입력받는다.
// 포인터를 이용하여 문자열 안에 해당 문자가 몇 번 등장하는지 출력한다.
//
// 예)
// 문자열 : banana
// 문자 : a
// 결과 : 3
//
// strlen, 배열 인덱스 사용 금지.
void func4()
{
	char arr[30];
	char txt = '\0';
	char* ptr = arr;
	int count = 0;

	printf("문자열 입력: ");
	scanf("%s", arr);

	printf("문자 입력: ");
	scanf(" %c", &txt);

	for (ptr; *ptr != '\0'; ptr++)
	{
		if (txt == *ptr)
		{
			count++;
		}
	}

	printf("문자열 안의 문자 개수 : %d", count);
}

// 영어 문자열 하나를 입력받는다.
// 포인터 연산을 이용해 ASCII 코드가 가장 큰 문자와
// 해당 문자의 인덱스를 함께 출력한다.
//
// 같은 최대 문자가 여러 번 나오면 가장 마지막 인덱스를 출력한다.
//
// 예)
// 입력 : apple
// 출력 : 문자 p, 인덱스 2
void func5()
{
	char str[30];
	char* ptr = str;
	int max_index = 0;

	printf("영어 문자열 입력: ");
	scanf("%s", str);

	char max = *ptr;

	for (ptr; *ptr != '\0'; ptr++)
	{
		if (max <= *ptr)
		{
			max = *ptr;
			max_index = ptr - str;
		}
	}
	printf("가장 큰 문자: %c, 가장 마지막 인덱스 : %d", max, max_index);
}

// 영어 단어를 입력받는다.
// 원본 문자열은 변경하지 않는다.
// 포인터 연산만 이용하여 문자열을 역순으로 출력한다.
//
// 추가 조건:
// 문자열 길이를 구하기 위해 sizeof 또는 strlen을 사용하면 안 된다.
void func6()
{
	char str[30];
	char* ptr = str;

	printf("영어 단어 입력: ");
	scanf("%s", str);

	for (int i = 0; *ptr != '\0'; i++)
	{
		ptr++;
	}

	ptr--;
	printf("역순 출력: ");
	for (ptr; ptr >= str; ptr--)
	{
		printf("%c", *ptr);
	}
}

// 사용자에게 배열의 길이를 입력받는다.
// 입력받은 길이만큼 int 메모리를 동적으로 할당한다.
// 사용자로부터 정수를 입력받아 모두 저장한 후,
// 저장된 값의 합계와 평균을 출력한다.
// 마지막에 메모리를 해제한다.
void func7()
{
	int input;
	int sum = 0;
	double avg = 0;

	printf("배열의 길이 입력: ");
	scanf("%d", &input);

	int* ptr = (int*)malloc(sizeof(int) * input);
	if (ptr == NULL) return;

	printf("정수 %d개 입력\n", input);
	for (int i = 0; i < input; i++)
	{
		scanf("%d", ptr + i);
		sum += *(ptr + i);
	}
	avg = (double)sum / input;

	printf("합: %d, 평균: %.2f", sum, avg);

	free(ptr);
}

// int 정수 6개를 저장할 메모리를 동적으로 할당한다.
// 사용자에게 정수 6개를 입력받는다.
// 포인터 연산만 이용하여 가장 작은 값과 가장 큰 값을 찾아 출력한다.
//
// 데이터 탐색 시 p[i] 사용 금지.
// free까지 처리한다.
void func8()
{
	int* ptr = (int*)malloc(sizeof(int) * 6);
	if (ptr == NULL) return;

	printf("정수 6개 입력\n");
	for (int i = 0; i < 6; i++)
	{
		scanf("%d", ptr + i);
	}
	int max = *ptr;
	int min = *ptr;

	for (int i = 1; i < 6; i++)
	{
		if (max < *(ptr + i))
		{
			max = *(ptr + i);
		}
		if (min > *(ptr + i))
		{
			min = *(ptr + i);
		}
	}

	printf("가장 큰 값: %d, 가장 작은 값: %d", max, min);

	free(ptr);
}

// 4명의 영어 이름을 입력받는다.
// 각 이름은 최대 29글자이며 각각 별도의 동적 메모리에 저장한다.
//
// 모든 이름을 입력받은 후
// 첫 번째 사람부터 출력하고,
// 다시 마지막 사람부터 역순으로 출력한다.
//
// 모든 동적 메모리를 정상적으로 해제한다.
void func9()
{
	char* str_names[4];

	printf("이름 입력(4명)\n");
	for (int i = 0; i < 4; i++)
	{
		char* str = (char*)malloc(sizeof(char) * 30);
		if (str == NULL) return;

		scanf("%s", str);
		str_names[i] = str;
	}

	for (int i = 0; i < 4; i++)
	{
		printf("%s\n", str_names[i]);
	}

	for (int i = 3; i >= 0; i--)
	{
		printf("%s\n", str_names[i]);
	}

	for (int i = 0; i < 4; i++)
	{
		free(str_names[i]);
	}
}
// ======================================================
// 3번
// 길이가 10인 정수형 배열을 만들고
// 1부터 10까지의 정수로 초기화한 후
// 반복문을 이용해 처음부터 끝까지 출력
// (이때 포인터 연산 활용)
// 반복문을 이용해 역순으로 출력
// (이때 포인터 연산 활용)
// ======================================================
void func10()
{
	int arr[10];
	int* ptr = arr;

	for (int i = 0; i < 10; i++)
	{
		*(ptr + i) = i + 1;
	}

	while (ptr < arr + 10)
	{
		printf("%d ", *ptr);
		ptr++;
	}

	while (ptr > arr)
	{
		ptr--;
		printf("%d ", *ptr);
	}
}

int main()
{
	func10();
}