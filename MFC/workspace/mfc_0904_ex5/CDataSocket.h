#pragma once

// CDataSocket 명령 대상

class Cmfc0904ex5Doc;

class CDataSocket : public CSocket
{
public:
	CDataSocket(Cmfc0904ex5Doc* pDoc);
	virtual ~CDataSocket();
	Cmfc0904ex5Doc* m_pDoc;
	virtual void OnReceive(int nErrorCode);
	virtual void OnClose(int nErrorCode);
};


