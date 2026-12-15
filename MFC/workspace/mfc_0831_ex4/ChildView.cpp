
// ChildView.cpp: CChildView 클래스의 구현
//

#include "pch.h"
#include "framework.h"
#include "mfc_0831_ex4.h"
#include "ChildView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif




// CChildView

CChildView::CChildView()
{
	// 확장 메타파일 객체를 생성하고 초기화한다.
	CMetaFileDC dc;
	dc.CreateEnhanced(NULL, NULL, NULL, NULL);

	// 멤버 함수를 호출하여 출력한다.
	dc.Rectangle(0, 0, 10, 10);
	dc.Ellipse(1, 1, 9, 9);

	// 확장 메타파일 핸들을 얻는다.
	m_hmf = dc.CloseEnhanced();
}

CChildView::~CChildView()
{
	// 확장 메타파일을 삭제한다.
	::DeleteEnhMetaFile(m_hmf);
}


BEGIN_MESSAGE_MAP(CChildView, CWnd)
	ON_WM_PAINT()
	ON_WM_RBUTTONDOWN()
	ON_WM_LBUTTONDOWN()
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
	
	//// 1. 컬러 점 찍기
	//for (int x = 0; x < 256; x++)
	//	for (int y = 0; y < 256; y++)
	//		dc.SetPixelV(x, y, RGB(x, y, 0));

	//// 클라이언트 영역의 좌표를 얻는다
	//CRect rect;
	//GetClientRect(&rect);

	//// 수평선과 수직선을 그린다.
	//dc.MoveTo(0, rect.bottom / 2);
	//dc.LineTo(rect.right, rect.bottom / 2);
	//dc.MoveTo(rect.right / 2, 0);
	//dc.LineTo(rect.right / 2, rect.bottom);

	//// 2. 마름모꼴을 그린다.
	//POINT points[] = { {rect.right / 2,0}, {rect.right, rect.bottom / 2},
	//	{rect.right / 2, rect.bottom}, { 0, rect.bottom / 2}, {rect.right / 2, 0 } };
	//dc.Polyline(points, 5);

	// 3. 텍스트 출력하기
	CRect rect;
	GetClientRect(&rect);

	dc.SetTextColor(RGB(255, 0, 0, ));
	dc.SetBkColor(RGB(255, 255, 0));
	dc.DrawText(CString("DrawText 함수를 연습합니다. [1]"), &rect, 0);
	dc.DrawText(CString("DrawText 함수를 연습합니다. [2]"), &rect,
		DT_CENTER | DT_VCENTER | DT_SINGLELINE);

	dc.SetTextAlign(TA_CENTER);
	dc.SetTextColor(RGB(0, 0, 255));
	dc.SetBkColor(RGB(0, 255, 0));
	dc.TextOut(rect.right / 2, 3 * rect.bottom / 4,
		CString("TextOut 함수를 연습합니다."));

	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	
	// 그리기 메시지에 대해서는 CWnd::OnPaint()를 호출하지 마십시오.
}


void CChildView::OnRButtonDown(UINT nFlags, CPoint point)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.

	CWnd::OnRButtonDown(nFlags, point);

	CClientDC dc(this);
	CRect rect(point.x - 20, point.y - 20, point.x + 20, point.y + 20);
	dc.PlayMetaFile(m_hmf, &rect);
}

void CChildView::OnLButtonDown(UINT nFlags, CPoint point)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.

	CWnd::OnLButtonDown(nFlags, point);

	CClientDC dc(this);
	CRect rect(point.x - 50, point.y - 20, point.x + 50, point.y + 20);
	dc.PlayMetaFile(m_hmf, &rect);
}
