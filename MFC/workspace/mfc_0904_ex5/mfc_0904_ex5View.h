
// mfc_0904_ex5View.h: Cmfc0904ex5View 클래스의 인터페이스
//

#pragma once
class Cmfc0904ex5Doc;

class Cmfc0904ex5View : public CEditView
{
protected: // serialization에서만 만들어집니다.
	Cmfc0904ex5View() noexcept;
	DECLARE_DYNCREATE(Cmfc0904ex5View)

// 특성입니다.
public:
	Cmfc0904ex5Doc* GetDocument() const;

// 작업입니다.
public:

// 재정의입니다.
public:
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
protected:
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);

// 구현입니다.
public:
	virtual ~Cmfc0904ex5View();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// 생성된 메시지 맵 함수
protected:
	DECLARE_MESSAGE_MAP()
public:
	void AddMessage(LPCTSTR message);
};

#ifndef _DEBUG  // mfc_0904_ex5View.cpp의 디버그 버전
inline Cmfc0904ex5Doc* Cmfc0904ex5View::GetDocument() const
   { return reinterpret_cast<Cmfc0904ex5Doc*>(m_pDocument); }
#endif

