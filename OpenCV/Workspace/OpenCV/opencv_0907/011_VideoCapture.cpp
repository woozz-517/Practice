// 저장한 동영상 파일 재생하기
#include <opencv2/opencv.hpp>	
#include <iostream>

using namespace cv;
using namespace std;

int main()
{
	Mat img_frame;

	// 전달인자로 불러올 동영상 파일 이름을 사용(반드시 프로젝트 폴더안에 있어야함)
	// 본인이 가지고 있는 영상으로 사용, 확장자 잘 체크하기(.avi or .mp4 등)
	VideoCapture cap("../images/moblevideo.avi");
	if (!cap.isOpened())
	{
		cout << "카메라를 열 수 없습니다." << endl;
		return -1;
	}

	while (true)
	{
		// 동영상 끝까지 재생하면 read 함수는 false를 리턴함
		bool ret = cap.read(img_frame);
		if (!ret)
		{
			cout << "동영상 파일 읽기 완료" << endl;
			break;
		}

		imshow("Color", img_frame);

		// 동영상 재생 속도를 조정하기 위해 waitKey함수의 전달인자로 25ms를 설정
		int key = waitKey(25);
		if (key == 27)
			break;
	}

	cap.release();
	img_frame.release();
}