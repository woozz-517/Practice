"""
리스트 함축
sum()활용 누적값 리스트 만들기
파이썬에서 sum()은 라이브러리 함수
"""

list1 = [10, 20, 30, 40, 50]

list2 = [sum(list1[0:i+1]) for i in range(len(list1))]

print(list1)
print(list2)