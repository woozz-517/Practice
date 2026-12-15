"""
순환호출 == 재귀함수
팩토리얼 구하기
"""


def factorial(n):
    if n == 1:
        return 1
    else:
        return n * factorial(n - 1)


n = int(input("정수를 입력하시오: "))
print(f"{n}! = {factorial(n)}")
