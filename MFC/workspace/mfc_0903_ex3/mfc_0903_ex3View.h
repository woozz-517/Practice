
// mfc_0903_ex3View.h: Cmfc0903ex3View 클래스의 인터페이스
//

#pragma once


class Cmfc0903ex3View : public CFormView
{
protected: // serialization에서만 만들어집니다.
	Cmfc0903ex3View() noexcept;
	DECLARE_DYNCREATE(Cmfc0903ex3View)

public:
#ifdef AFX_DESIGN_TIME
	enum{ IDD = IDD_MFC_0903_EX3_FORM };
#endif

// 특성입니다.
public:
	Cmfc0903ex3Doc* GetDocument() const;

// 작업입니다.
public:

// 재정의입니다.
public:
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual void OnInitialUpdate(); // 생성 후 처음 호출되었습니다.
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnPrint(CDC* pDC, CPrintInfo* pInfo);

// 구현입니다.
public:
	virtual ~Cmfc0903ex3View();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// 생성된 메시지 맵 함수
protected:
	DECLARE_MESSAGE_MAP()
public:
	CButton m_checkbox;
	CButton m_3state;
	CButton m_radio1;
	CButton m_radio2;
	afx_msg void OnBnClickedButton1();
	CEdit m_edit;
	afx_msg void OnEnMaxtextMyedit();
	afx_msg void OnEnChangeMyedit();
	CStatic m_static;
	CListBox m_list1;
	CListBox m_list2;
	afx_msg void OnBnClickedRight();
	afx_msg void OnBnClickedLeft();
};

#ifndef _DEBUG  // mfc_0903_ex3View.cpp의 디버그 버전
inline Cmfc0903ex3Doc* Cmfc0903ex3View::GetDocument() const
   { return reinterpret_cast<Cmfc0903ex3Doc*>(m_pDocument); }
#endif

