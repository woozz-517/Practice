"""
while + 형식 지정 문자열 활용
십구단 출력
"""

dan = int(input("원하는 단은? "))
i = 1

while i < 20:
    print("%d * %d = %d" % (dan, i, dan * i))
    i += 1
