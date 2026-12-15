#pragma once

// CListenSocket 명령 대상

class Cmfc0904ex5Doc;

class CListenSocket : public CSocket
{
public:
	CListenSocket(Cmfc0904ex5Doc* pDoc);
	virtual ~CListenSocket();
	Cmfc0904ex5Doc* m_pDoc;
	virtual void OnAccept(int nErrorCode);
};


