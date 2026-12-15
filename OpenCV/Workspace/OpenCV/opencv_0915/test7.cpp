#include <opencv2/opencv.hpp>

using namespace cv;
using namespace std;

int main()
{
	Mat img_color = imread("../images/lena.png", IMREAD_COLOR);
	if (img_color.empty())
	{
		cout << "이미지를 불러올 수 없음" << endl;
		return -1;
	}

	Mat img_gray;
	cvtColor(img_color, img_gray, COLOR_BGR2GRAY);

	GaussianBlur(img_gray, img_gray, Size(3, 3), 1);

	Mat img_sobel_x;
	Sobel(img_gray, img_sobel_x, CV_32F, 1, 0);
	convertScaleAbs(img_sobel_x, img_sobel_x);

	Mat img_sobel_y;
	Sobel(img_gray, img_sobel_y, CV_32F, 0, 1);
	convertScaleAbs(img_sobel_y, img_sobel_y);

	Mat img_sobel;
	addWeighted(img_sobel_x, 1, img_sobel_y, 1, 0, img_sobel);

	imshow("Sobel X", img_sobel_x);
	imshow("Sobel Y", img_sobel_y);
	imshow("Sobel", img_sobel);

	waitKey();
	destroyAllWindows();
}