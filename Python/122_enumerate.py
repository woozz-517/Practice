"""
enumerate() : 요소의 인덱스 값이 필요한 경우에 사용
리스트의 인덱스와 값을 "튜플"로 분리
"""

# index 와 value는 각각 int, str 자료형
fruits = ["apple", "banana", "grape"]
for index, value in enumerate(fruits):
    print(index, value)

for item in enumerate(fruits):
    print(type(item))