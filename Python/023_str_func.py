"""
문자열 함수
"""

# count: 문자열에서 특정 문자의 개수 세기
text = "apple apple apple"
print("apple의 개수", text.count("apple"))

# find: 특정 문자의 첫 번째 위치 찾기(찾고자 하는 문자가 없을 때-1을 반환)
text = "apple"
print("처음 나타나는 p의 위치", text.find("p"))
# 찾는 문자가 없을 때 -1 출력
print("찾는 문자 없을 때", text.find("h"))

# index: 특정 문자의 첫 번째 위치 찾기
# (find와 비슷하지만, 찾고자하는 문자가 없을 때 에러 발생하여 프로그램 중단됨)
text = "apple"
print("찾는 문자", text.index("p"))
# 찾는 문자가 없을 때 에러
#print("찾는 문자(에러)", text.index("h"))

# join: 문자열을 다른 문자열로 결합하기
words = ["apple", "banana", "cherry"]   # 리스트
print(", " .join(words))                # ", "로 각 단어 결합

# upper: 모든 문자를 대문자로 변환
text = "apple"
print("모두 대문자로", text.upper())

# lower: 모든 문자를 소문자로 변환
text = "APPLE"
print("모두 소문자로", text.lower())

# lstrip: 문자열의 왼쪽(left) 공백 제거
text = "   apple   "
print("왼쪽 공백 제거", text.lstrip(), "제거")

# rstrip: 문자열의 오른쪽 공백 제거
text = "   apple   "
print("오른쪽 공백 제거", text.rstrip(), "제거")

# strip: 문자열의 양쪽 공백 제거
text = "   apple   "
print("양쪽 공백 제거", text.strip(), "제거")

# replace: 문자열 내 특정 문자를 다른 문자로 바꾸기
text = "I like apple"
print(text.replace("apple", "orange"))

# split: 문자열을 구분자로 나누기
text = "apple,banana,cherry"
print(text.split(","))
# 문자열을 구분자로 나누면 리스트에 담기게 됨 ['apple', 'banana', 'cherry']
