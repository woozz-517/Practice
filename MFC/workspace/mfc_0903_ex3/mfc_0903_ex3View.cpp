
// mfc_0903_ex3View.cpp: Cmfc0903ex3View 클래스의 구현
//

#include "pch.h"
#include "framework.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "mfc_0903_ex3.h"
#endif

#include "mfc_0903_ex3Doc.h"
#include "mfc_0903_ex3View.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Cmfc0903ex3View

IMPLEMENT_DYNCREATE(Cmfc0903ex3View, CFormView)

BEGIN_MESSAGE_MAP(Cmfc0903ex3View, CFormView)
	// 표준 인쇄 명령입니다.
	ON_COMMAND(ID_FILE_PRINT, &CFormView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, &CFormView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, &CFormView::OnFilePrintPreview)
	ON_BN_CLICKED(IDC_BUTTON1, &Cmfc0903ex3View::OnBnClickedButton1)
	ON_EN_MAXTEXT(IDC_MYEDIT, &Cmfc0903ex3View::OnEnMaxtextMyedit)
	ON_EN_CHANGE(IDC_MYEDIT, &Cmfc0903ex3View::OnEnChangeMyedit)
	ON_BN_CLICKED(IDC_RIGHT, &Cmfc0903ex3View::OnBnClickedRight)
	ON_BN_CLICKED(IDC_LEFT, &Cmfc0903ex3View::OnBnClickedLeft)
END_MESSAGE_MAP()

// Cmfc0903ex3View 생성/소멸

Cmfc0903ex3View::Cmfc0903ex3View() noexcept
	: CFormView(IDD_MFC_0903_EX3_FORM)
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

Cmfc0903ex3View::~Cmfc0903ex3View()
{
}

void Cmfc0903ex3View::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_CHECK1, m_checkbox);
	DDX_Control(pDX, IDC_CHECK2, m_3state);
	DDX_Control(pDX, IDC_RADIO1, m_radio1);
	DDX_Control(pDX, IDC_RADIO2, m_radio2);
	DDX_Control(pDX, IDC_MYEDIT, m_edit);
	DDX_Control(pDX, IDC_MYSTATIC, m_static);
	DDX_Control(pDX, IDC_LIST1, m_list1);
	DDX_Control(pDX, IDC_LIST2, m_list2);
}

BOOL Cmfc0903ex3View::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CFormView::PreCreateWindow(cs);
}

void Cmfc0903ex3View::OnInitialUpdate()
{
	CFormView::OnInitialUpdate();
	GetParentFrame()->RecalcLayout();
	ResizeParentToFit();

	// 버튼 컨트롤을 초기화한다.
	m_checkbox.SetCheck(1);
	m_3state.SetCheck(2);
	m_radio2.SetCheck(1);

	// 에딧 컨트롤 초기화 (글자수 20 제한)
	m_edit.SetLimitText(20);

	// 리스트 박스 항목 추가
	m_list1.AddString(_T("사과"));
	m_list1.AddString(_T("딸기"));
	m_list1.AddString(_T("파인애플"));
	m_list1.AddString(_T("복숭아"));
}


// Cmfc0903ex3View 인쇄

BOOL Cmfc0903ex3View::OnPreparePrinting(CPrintInfo* pInfo)
{
	// 기본적인 준비
	return DoPreparePrinting(pInfo);
}

void Cmfc0903ex3View::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄하기 전에 추가 초기화 작업을 추가합니다.
}

void Cmfc0903ex3View::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: 인쇄 후 정리 작업을 추가합니다.
}

void Cmfc0903ex3View::OnPrint(CDC* pDC, CPrintInfo* /*pInfo*/)
{
	// TODO: 여기에 사용자 지정 인쇄 코드를 추가합니다.
}


// Cmfc0903ex3View 진단

#ifdef _DEBUG
void Cmfc0903ex3View::AssertValid() const
{
	CFormView::AssertValid();
}

void Cmfc0903ex3View::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}

Cmfc0903ex3Doc* Cmfc0903ex3View::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(Cmfc0903ex3Doc)));
	return (Cmfc0903ex3Doc*)m_pDocument;
}
#endif //_DEBUG


// Cmfc0903ex3View 메시지 처리기

void Cmfc0903ex3View::OnBnClickedButton1()
{
	int state_checkbox = m_checkbox.GetCheck();
	int state_3state = m_3state.GetCheck();
	int state_radio1 = m_radio1.GetCheck();
	int state_radio2 = m_radio2.GetCheck();

	CString str;
	str.Format(_T("버튼 상태: %d, %d, %d, %d"),
		state_checkbox, state_3state, state_radio1, state_radio2);
	MessageBox(str, _T("Button2 예제"), MB_ICONINFORMATION);
}

void Cmfc0903ex3View::OnEnMaxtextMyedit()
{
	MessageBox(_T("최대 길이 도달!"), _T("오류"), MB_ICONERROR);
}

void Cmfc0903ex3View::OnEnChangeMyedit()
{
	// TODO:  RICHEDIT 컨트롤인 경우, 이 컨트롤은
	// CFormView::OnInitDialog() 함수를 재지정 
	//하고 마스크에 OR 연산하여 설정된 ENM_CHANGE 플래그를 지정하여 CRichEditCtrl().SetEventMask()를 호출하지 않으면
	// ENM_CHANGE가 있으면 마스크에 ORed를 플래그합니다.

	CString str;
	m_edit.GetWindowText(str);
	m_static.SetWindowText(str);

}

void Cmfc0903ex3View::OnBnClickedRight()
{
	int nIndex = m_list1.GetCurSel();
	if (nIndex != LB_ERR) {
		CString str;
		m_list1.GetText(nIndex, str);
		m_list1.DeleteString(nIndex);
		m_list1.SetCurSel(nIndex); // 삭제된 다음 위치의 항목이 자동 선택됨
		m_list2.AddString(str);
		AfxGetMainWnd()->SetWindowText(_T("왼쪽에서 오른쪽으로..."));
	}
}

void Cmfc0903ex3View::OnBnClickedLeft()
{
	int nIndex = m_list2.GetCurSel();
	if (nIndex != LB_ERR) {
		CString str;
		m_list2.GetText(nIndex, str);
		m_list2.DeleteString(nIndex);
		m_list2.SetCurSel(nIndex); // 삭제된 다음 위치의 항목이 자동 선택됨
		m_list1.AddString(str);
		AfxGetMainWnd()->SetWindowText(_T("오른쪽에서 왼쪽으로..."));
	}
}
