"""
문자열 메서드: 문자 판별
"""

s1 = "Hello"
s2 = "12345"
s3 = "Hello123"
s4 = "\t"
s5 = "Hello World"
s6 = "list"
s7 = "HELLO"
s8 = "hello"

print(s1.isalpha())             # True : 글자(알파벳)로만?
print(s2.isdigit())             # True : 숫자문자로만?
print(s3.isalnum())             # True : 글자+숫자로만? (공백/특수문자X)
print(s4.isspace())             # True : 공백문자로만?
print(s5.istitle())             # True : 단어 첫글자들이 대문자 형태인가?
print(s6.isidentifier())        # True : 변수이름으로 쓸수있는 형태인가?
print(s7.isupper())             # True : 영문이 모두 대문자인가?
print(s8.islower())             # True : 영문이 모두 소문자인가?
