"""
문자열은 불변 객체
C언어의 문자열 상수 개념 비슷하게 생각
"""

# 문자열은 불변 객체이기 때문에 값을 대입으로 수정하려고 하면 오류 발생
word = "abcdef"
#word[0] = "A"           # TypeError

# 불변 객체이기 때문에 word의 메모리 주소를 보면 새로 만들어진 객체라는것 확인
print(id(word))
word = "A" + word[1:]
print(id(word))
print(word)
