"""
튜플(tuple)은 리스트와 아주 유사하지만 리스트와는 다르게 튜플은 변경이 불가능함
불변 시퀀스
"""

# 요소가 하나뿐인 튜플
single_tuple = ("apple",)
print(single_tuple)
print(type(single_tuple))

print()

# 소괄호를 사용해도 str 자료형으로 생성됨, 쉼표가 핵심
no_tuple = ("apple")
print(no_tuple)
print(type(no_tuple))

print()

# 시퀀스기 때문에 인덱스로 접근 가능
fruits = ("apple", "banana", "grape")
print(fruits[1])

print()

# 불변 시퀀스기 때문에 요소의 값 변경 불가 -> 에러 발생
#fruits[1] = "pear"
print(fruits[1])