//#include <stdio.h>
//#include <stdlib.h>
//
///// <summary>
///// 포인터
///// </summary>
//void func1()
//{
//	int a = 10;
//	int* pA = &a;
//
//	double b = 3.14;
//	double* pB = &b;
//
//	printf("%d,	", a);
//
//	(*pA)++;
//
//	printf("%d,	", *pA);
//	printf("%p", pA);
//
//	printf("\n");
//
//	printf("%.2f,	", b);
//	printf("%.2f,	", *pB);
//	printf("%p", pB);
//}
//
//void func2()
//{
//	int num1 = 100, num2 = 100;
//	int* pnum;
//
//	pnum = &num1;
//	(*pnum) += 30;
//
//	pnum = &num2;
//	(*pnum) -= 30;
//
//	printf("num1: %d, num2: %d\n", num1, num2);
//}
//
//void func3()
//{
//	int num = 10;
//	int* ptr1 = &num;
//	int* ptr2 = ptr1;
//
//	(*ptr1)++;
//	(*ptr2)++;
//
//	printf("%d \n", num);
//}
//
//void func4()
//{
//	int num1 = 10, num2 = 20;
//	int* ptr1, * ptr2;
//
//	ptr1 = &num1;
//	ptr2 = &num2;
//
//	(*ptr1) += 10;
//	(*ptr2) -= 10;
//
//	ptr1 = &num2;
//	ptr2 = &num1;
//
//	printf("ptr1이 가르키는 수: %d \nptr2가 가르키는 수: %d", *ptr1, *ptr2);
//}
//
//// ============================== 예제 ==============================
//
//// 예제 2-1
//void func5()
//{
//	int var = 30;
//
//	int* ptr = &var;
//
//	(*ptr)++;
//
//	printf("포인터 변수를 이용해 var값 출력: %d\n", *ptr);
//}
//
//// 예제 2-2
//void func6()
//{
//	double var;
//
//	double* ptr = &var;
//
//	printf("원의 반지름을 입력하시오(실수): ");
//	scanf("%lf", &var);
//
//	printf("원의 반지름 : %.3f", *ptr * 3.14);
//}
//
///// <summary>
///// 배열과 포인터
///// </summary>
//void func7()
//{
//	int a[5] = { 0,1,2,3,4 };
//
//	printf("%d, %d \n", a[0], a[1]);
//	printf("%p 번지 , %p 번지 \n", &a[0], &a[1]);
//	printf("배열 이름 : %p \n", a);
//}
//
//void func8()
//{
//	int arr[3] = { 0,1,2 };
//	printf("배열의 이름 : %p \n", arr);
//	printf("첫 번째 요소: %p \n", &arr[0]);
//	printf("두 번째 요소: %p \n", &arr[1]);
//	printf("세 번째 요소: %p \n", &arr[2]);
//}
//
//void func9()
//{
//	int arr1[3] = { 1,2,3 };
//	double arr2[3] = { 1.1,2.2,3.3 };
//
//	printf("%d	%g \n", *arr1, *arr2);
//	*arr1 += 100;
//	*arr2 += 120.5;
//	printf("%d	%g \n", arr1[0], arr2[0]);
//}
//
//void func10()
//{
//	int arr[3] = { 15,25,35 };
//	int* ptr = arr;		// int* ptr = &arr[0];
//
//	printf("%d %d \n", ptr[0], arr[0]);
//	printf("%d %d \n", ptr[1], arr[1]);
//	printf("%d %d \n", ptr[2], arr[2]);
//	printf("%d %d \n", *ptr, *arr);
//}
//
//void func11()
//{
//	int* ptr1 = 0;		// int* ptr1 = NULL; 과 같은 문장
//	char* ptr2 = 0;		// char* ptr2 = NULL; 과 같은 문장
//	double* ptr3 = 0;	// double* ptr3 = NULL; 과 같은 문장
//
//	printf("%p 번지, %p 번지, %p 번지 \n", ptr1++, ptr2++, ptr3++);
//	printf("%p 번지, %p 번지, %p 번지 \n", ptr1, ptr2, ptr3);
//
//}
//
//void func12()
//{
//	char str1[5] = "abcd";
//	char* str2 = "ABCD";
//
//	printf("%s \n", str1);
//	printf("%s \n", str2);
//
//	str1[0] = 'x';
//	//str2[0] = 'x';		// 문자열상수이므로 값 변경 불가, 오류 발생
//
//	printf("%s \n", str1);
//	printf("%s \n", str2);
//
//}
//
//void func13()
//{
//	int arr[5] = { 1, 2, 3, 4, 5 };
//	int* pArr = arr;
//
//	printf("%d \n", *pArr);
//
//	printf("%d \n", *(++pArr));
//	printf("%d \n", *(++pArr));
//
//	printf("%d \n", *(pArr + 1));
//	printf("%d \n", *(pArr + 2));
//
//	printf("%d \n", *pArr);		// 정답 3
//}
//
//// 배열요소로 포인터를 갖는 포인터 배열
//void func14()
//{
//	int num1 = 10, num2 = 20, num3 = 30;
//	int* arr[3] = { &num1, &num2, &num3 };
//
//	printf("%d \n", *arr[0]);
//	printf("%d \n", *arr[1]);
//	printf("%d \n", *arr[2]);
//}
//
//// 배열요소로 포인터를 갖는 포인터 배열
//void func15()
//{
//	char* strArr[3] = { "Simple", "String", "Array" };
//
//	printf("%s \n", strArr[0]);
//	printf("%s \n", strArr[1]);
//	printf("%s \n", strArr[2]);
//}
//
//// ============================== 예제 ==============================
//
//// 길이가 10인 정수형 배열을 만들고
//// 1부터 10까지의 정수로 초기화 한 후
//// 반복문을 이용해 처음부터 끝까지 출력 (이때 포인터 연산 활용)
//// 반복문으로 역순으로 출력 (이때 포인터 연산 활용)
//void func16()
//{
//	int arr[10];
//	int len = sizeof(arr) / sizeof(arr[0]);
//	int* ptr1 = arr;
//	int* ptr2 = &arr[len - 1];
//
//	for (int i = 0; i < len; i++)
//	{
//		arr[i] = i + 1;
//	}
//
//	for (int i = 0; i < len; i++)
//	{
//		printf("%d \n", *(ptr1++));
//	}
//
//	for (int i = 0; i < len; i++)
//	{
//		printf("%d \n", *(ptr2--));
//	}
//}
//
//// 영어 단어를 문자열로 입력받은 후 아스키 코드가 가장 큰 문자의 인덱스 출력
//void func17()
//{
//	char str[100];
//	char max;
//	int index = 0, rst_idx = 0;
//
//	printf("영어 단어 입력 : ");
//	scanf("%s", str);
//
//	max = str[index];
//
//	for (index; str[index] != '\0'; index++)
//	{
//		if (max < str[index])
//		{
//			max = str[index];
//			rst_idx = index;
//		}
//	}
//
//	printf("아스키 코드가 가장 큰 문자 : %c\n", max);
//	printf("아스키 코드가 가장 큰 문자의 인덱스 : %d\n", rst_idx);
//}
//
//// 영어 단어를 문자열로 입력받은 후 아스키 코드가 가장 큰 문자를 출력
//// (포인터 연산 활용)
//void func18()
//{
//	char str[100];
//	char max;
//	char* ptr = str;		// 배열 str의 주소값을 저장하라
//
//	printf("영문자를 입력하시오 : ");
//	scanf("%s", str);
//
//	max = *ptr;
//
//	for (ptr; *ptr != '\0'; ptr++)
//	{
//		if (max < *ptr)
//		{
//			max = *ptr;
//		}
//	}
//
//	printf("아스키 코드가 가장 큰 문자 : %c", max);
//}
//
//// 영어단어를 입력받아 역순으로 출력
//// 포인터 연산 활용
//void func19()
//{
//	char str[100];
//	char* ptr = str;
//
//	printf("영어 단어 입력: ");
//	scanf("%s", str);
//
//	while (*ptr != '\0')
//	{
//		ptr++;
//	}
//
//	printf("역순 출력: ");
//	while (ptr > str)
//	{
//		ptr--;
//		printf("%c", *ptr);
//	}
//}
//
//// // ============================== 예제 ==============================
//
///// <summary>
///// 메모리 할당
///// </summary>
///// int 정수 하나를 저장하기 위해 malloc으로 메모리를 할당하고 20을 저장해 출력
//void func20()
//{
//	int* p = (int*)malloc(sizeof(int));
//
//	if (p == NULL) return;
//
//	*p = 20;
//
//	printf("%d", *p);
//
//	free(p);
//}
//
//// 문자 하나를 저장하기 위해 힙에 메모리를 할당하고 소문자 a를 저장해 출력
//void func21()
//{
//	char* p = (char*)malloc(sizeof(char));
//
//	if (p == NULL) return;
//
//	*p = 'a';
//
//	printf("%c", *p);
//
//	free(p);
//}
//
//// int 정수 7개를 저장할 메모리를 동적으로 할당하고 1부터 7까지를 저장해 출력
//void func22()
//{
//	int* p = (int*)malloc(sizeof(int) * 7);
//
//	if (p == NULL) return;
//
//	for (int i = 0; i < 7; i++)
//	{
//		p[i] = i + 1;
//		printf("%d\n", p[i]);
//	}
//
//	free(p);
//}
//
//// 길이가 10인 배열을 정적으로 생성하고 3에서 시작하는 3의 배수 10개 저장
//void func23()
//{
//	int arr[10];
//
//	for (int i = 0; i < 10; i++)
//	{
//		arr[i] = (i + 1) * 3;
//		printf("%d\n", arr[i]);
//	}
//}
//
//// 길이가 10인 배열을 동적으로 생성하고 3에서 시작하는 3의 배수 10개를 저장
//void func24()
//{
//	int* p = (int*)malloc(sizeof(int) * 10);
//
//	if (p == NULL) return;
//
//	for (int i = 0; i < 10; i++)
//	{
//		p[i] = (i + 1) * 3;
//		printf("%d\n", p[i]);
//	}
//
//	for (int i = 0; i < 10; i++)
//	{
//		printf("%d\n", p[i]);
//	}
//
//	free(p);
//}
//
//// 사용자로부터 이름을 입력 받아 저장하는 구현
//// (문자열은 malloc으로 생성한 메모리에 저장. 이름은 최대 영어는 29자까지 입력가능)
//void func25()
//{
//	char* p = (char*)malloc(sizeof(char) * 30);
//	if (p == NULL) return;
//	
//	printf("이름 입력(영문자): ");
//	scanf("%s", p);
//
//	printf("입력한 이름: %s", p);
//
//	free(p);
//}
//
//// 5명의 이름을 입력 받기 위한 다음의 코드를 완성하세요
//// (길이가 30인 char 배열을 동적으로 생성하고 이름을 입력 받아 저장(5회 반복)
//void func26()
//{
//	char* str_names[5];
//
//	printf("5명의 이름 입력\n");
//
//	for (int i = 0; i < 5; i++)
//	{
//		char* p = (char*)malloc(sizeof(char) * 30);
//		if (p == NULL) return;
//
//		scanf("%s", p);
//		str_names[i] = p;
//	}
//
//	for (int i = 0; i < 5; i++)
//	{
//		printf("%s\n", str_names[i]);
//		free(str_names[i]);
//	}
//}
//
//// realloc을 이용해 다음 코드를 작성하세요
//// int 정수를 2개을 저장하기 위한 힙 메모리를 할당
//// 사용자로부터 하나의 정수값을 입력받아 할당한 메모리에 저장 - 1이 입력될 때까지 입력받기를 반복
//// 만약 할당한 메모리가 부족해지면 3개를 저장할 수 있는 메모리를 추가 할당
//void func27()
//{
//	int input = 0, index = 0, len = 2;
//
//	int* p = (int*)malloc(sizeof(int) * len);
//	if (p == NULL) return;
//
//	printf("정수를 입력하시오 \n");
//
//	while (1)
//	{
//		scanf("%d", &input);
//
//		if (input == -1)
//			break;
//
//		if (index >= len)
//		{
//			len += 3;
//			p = (int*)realloc(p, sizeof(int) * len);
//		}
//
//		p[index++] = input;
//	}
//
//	printf("배열 길이 : %d, 배열 요소의 개수 : %d \n", len, index);
//
//	for (int i = 0; i < index; i++)
//	{
//		printf("%d	", p[i]);
//	}
//
//	free(p);
//}
//
//
//int main()
//{
//	func27();
//
//	return 0;
//}