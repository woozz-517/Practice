"""
전치 행렬 계산
리스트 함축 활용
"""

matrix = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]
print("원래 행렬 = ", matrix)

t = list(map(list, zip(*matrix)))

print("전치 행렬 = ", t)
