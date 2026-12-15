"""
while문 활용
투자금이 2배가 되는데 걸리는 시간
"""

TARGET = 2000
money = 1000
year = 0
rate = 0.04

while money < TARGET:
    money += money * rate
    year += 1

print(str(year) + "년")