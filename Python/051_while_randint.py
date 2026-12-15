"""
while + randint 활용
랜덤 산수 문제 발생기 (오답일 때 까지)
"""

from random import randint

flag = True
count = 0

while flag:
    x = randint(1, 100)
    y = randint(1, 100)

    answer = int(input(f"{x} + {y} = "))

    if answer == x + y:
        print("참 잘했어요!")
        count += 1
    else:
        print(f"오답, 정답 횟수: {count}")
        flag = False
