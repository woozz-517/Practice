"""
회문(palindrome): 앞으로 읽으나 뒤로 읽으나 동일한 문장이다.
ex. mom, civic, 토마토, 기러기
"""

s = input("문자열을 입력하시오: ")

# 새로운 변수에 문자열 거꾸로 대입
s1 = s[::-1]

if s == s1:
    print("회문입니다.")
else:
    print("회문이 아닙니다.")