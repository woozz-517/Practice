
// mfc_0904_ex5View.cpp: Cmfc0904ex5View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0904_ex5.h"
#endif

#include "mfc_0904_ex5Doc.h"
#include "mfc_0904_ex5View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0904ex5View

IMPLEMENT_DYNCREATE(Cmfc0904ex5View, CEditView)

BEGIN_MESSAGE_MAP(Cmfc0904ex5View, CEditView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CEditView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CEditView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CEditView::OnFilePrintPreview)
END_MESSAGE_MAP()

// Cmfc0904ex5View 생성/소멸

Cmfc0904ex5View::Cmfc0904ex5View() noexcept
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0904ex5View::~Cmfc0904ex5View()
{
}

BOOL Cmfc0904ex5View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	BOOL bPreCreated = CEditView::PreCreateWindow(cs);
	cs.style &= ~(ES_AUTOHSCROLL|WS_HSCROLL);	// 자동 래핑을 사용합니다.

	return bPreCreated;
}


// Cmfc0904ex5View 인쇄

BOOL Cmfc0904ex5View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 CEditView 준비
	return CEditView::OnPreparePrinting(pInfo);
}

void Cmfc0904ex5View::OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo)
{
	// 기본 CEditView 시작 인쇄
	CEditView::OnBeginPrinting(pDC, pInfo);
}

void Cmfc0904ex5View::OnEndPrinting(CDC* pDC, CPrintInfo* pInfo)
{
	// 기본 CEditView 종료 인쇄
	CEditView::OnEndPrinting(pDC, pInfo);
}


// Cmfc0904ex5View 진단

#ifdef _DEBUG
void Cmfc0904ex5View::AssertValid() const
{
	CEditView::AssertValid();
}

void Cmfc0904ex5View::Dump(CDumpContext& dc) const
{
	CEditView::Dump(dc);
}

Cmfc0904ex5Doc* Cmfc0904ex5View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0904ex5Doc)));
	return (Cmfc0904ex5Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0904ex5View 메시지 처리기

void Cmfc0904ex5View::AddMessage(LPCTSTR message)
{
	int len = GetWindowTextLength();
	GetEditCtrl().SetSel(len, len);
	GetEditCtrl().ReplaceSel(message);
}
