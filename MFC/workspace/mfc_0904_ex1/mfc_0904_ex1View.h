
// mfc_0904_ex1View.h: Cmfc0904ex1View 클래스의 인터페이스
//

#pragma once


class Cmfc0904ex1View : public CFormView
{
protected: // serialization에서만 만들어집니다.
	Cmfc0904ex1View() noexcept;
	DECLARE_DYNCREATE(Cmfc0904ex1View)

public:
#ifdef AFX_DESIGN_TIME
	enum{ IDD = IDD_MFC_0904_EX1_FORM };
#endif

// 특성입니다.
public:
	Cmfc0904ex1Doc* GetDocument() const;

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
	virtual ~Cmfc0904ex1View();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// 생성된 메시지 맵 함수
protected:
	DECLARE_MESSAGE_MAP()
public:
	CTabCtrl m_tab;
	CEdit m_edit;
	afx_msg void OnTcnSelchangeTab1(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnTimer(UINT_PTR nIDEvent);
};

#ifndef _DEBUG  // mfc_0904_ex1View.cpp의 디버그 버전
inline Cmfc0904ex1Doc* Cmfc0904ex1View::GetDocument() const
   { return reinterpret_cast<Cmfc0904ex1Doc*>(m_pDocument); }
#endif

