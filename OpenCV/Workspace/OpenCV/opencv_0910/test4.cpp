//#include <opencv2/opencv.hpp>
//
//using namespace cv;
//
//int main()
//{
//	Mat img1(300, 300, CV_8UC1, Scalar(0));
//	Mat img2(300, 300, CV_8UC1, Scalar(0));
//	Mat img3, img4, img5, img6;
//
//	rectangle(img1, Point(150, 0), Point(300, 300), Scalar(255), -1);
//
//	Point center = img2.size() / 2;
//	circle(img2, center, 80, Scalar(255), -1);
//
//	bitwise_and(img1, img2, img3);
//	bitwise_or(img1, img2, img4);
//	bitwise_xor(img1, img2, img5);
//	bitwise_not(img1, img6);
//	
//	imshow("img1", img1);
//	imshow("img2", img2);
//	imshow("bitwise_and", img3);
//	imshow("bitwise_or", img4);
//	imshow("bitwise_xor", img5);
//	imshow("bitwise_not", img6);
//
//	waitKey();
//	destroyAllWindows();
//}