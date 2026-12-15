
// mfc_0902_ex3View.cpp: Cmfc0902ex3View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0902_ex3.h"
#endif

#include "mfc_0902_ex3Doc.h"
#include "mfc_0902_ex3View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0902ex3View

IMPLEMENT_DYNCREATE(Cmfc0902ex3View, CView)

BEGIN_MESSAGE_MAP(Cmfc0902ex3View, CView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CView::OnFilePrintPreview)
	ON_WM_LBUTTONDOWN()
	ON_WM_RBUTTONDOWN()
END_MESSAGE_MAP()

// Cmfc0902ex3View 생성/소멸

Cmfc0902ex3View::Cmfc0902ex3View() noexcept
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0902ex3View::~Cmfc0902ex3View()
{
}

BOOL Cmfc0902ex3View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CView::PreCreateWindow(cs);
}

// Cmfc0902ex3View 그리기

void Cmfc0902ex3View::OnDraw(CDC* pDC)
{
	Cmfc0902ex3Doc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	if (!pDoc)
		return;

	pDC->SetMapMode(MM_LOMETRIC);
	pDC->Rectangle(50, -50, 350, -350);
	pDC->Ellipse(500, -50, 800, -350);

}


// Cmfc0902ex3View 인쇄

BOOL Cmfc0902ex3View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 준비
	return DoPreparePrinting(pInfo);
}

void Cmfc0902ex3View::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄하기 전에 추가 초기화 작업을 추가합니다.
}

void Cmfc0902ex3View::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄 후 정리 작업을 추가합니다.
}


// Cmfc0902ex3View 진단

#ifdef _DEBUG
void Cmfc0902ex3View::AssertValid() const
{
	CView::AssertValid();
}

void Cmfc0902ex3View::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

Cmfc0902ex3Doc* Cmfc0902ex3View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0902ex3Doc)));
	return (Cmfc0902ex3Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0902ex3View 메시지 처리기

void Cmfc0902ex3View::OnLButtonDown(UINT nFlags, CPoint point)
{
	// 직렬화 교재 07, 46페이지
	CFile file;
	CFileException e;
	if (!file.Open(_T("mytest.dat"), CFile::modeWrite | CFile::modeCreate, &e)) {
		e.ReportError();
		return;
	}

	double a = 1.23;
	double b = 4.56;
	CArchive ar(&file, CArchive::store);
	ar << a << b;


	CView::OnLButtonDown(nFlags, point);
}

void Cmfc0902ex3View::OnRButtonDown(UINT nFlags, CPoint point)
{
	// 직렬화 교재 07, 47페이지
	CFile file;
	CFileException e;
	if (!file.Open(_T("mytest.dat"), CFile::modeRead, &e)) {
		e.ReportError();
		return;
	}

	double a, b;
	CArchive ar(&file, CArchive::load);
	ar >> a >> b;

	TRACE(_T("a = %f, b = %f\n"), a, b);

	CView::OnRButtonDown(nFlags, point);
}
