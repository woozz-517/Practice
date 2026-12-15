#include <opencv2/opencv.hpp>
#include <vector>

using namespace cv;
using namespace std;

int main()
{
	Mat img_gray = imread("../images/rose_jpg.jpg", IMREAD_GRAYSCALE);
	Mat img_canny;

	Canny(img_gray, img_canny, 40, 110);

	vector<Mat> v = { img_gray, img_canny };

	Mat img_result;

	hconcat(v, img_result);

	imshow("Result", img_result);

	waitKey();
	destroyAllWindows();
}