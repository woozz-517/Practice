
// mfc_0903_ex6View.cpp: Cmfc0903ex6View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0903_ex6.h"
#endif

#include "mfc_0903_ex6Doc.h"
#include "mfc_0903_ex6View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0903ex6View

IMPLEMENT_DYNCREATE(Cmfc0903ex6View, CView)

BEGIN_MESSAGE_MAP(Cmfc0903ex6View, CView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CView::OnFilePrintPreview)
	ON_WM_LBUTTONDOWN()
END_MESSAGE_MAP()

// Cmfc0903ex6View 생성/소멸

Cmfc0903ex6View::Cmfc0903ex6View() noexcept
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0903ex6View::~Cmfc0903ex6View()
{
}

BOOL Cmfc0903ex6View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CView::PreCreateWindow(cs);
}

// Cmfc0903ex6View 그리기

void Cmfc0903ex6View::OnDraw(CDC* pDC)
{
	Cmfc0903ex6Doc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	if (!pDoc)
		return;

	pDC->SelectStockObject(LTGRAY_BRUSH);
	for (int i = 0; i < pDoc->m_points.GetSize(); i++) {
		pDC->Ellipse(pDoc->m_points[i].x - 20, pDoc->m_points[i].y - 20,
			pDoc->m_points[i].x + 20, pDoc->m_points[i].y + 20);
	}
}


// Cmfc0903ex6View 인쇄

BOOL Cmfc0903ex6View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 준비
	return DoPreparePrinting(pInfo);
}

void Cmfc0903ex6View::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄하기 전에 추가 초기화 작업을 추가합니다.
}

void Cmfc0903ex6View::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄 후 정리 작업을 추가합니다.
}


// Cmfc0903ex6View 진단

#ifdef _DEBUG
void Cmfc0903ex6View::AssertValid() const
{
	CView::AssertValid();
}

void Cmfc0903ex6View::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

Cmfc0903ex6Doc* Cmfc0903ex6View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0903ex6Doc)));
	return (Cmfc0903ex6Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0903ex6View 메시지 처리기

void Cmfc0903ex6View::OnLButtonDown(UINT nFlags, CPoint point)
{
	Cmfc0903ex6Doc* pDoc = GetDocument();
	pDoc->m_points.Add(point);
	pDoc->UpdateAllViews(NULL);

	CView::OnLButtonDown(nFlags, point);
}
