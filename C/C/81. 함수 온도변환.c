////	섭씨온도 화씨온도 변환 프로그램 함수 활용
//
//#include <stdio.h>
//
//void print_menu()
//{
//	printf("=========================================\n");
//	printf(" 'c' 섭씨온도에서 화씨온도로 변환\n");
//	printf(" 'f' 화씨온도에서 섭씨온도로 변환\n");
//	printf(" 'q' 종료\n");
//	printf("=========================================\n");
//}
//
//double C2F(double c_temp)
//{
//	return 9.0 / 5.0 * c_temp + 32;
//}
//
//double F2C(double f_temp)
//{
//	return (f_temp - 32.0) * 5.0 / 9.0;
//}
//
//int main()
//{
//	char choice;
//	double temp;
//
//	while (1)
//	{
//		print_menu();
//		printf("메뉴에서 선택하세요: \n");
//		choice = getchar();			//	입력받은 문자를 넣어라
//		if (choice == 'q') break;
//		else if (choice == 'c')
//		{
//			printf("섭씨온도: ");
//			scanf("%lf,", &temp);
//			printf("화씨온도: %.1lf \n\n", C2F(temp));
//		}
//		else if (choice == 'f')
//		{
//			printf("화씨온도: ");
//			scanf("%lf,", &temp);
//			printf("섭씨온도: %.1lf \n\n", F2C(temp));
//		}
//		//getchar();				//	엔터키 문자를 삭제하기 위하여 필요!
//	}								//		엔터키도 문자 하나로 인식하기 때문에 
//	return 0;						//		print_menu가 2번 출력된다.
//}