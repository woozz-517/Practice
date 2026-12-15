#include <opencv2/opencv.hpp>

using namespace cv;

int main()
{
	Mat img_org = imread("../images/orange.png");

	Mat img_blur;
	blur(img_org, img_blur, Size(5, 5));

	Mat img_gblur;
	GaussianBlur(img_org, img_gblur, Size(5, 5), 0);

	imshow("Original", img_org);
	imshow("Blur", img_blur);
	imshow("G_Blur", img_gblur);

	cvtColor(img_org, img_org, COLOR_BGR2GRAY);
	cvtColor(img_blur, img_blur, COLOR_BGR2GRAY);
	cvtColor(img_gblur, img_gblur, COLOR_BGR2GRAY);

	Canny(img_org, img_org, 50, 150);
	Canny(img_blur , img_blur, 50, 150);
	Canny(img_gblur, img_gblur, 50, 150);

	imshow("Canny Orig", img_org);
	imshow("Canny Blur", img_blur);
	imshow("Canny Gaussian", img_gblur);

	waitKey();
	destroyAllWindows();
}