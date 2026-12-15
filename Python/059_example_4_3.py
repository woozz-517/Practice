"""
연습문제3 : 숫자 맞추기 게임
이 예제는 프로그램이 가지고 있는 정수를 사용자가 알아맞히는 게임이다. 사용자가 
답을 제시하면 프로그램은 자신이 저장한 정수와 비교하여 제시된 정수가 더 높은지 
낮은지만을 알려준다.
"""

from random import randint

random_value = randint(1, 100)
count = 0

print("1부터 100 사이의 숫자를 맞추시오")
while True:
    user = int(input("숫자를 입력하세요: "))
    count +=1

    if user > random_value:
        print("너무 높음!\n")
    elif user < random_value:
        print("너무 낮음!\n")
    else:
        print(f"축하합니다. 시도횟수={count}")
        break
