
// ChildView.cpp: CChildView 클래스의 구현
//

#include "pch.h"
#include "framework.h"
#include "mfc_0902_ex2.h"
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
	
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	
	// 그리기 메시지에 대해서는 CWnd::OnPaint()를 호출하지 마십시오.
}


void CChildView::OnLButtonDown(UINT nFlags, CPoint point)
{
	//// 파일 열기 실습 교재 07, 06페이지
	//// 생성자에서 바로 파일 여는 방법
	//try {
	//	CFile file(_T("mytest.txt"), CFile::modeReadWrite);
	//}
	//catch (CFileException* e) {
	//	e->ReportError();
	//	e->Delete();
	//}

	//// 객체를 만들고 .Open() 으로 여는 방법
	//CFile file;
	//CFileException e;
	//if (!file.Open(_T("mytest.txt"), CFile::modeReadWrite, &e))
	//	e.ReportError();

	// CFile 지역 객체가 함수 끝에서 소멸
	// 소멸자가 파일을 자동으로 닫음
	CFile file;
	CFileException e;
	if (!file.Open(_T("mytest.txt"), CFile::modeReadWrite, &e)) {
		e.ReportError();
		return;
	}

	//// 직접 닫기
	//CFile file;
	//CFileException e;
	//if (!file.Open(_T("mytest1.txt"), CFile::modeReadWrite
	//	| CFile::modeCreate | CFile::modeNoTruncate, &e)) {
	//	e.ReportError();
	//	return;
	//}
	//file.Close();

	CWnd::OnLButtonDown(nFlags, point);
}