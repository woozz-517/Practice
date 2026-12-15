"""
튜플 추가 연산
다른 튜플과 합치는 것은 가능(+=연산자 사용)
기존의 튜플이 변경되는 것이 아니고 새로운 튜플이 생성되어 반환됨
"""

fruits = ("apple", "banana", "grape")
print(fruits)
print(id(fruits))

fruits += ("pear", "kiwi")

print(id(fruits))
print(fruits)

print()
# 리스트에 튜플을 더하면 리스트가 됨
numbers = [10, 20, 30]

print(id(numbers))
numbers += (40, 50)

# 리스트에 흡수되어 주소값도 같음(리스트는 가변 시퀀스)
print(id(numbers))
print(numbers)
print(type(numbers))

print()
# 튜플에 리스트를 더하면 오류 발생
numbers = (10, 20, 30)
#numbers += [40, 50]
print(numbers)
print(type(numbers))