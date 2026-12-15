
// mfc_0903_ex1View.cpp: Cmfc0903ex1View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0903_ex1.h"
#endif

#include "mfc_0903_ex1Doc.h"
#include "mfc_0903_ex1View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0903ex1View

IMPLEMENT_DYNCREATE(Cmfc0903ex1View, CView)

BEGIN_MESSAGE_MAP(Cmfc0903ex1View, CView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CView::OnFilePrintPreview)
	ON_WM_CHAR()
END_MESSAGE_MAP()

// Cmfc0903ex1View 생성/소멸

Cmfc0903ex1View::Cmfc0903ex1View() noexcept
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0903ex1View::~Cmfc0903ex1View()
{
}

BOOL Cmfc0903ex1View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CView::PreCreateWindow(cs);
}

// Cmfc0903ex1View 그리기

void Cmfc0903ex1View::OnDraw(CDC* pDC)
{
	Cmfc0903ex1Doc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);
	if (!pDoc)
		return;

	// 화면 출력용 폰트를 선택한다.
	CFont font;
	font.CreateFont(30, 0, 0, 0, 0, pDoc->m_bItalic,
		pDoc->m_bUnderline, 0, 0, 0, 0, 0, 0, _T("궁서"));
	pDC->SelectObject(&font);

	// 현재까지 입력된 글자를 화면에 출력한다.
	CRect rect;
	GetClientRect(&rect);
	pDC->DrawText(pDoc->m_str.GetData(),
		pDoc->m_str.GetSize(), &rect, DT_LEFT);
}


// Cmfc0903ex1View 인쇄

BOOL Cmfc0903ex1View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 준비
	return DoPreparePrinting(pInfo);
}

void Cmfc0903ex1View::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄하기 전에 추가 초기화 작업을 추가합니다.
}

void Cmfc0903ex1View::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄 후 정리 작업을 추가합니다.
}


// Cmfc0903ex1View 진단

#ifdef _DEBUG
void Cmfc0903ex1View::AssertValid() const
{
	CView::AssertValid();
}

void Cmfc0903ex1View::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

Cmfc0903ex1Doc* Cmfc0903ex1View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0903ex1Doc)));
	return (Cmfc0903ex1Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0903ex1View 메시지 처리기

void Cmfc0903ex1View::OnChar(UINT nChar, UINT nRepCnt, UINT nFlags)
{
	Cmfc0903ex1Doc* pDoc = GetDocument();

	// [Backspace] 입력 시 맨 마지막 글자를 삭제한다.
	if (nChar == _T('\b')) {
		if (pDoc->m_str.GetSize() > 0)
			pDoc->m_str.RemoveAt(pDoc->m_str.GetSize() - 1);
	}
	// 그 밖의 경우에는 동적 배열에 글자를 추가한다.
	else {
		pDoc->m_str.Add(nChar);
	}

	// 데이터가 수정되었음을 도큐먼트 객체에 알린다.
	pDoc->SetModifiedFlag();

	// 뷰의 화면을 갱신한다.
	Invalidate();


	CView::OnChar(nChar, nRepCnt, nFlags);
}
