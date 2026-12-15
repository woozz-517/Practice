//// 교재 답안 임시 배열을 만들어 실제로 데이터 값을 회전 시킴
//
//#include <stdio.h>
//
//void circuit(int (*pArr)[4]);       // == int pArr[][4]
//void printarr(int (*pArr)[4]);      // int 4개를 가진 배열을 가리키는 포인터
//
//int main(void)
//{
//    int i;
//    int arr[4][4] = {
//        {1, 2, 3, 4},
//        {5, 6, 7, 8},
//        {9, 10, 11, 12},
//        {13, 14, 15, 16}
//    };
//
//    printf("처음 출력 되는 배열\n");
//    printarr(arr);
//    printf("\n");
//
//    for (i = 0; i < 4; i++)
//    {
//        printf("출력 되는 배열\n");
//        circuit(arr);
//        printarr(arr);
//        printf("\n");
//    }
//
//    return 0;
//}
//
//void circuit(int (*pArr)[4])    // 배열의 요소 값을 변경하여,
//{                               // 90도로 회전 시키는 함수
//    int arr[4][4];              // 임시 배열 값을 수정하면 원래 값이 사라지기 때문에
//    int i, j;                   // 원래 값을 저장하기 위해
//
//    for (i = 0; i < 4; i++)         // 임시 배열에 원본 배열 값 입력
//        for (j = 0; j < 4; j++)
//            arr[i][j] = pArr[i][j];
//
//    for (i = 0; i < 4; i++)
//        for (j = 0; j < 4; j++)
//            pArr[i][j] = arr[3 - j][i];   //
//}
//
//void printarr(int (*pArr)[4])   // 배열 출력 함수
//{
//    int i, j;
//
//    for (i = 0; i < 4; i++)
//    {
//        for (j = 0; j < 4; j++)
//            printf("%4d", pArr[i][j]);
//
//        printf("\n");
//    }
//}