"""
두 번째로 큰 수 찾는 두 가지 방법
"""

# 정렬 후 -2번째 인덱스 출력
list1 = [1, 2, 3, 4, 15, 99]
list1.sort()
print("두 번째로 큰 수 = ", list1[-2])

# max()를 사용하여 가장 큰 수를 remove()한 후 max() 출력
list1 = [1, 2, 3, 4, 15, 99]
list1.remove(max(list1))
print("두 번째로 큰 수 = ", max(list1))
