
// mfc_0903_ex1View.h: Cmfc0903ex1View 클래스의 인터페이스
//

#pragma once


class Cmfc0903ex1View : public CView
{
protected: // serialization에서만 만들어집니다.
	Cmfc0903ex1View() noexcept;
	DECLARE_DYNCREATE(Cmfc0903ex1View)

// 특성입니다.
public:
	Cmfc0903ex1Doc* GetDocument() const;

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
	virtual ~Cmfc0903ex1View();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// 생성된 메시지 맵 함수
protected:
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnChar(UINT nChar, UINT nRepCnt, UINT nFlags);
};

#ifndef _DEBUG  // mfc_0903_ex1View.cpp의 디버그 버전
inline Cmfc0903ex1Doc* Cmfc0903ex1View::GetDocument() const
   { return reinterpret_cast<Cmfc0903ex1Doc*>(m_pDocument); }
#endif

