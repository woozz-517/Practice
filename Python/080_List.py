"""
리스트로 반복문 사용하는법 2가지
"""

# 리스트의 길이를 반복하고 인덱스 사용
temps = [28, 31, 33, 35, 27, 26, 25]
for i in range(len(temps)):
    print(temps[i], end=", ")

print()

# 리스트의 요소를 하나하나 변수에 넣어서 사용(foreach 처럼)
temps = [28, 31, 33, 35, 27, 26, 25]
for element in temps:
    print(element, end=", ")
