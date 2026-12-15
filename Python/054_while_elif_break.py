"""
while + elif + break 활용
"""

while True:
    light = input("신호등 색상을 입력하세요: ")

    if light == "red":
        print("멈춤")
    elif light == "yellow":
        print("일단 멈춤")
    elif light == 'green':
        break
    else:
        print("잘못 입력")
        print("one of red, yellow or green")

print("전진")