"""
연습문제4: 주사위 합이 6이 되는 경우
주사위 2개를 던졌을 때, 합이 6이 되는 경우를 전부 출력하여 보자.
"""

first_dice = range(1, 7)
second_dice = range(1, 7)

for i in first_dice:
    for j in second_dice:
        if i + j == 6:
            print(f"첫 번째 주사위={i} 두 번째 주사위={j}")