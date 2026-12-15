#include <Windows.h>

LRESULT CALLBACK WndProc(HWND hwnd, UINT message, WPARAM wParam, LPARAM IParam);
int WINAPI wWinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance, PWSTR IpszCmdLine,
	int nCmdShow)
{
	HWND		hwnd;				// 윈도우 핸들
	MSG			msg;				// 메시지 구조체
	WNDCLASSEXW WndClass;			// 윈도우 클래스 구조체

	// 1. 윈도우 클래스 구조체 WndClass에 값을 채워 윈도우 클래스를 등록한다
	WndClass.cbSize = sizeof(WNDCLASSEX);				// 구조체 크기
	WndClass.style = CS_HREDRAW | CS_VREDRAW | CS_DBLCLKS;	// 클래스 스타일
	WndClass.lpfnWndProc = WndProc;					// 윈도우 프로시저
	WndClass.cbClsExtra = 0;						// 윈도우클래스 데이터영역
	WndClass.cbWndExtra = 0;						// 윈도우의 데이터영역
	WndClass.hInstance = hInstance;				// 인스턴스 핸들
	WndClass.hIcon = LoadIcon(NULL, IDI_APPLICATION);			// 아이콘 핸들
	WndClass.hCursor = LoadCursor(NULL, IDC_ARROW);			// 커서 핸들
	WndClass.hbrBackground = (HBRUSH)GetStockObject(WHITE_BRUSH);	// 배경 브러시 핸들
	WndClass.lpszMenuName = NULL;				      // 메뉴 이름
	WndClass.lpszClassName = L"EasyText";			          // 윈도우 클래스 이름
	WndClass.hIconSm = 0;					 // 기본적인 작은 아이콘

	//윈도우 클래스를 등록한다.
	RegisterClassExW(&WndClass);

	// 2. 프레임 윈도우를 생성한다.
	hwnd = CreateWindowW(					// 윈도우 생성 API　함수
		L"EasyText",			// 등록된 윈도우 클래스 이름
		L"Practice1a", 			// 타이틀 바에 출력될 문자열
		WS_OVERLAPPEDWINDOW,		// 윈도우 스타일
		CW_USEDEFAULT,			// 윈도우 좌측 상단의 x 좌표
		CW_USEDEFAULT,			// 윈도우 좌측 상단의 y 좌표
		CW_USEDEFAULT,			// 윈도우의 너비
		CW_USEDEFAULT,			// 윈도우의 높이
		NULL,				// 부모 윈도우의 핸들
		NULL,				// 메뉴 또는 자식 윈도우의 핸들
		hInstance,			// 애플리케이션 인스턴스 핸들
		NULL				// 윈도우 생성 데이터의 주소 
	);

	// 프레임 윈도우를 화면에 표시한다.
	ShowWindow(hwnd, nCmdShow);
	UpdateWindow(hwnd);

	// 3. 메시지 큐로부터 메시지를 받아와 메시지를 해당 윈도우 프로시저로 보낸다.
	while (GetMessage(&msg, NULL, 0, 0))
	{
		TranslateMessage(&msg);		// 메시지를 번역한다. 
		DispatchMessage(&msg);		// 메시지를 해당 윈도우 프로시저로 보낸다. 
	}
	return static_cast<int>(msg.wParam);
}

LRESULT CALLBACK WndProc(HWND hwnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	HDC hdc;						// 디바이스 컨텍스트
	RECT rect;						// RECT 구조체
	PAINTSTRUCT ps;					// 페인트 구조체
	LPCWSTR szMsg1 = L"I love Window Programming!";		// 윈도우에 출력될 문자열
	LPCWSTR szMsg2 = L"키보드가 눌러졌습니다.";			// 키보드를 눌렀을 때 출력될 문자열
	LPCWSTR szMsg3 = L"키보드가 떼어졌습니다.";			// 키보드를 떼었을 때 출력될 문자열

	// 1. 커널에서 들어온 메시지를 switch 문을 이용하려 처리
	switch (message)
	{
	case WM_CREATE:					// 윈도우 생성 메시지가 온 경우
		break;
	case WM_PAINT:					// 화면에 출력 메시지가 온 경우
		hdc = BeginPaint(hwnd, &ps);
		TextOutW(hdc, 10, 10, szMsg1, lstrlenW(szMsg1));  	// 윈도우에 문자열을 출력
		EndPaint(hwnd, &ps);
		break;
	case WM_KEYDOWN:				// 키보드의 키가 눌린 경우
		hdc = GetDC(hwnd);
		GetClientRect(hwnd, &rect);
		DrawTextW(hdc, szMsg2, lstrlenW(szMsg2), &rect, DT_SINGLELINE | DT_CENTER | DT_VCENTER);
		ReleaseDC(hwnd, hdc);
		break;
	case WM_KEYUP:					// 키보드의 키가 떼어진 경우
		hdc = GetDC(hwnd);
		GetClientRect(hwnd, &rect);
		DrawTextW(hdc, szMsg3, lstrlenW(szMsg3), &rect, DT_SINGLELINE | DT_CENTER | DT_VCENTER);
		ReleaseDC(hwnd, hdc);
		break;
	case WM_LBUTTONDBLCLK:             		// 왼쪽 마우스를 더블 클릭한 경우
		MessageBoxW(hwnd, L"마우스 더블 클릭!", L"마우스 메시지", MB_OK | MB_ICONASTERISK);
		break;
	case WM_DESTROY:				// 프로그램 종료 메시지가 온 경우
		PostQuitMessage(0);
		break;
	default:						// 그 외의 메시지가 온 경우
		return DefWindowProcW(hwnd, message, wParam, lParam);
	}
	return 0;
}

