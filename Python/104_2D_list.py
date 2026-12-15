"""
2차원 리스트의 동적 생성
실제로는 동적으로 2차원리스트를 생성하는 경우가 더 많다.
"""

rows = 3
cols = 5

s = []
for row in range(rows):
    # 대괄호로 반드시 묶어줘야 한다, 안묶으면 1차원 리스트끼리 합쳐진다
    s += [[1]*cols]
print("s = ", s)

# 리스트 함축 버전
s = [([2]*cols) for row in range(rows)]
print("s = ", s)