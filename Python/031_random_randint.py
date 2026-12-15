"""
random.randint()
랜덤 산수 문제 출제 프로그램
"""

from random import randint

while True:
    # 1 ~ 100까지 난수 발생(파이썬은 끝번호 포함)
    x = randint(1, 100)
    y = randint(1, 100)

    answer = int(input(f"{x} + {y} = "))

    flag = answer == (x + y)

    if flag:
        print("정답입니다")
    else:
        print("오답입니다")
        break