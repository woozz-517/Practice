"""
연습문제 1 축구게임
난수를 이용하여 간단한 축구게임을 작성하여보자. 사용자가 컴퓨터를 상대로
페날티킥을 한다고 생각하자. 사용자는 다음의 3가지 영역중에서 하나를 선택하여
페날티킥을한다. 컴퓨터도 난수를 생성하여 3개의 영역중에서 하나를 수비한다.
"""

from random import randint

while True:
    goalkeeper = randint(1, 3)
    user = int(input("어디를 수비하시겠어요? (왼쪽: 1, 중앙: 2, 오른쪽: 3, 종료: 5)"))

    if user == 5:
        print("종료합니다.\n")
        break

    if user != goalkeeper:
        print("패널티킥이 성공하였습니다.\n")
    else:
        print("패널티킥이 실패하였습니다.\n")