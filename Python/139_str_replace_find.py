"""
find(sub) : 왼쪽부터 찾아 인덱스 반환, 없으면 -1
rfind(sub) : 오른쪽(마지막)부터 찾아 인덱스 반환, 없으면 -1
replace("com", "co.kr") : 문자열에서 "com"을 "co.kr"로 변환
"""

s = "www.naver.com"
s = s.replace("com", "co.kr")
print(s)
print(s.find(".kr"))
print()

t = s.rfind("A")
print(t)
t = s.rfind("n")
print(t)
print()

a = s.count(".")
print(a)
