"""
else가 있는 while 루프
"""

i = 0

while i < 3:
    print("루프 안쪽")
    i += 1
else:                       # while이 거짓(false)가 되면 실행됨
    print("else 부분")       # break 사용시 else가 실행 안될 수 있음