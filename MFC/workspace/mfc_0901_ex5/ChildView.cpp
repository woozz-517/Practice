
// ChildView.cpp: CChildView 클래스의 구현
//

#include "pch.h"
#include "framework.h"
#include "mfc_0901_ex5.h"
#include "ChildView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CChildView

CChildView::CChildView()
{
}

CChildView::~CChildView()
{
}


BEGIN_MESSAGE_MAP(CChildView, CWnd)
	ON_WM_PAINT()
END_MESSAGE_MAP()



// CChildView 메시지 처리기

BOOL CChildView::PreCreateWindow(CREATESTRUCT& cs) 
{
	if (!CWnd::PreCreateWindow(cs))
		return FALSE;

	cs.dwExStyle |= WS_EX_CLIENTEDGE;
	cs.style &= ~WS_BORDER;
	cs.lpszClass = AfxRegisterWndClass(CS_HREDRAW|CS_VREDRAW|CS_DBLCLKS, 
		::LoadCursor(nullptr, IDC_ARROW), reinterpret_cast<HBRUSH>(COLOR_WINDOW+1), nullptr);

	return TRUE;
}

void CChildView::OnPaint() 
{
	CPaintDC dc(this); // 그리기를 위한 디바이스 컨텍스트입니다.
	
	// 실습 4-14 비트맵 출력하기
	//CBitmap bitmap;
	//bitmap.LoadBitmap(IDB_BITMAP1);
	//BITMAP bmpinfo;
	//bitmap.GetBitmap(&bmpinfo);

	//// 메모리 DC를 만든 후 비트맵을 선택해 넣는다.
	//CDC dcmem;
	//dcmem.CreateCompatibleDC(&dc);
	//dcmem.SelectObject(&bitmap);

	//// 비트맵을 화면에 출력한다.
	//dc.BitBlt(10, 10, bmpinfo.bmWidth, bmpinfo.bmHeight,
	//	&dcmem, 0, 0, SRCCOPY);
	//dc.StretchBlt(10, 100, bmpinfo.bmWidth * 4, bmpinfo.bmHeight * 2,
	//	&dcmem, 0, 0, bmpinfo.bmWidth, bmpinfo.bmHeight, SRCCOPY);

	//// 메모리 DC에 그림을 그린 후 다시 화면에 출력한다.
	//dcmem.Rectangle(5, 5, 15, 15);
	//dc.BitBlt(350, 10, bmpinfo.bmWidth, bmpinfo.bmHeight,
	//	&dcmem, 0, 0, SRCCOPY);
	//dc.StretchBlt(350, 100, bmpinfo.bmWidth * 4, bmpinfo.bmHeight * 2,
	//	&dcmem, 0, 0, bmpinfo.bmWidth, bmpinfo.bmHeight, SRCCOPY);

	// 리전 109페이지
	CRgn rgn1, rgn2, rgn3;
	rgn1.CreateRectRgn(0, 0, 1, 1);		// 임의로 만든 리전
	rgn2.CreateRectRgn(10, 10, 100, 100);
	rgn3.CreateEllipticRgn(50, 50, 200, 200);
	rgn1.CombineRgn(&rgn2, &rgn3, RGN_XOR);
	CBrush brush(RGB(0, 0, 255));
	dc.FillRgn(&rgn1, &brush);
	
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	
	// 그리기 메시지에 대해서는 CWnd::OnPaint()를 호출하지 마십시오.
}

