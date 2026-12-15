"""
리스트 함축 - list comprehension (리스트 컴프리핸션)
"""

# 함축 전(원래 쓰던 방식)
square = []
for i in range(10):
    if i % 2 == 0:
        square.append(i * i)
print(square)

# 리스트 함축 후
square = [i * i for i in range(10) if i % 2 == 0]
print(square)
