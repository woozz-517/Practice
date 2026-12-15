//#include <opencv2/opencv.hpp>
//#include <iostream>
//
//using namespace cv;
//using namespace std;
//
//int main()
//{
//    Mat img_logo, img_background;
//
//    // 흰 배경 인물사진
//    img_logo = imread("../images/서진기영로고.png", IMREAD_COLOR);
//
//    // 배경사진
//    img_background = imread("../images/염소.jpg", IMREAD_COLOR);
//
//    if (img_logo.empty())
//    {
//        cout << "로고 이미지를 읽을 수 없습니다." << endl;
//        return -1;
//    }
//
//    if (img_background.empty())
//    {
//        cout << "배경 이미지를 읽을 수 없습니다." << endl;
//        return -1;
//    }
//
//
//    // 로고 크기 줄이기
//    int logo_width = 250;
//
//    double ratio =
//        (double)logo_width / img_logo.cols;
//
//    int logo_height =
//        (int)(img_logo.rows * ratio);
//
//    resize(
//        img_logo,
//        img_logo,
//        Size(logo_width, logo_height)
//    );
//
//
//    // 로고를 그레이스케일로 변환
//    Mat img_gray;
//
//    cvtColor(
//        img_logo,
//        img_gray,
//        COLOR_BGR2GRAY
//    );
//
//
//    // 흰색 배경과 사람을 구분하기 위한 이진화
//    Mat img_mask;
//
//    threshold(
//        img_gray,
//        img_mask,
//        240,
//        255,
//        THRESH_BINARY
//    );
//
//
//    // 마스크 반전
//    Mat img_mask_inv;
//
//    bitwise_not(
//        img_mask,
//        img_mask_inv
//    );
//
//
//    int width = img_logo.cols;
//    int height = img_logo.rows;
//
//
//    // 오른쪽 위에 로고 위치 설정
//    int margin_x = 20;
//    int margin_y = 20;
//
//    int x = (img_background.cols - width) / 2;
//    int y = img_background.rows - height - 150;
//
//
//    // ROI가 배경을 벗어나는지 확인
//    if (x < 0 ||
//        y < 0 ||
//        x + width > img_background.cols ||
//        y + height > img_background.rows)
//    {
//        cout << "ROI 범위가 배경 이미지를 벗어났습니다." << endl;
//        return -1;
//    }
//
//
//    // 로고가 들어갈 배경 영역
//    Mat img_roi(
//        img_background,
//        Rect(x, y, width, height)
//    );
//
//
//    Mat img1, img2;
//
//
//    // 로고에서는 흰색 배경을 제거하고
//    // 사람 부분만 남김
//    bitwise_and(
//        img_logo,
//        img_logo,
//        img1,
//        img_mask_inv
//    );
//
//
//    // 배경에서는 사람이 들어갈 부분을 검게 만듦
//    bitwise_and(
//        img_roi,
//        img_roi,
//        img2,
//        img_mask
//    );
//
//
//    // 사람 + 배경 합성
//    Mat dst;
//
//    add(
//        img1,
//        img2,
//        dst
//    );
//
//
//    // 최종 결과를 원본 배경 ROI에 복사
//    dst.copyTo(img_roi);
//
//
//    // 결과 확인
//    imshow("background", img_background);
//   /* imshow("logo", img_logo);
//    imshow("mask", img_mask);
//    imshow("mask_inv", img_mask_inv);
//    imshow("img1", img1);
//    imshow("img2", img2);
//    imshow("dst", dst);*/
//
//
//    waitKey(0);
//    destroyAllWindows();
//
//    return 0;
//}