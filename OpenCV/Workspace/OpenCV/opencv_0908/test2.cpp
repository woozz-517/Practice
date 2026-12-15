#include <opencv2/opencv.hpp>

using namespace cv;

int main()
{
	Mat img_color;

	Mat img_copyed1 = img_color;

	Mat img_copyed2(img_color);


	threshold(img_copyed1, img_copyed1, 100, 255, THRESH_BINARY);

}