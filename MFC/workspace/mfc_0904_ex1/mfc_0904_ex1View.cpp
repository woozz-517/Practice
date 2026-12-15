
// mfc_0904_ex1View.cpp: Cmfc0904ex1View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0904_ex1.h"
#endif

#include "mfc_0904_ex1Doc.h"
#include "mfc_0904_ex1View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0904ex1View

IMPLEMENT_DYNCREATE(Cmfc0904ex1View, CFormView)

BEGIN_MESSAGE_MAP(Cmfc0904ex1View, CFormView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CFormView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CFormView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CFormView::OnFilePrintPreview)
	ON_NOTIFY(TCN_SELCHANGE, IDC_TAB1, &Cmfc0904ex1View::OnTcnSelchangeTab1)
	ON_WM_LBUTTONDOWN()
	ON_WM_TIMER()
END_MESSAGE_MAP()

// Cmfc0904ex1View 생성/소멸

Cmfc0904ex1View::Cmfc0904ex1View() noexcept
	: CFormView(IDD_MFC_0904_EX1_FORM)
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0904ex1View::~Cmfc0904ex1View()
{
}

void Cmfc0904ex1View::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_TAB1, m_tab);
	DDX_Control(pDX, IDC_EDIT4, m_edit);


}

BOOL Cmfc0904ex1View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CFormView::PreCreateWindow(cs);
}

void Cmfc0904ex1View::OnInitialUpdate()
{
	CFormView::OnInitialUpdate();
	GetParentFrame()->RecalcLayout();
	ResizeParentToFit();

	// 탭 컨트롤에 사용할 이미지 리스트를 설정한다.
	CImageList m_il;
	m_il.Create(IDB_BITMAP1, 16, 1, RGB(255, 255, 255));
	m_tab.SetImageList(&m_il);
	m_il.Detach();

	// 탭을 세 개 추가한다.
	m_tab.InsertItem(0, _T("Tab #0"), 0);
	m_tab.InsertItem(1, _T("Tab #1"), 0);
	m_tab.InsertItem(2, _T("Tab #2"), 0);

	// 두 번째 탭이 선택된 상태로 시작한다.
	m_tab.SetCurSel(1);
	m_edit.SetWindowText(_T("Tab #1 선택됨"));
}


// Cmfc0904ex1View 인쇄

BOOL Cmfc0904ex1View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 준비
	return DoPreparePrinting(pInfo);
}

void Cmfc0904ex1View::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄하기 전에 추가 초기화 작업을 추가합니다.
}

void Cmfc0904ex1View::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄 후 정리 작업을 추가합니다.
}

void Cmfc0904ex1View::OnPrint(CDC* pDC, CPrintInfo* /*pInfo*/)
{
	// TODO: 여기에 사용자 지정 인쇄 코드를 추가합니다.
}


// Cmfc0904ex1View 진단

#ifdef _DEBUG
void Cmfc0904ex1View::AssertValid() const
{
	CFormView::AssertValid();
}

void Cmfc0904ex1View::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}

Cmfc0904ex1Doc* Cmfc0904ex1View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0904ex1Doc)));
	return (Cmfc0904ex1Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0904ex1View 메시지 처리기

void Cmfc0904ex1View::OnTcnSelchangeTab1(NMHDR* pNMHDR, LRESULT* pResult)
{
	int nIndex = m_tab.GetCurSel();
	CString str;
	str.Format(_T("Tab #%d 선택됨"), nIndex);
	m_edit.SetWindowText(str);

	*pResult = 0;
}

void Cmfc0904ex1View::OnLButtonDown(UINT nFlags, CPoint point)
{
	if (bNowProgress == FALSE) {
		bNowProgress = TRUE;
		m_progress.SetRange(0, 30); // 값의 범위를 설정한다.
		m_progress.SetPos(0); // 현재 위치를 설정한다.
		SetTimer(100, 50, NULL); // ID가 100인 타이머를 생성한다.
	}

	CFormView::OnLButtonDown(nFlags, point);
}

void Cmfc0904ex1View::OnTimer(UINT_PTR nIDEvent)
{
	if (nIDEvent == 100) { // 타이머 ID가 100인 경우만 처리한다.
		if (m_progress.GetPos() < 30)
			m_progress.OffsetPos(1); // 현재 위치를 1씩 증가한다.
		else {
			KillTimer(nIDEvent); // 타이머를 파괴한다.
			bNowProgress = FALSE;
		}
	}

	CFormView::OnTimer(nIDEvent);
}
