//// 10장 Test2 각 층의 전체인구수를 2차원 배열
//
//#include <stdio.h>
//#define ROWS 4
//#define COLS 2
//
//int main()
//{
//    int somang[ROWS][COLS];
//    int i, j, sum;
//    // sum = 0;            // 밖에서 sum을 초기화하면 계속 합산됨
//
//    for (i = 0; i < ROWS; i++)
//        for (j = 0; j < COLS; j++)
//        {
//            printf("%d층 %d호 인구입력 : ", i + 1, j + 1);
//            scanf("%d", &somang[i][j]);
//        }
//
//    for (i = 0; i < ROWS; i++)
//    {
//        sum = 0;           // for 안에서 초기화해서 각 층의 합계만 계산
//
//        for (j = 0; j < COLS; j++)
//            sum += somang[i][j];
//
//        printf("%d층의 전체 인구: %d\n", i + 1, sum);
//    }
//}