"""
세트의 연산 함수
sorted() : 세트에 사용시 정렬된 "리스트"를 반환
            정렬된 세트를 반환하는것이 아님
"""

fruits = {"apple", "grape", "banana"}
for x in sorted(fruits):
    print(x, end=" ")

print(fruits)