"""
for문 활용
팩토리얼 계산하기
"""

fac = 1
n = int(input("정수를 입력하세요: "))

for i in range(1, n+1):
    fac *= i

print(f"{n}! = {fac}")