"""
리스트로 튜플 생성 - tuple() 생성자 활용
tuple() : 튜플 객체를 생성하는 생성자 함수이다.

튜플로 리스트 생성 - list() 생성자 활용
list() : 리스트를 생성하는 생성자 함수이다.
"""

# 리스트로 튜플 생성
myList = [1, 2, 3, 4]
myTuple = tuple(myList)
print(myTuple)
print(type(myTuple))

# 튜플로 리스트 생성
myTuple = (1, 2, 3, 4)
myList = list(myTuple)
print(myList)
print(type(myList))