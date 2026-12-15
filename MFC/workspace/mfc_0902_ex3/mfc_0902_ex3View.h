
// mfc_0902_ex3View.h: Cmfc0902ex3View 클래스의 인터페이스
//

#pragma once


class Cmfc0902ex3View : public CView
{
protected: // serialization에서만 만들어집니다.
	Cmfc0902ex3View() noexcept;
	DECLARE_DYNCREATE(Cmfc0902ex3View)

// 특성입니다.
public:
	Cmfc0902ex3Doc* GetDocument() const;

// 작업입니다.
public:

// 재정의입니다.
public:
	virtual void OnDraw(CDC* pDC);  // 이 뷰를 그리기 위해 재정의되었습니다.
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
protected:
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);

// 구현입니다.
public:
	virtual ~Cmfc0902ex3View();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// 생성된 메시지 맵 함수
protected:
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
};

#ifndef _DEBUG  // mfc_0902_ex3View.cpp의 디버그 버전
inline Cmfc0902ex3Doc* Cmfc0902ex3View::GetDocument() const
   { return reinterpret_cast<Cmfc0902ex3Doc*>(m_pDocument); }
#endif

