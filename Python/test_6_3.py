"""
연습문제: 리스트로 스택 흉내내기
스택(FILO)은 데이터 구조 중의 하나로서 데이터를 추가한 순서와 삭제하는 순서가
완전히 반대인 데이터구조이다. 파이썬에는 내장 스택 유형이 없지만,
스택을 리스트로 구현할 수 있다.
"""

fruits = []

for i in range(3):
    fruits.append(input("과일을 입력하시오: "))

# for fruit in fruits[::-1]:
#     print(fruit)

while fruits:
    print(fruits.pop())