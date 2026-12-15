"""
random모듈 randrange()함수
동전 던지기 게임
"""

from random import randrange

print("동전 던지기 게임을 시작합니다.")

coin = randrange(2)

if coin == 0:
    print("앞면입니다.")
else:
    print("뒷면입니다.")

print("게임이 종료되었습니다.")
