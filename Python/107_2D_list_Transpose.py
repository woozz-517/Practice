"""
전치 행렬 계산
전치 행렬 : 행(row)과 열(column)을 서로 바꾼 행렬
"""

transposed = []
matrix = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]

print("원래 행렬 = ", matrix)

# 열의 개수만큼 반복
for i in range(len(matrix[0])):
    transposed_row = []
    
    for row in matrix:
        transposed_row.append(row[i])

    transposed.append(transposed_row)

print("전치 행렬 = ", transposed)
