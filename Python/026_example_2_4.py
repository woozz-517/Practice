"""
연습문제2: 자동 판매기 프로그램
"""

price = int(input("물건값을 입력하시오: "))

one_thousand = int(input("1000원 지폐 개수: "))
five_hundred = int(input("500원 동전 개수: "))
one_hundred = int(input("100원 동전 개수: "))

total = (1000 * one_thousand) + (500 * five_hundred) + (100 * one_hundred)
change = total - price

change_five_hundred = change / 500
change_one_hundred = (change % 500) / 100
change_ten = (change % 500) % 100 / 10
change_one = (change % 500) % 100 % 10

print(
    "500원 = %d 100원 = %d 10원 = %d 1원 = %d"
    % (change_five_hundred, change_one_hundred, change_ten, change_one)
)
