"""
bool 변수
"""

radius = eval(input("반지름 입력: "))
flag = (radius > 32)
print(flag)
print()

""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""""

price = int(input("상품의 가격: "))
expensive = price > 20000

if expensive:
    shipping_cost = 0
else:
    shipping_cost = 3000

print("배송비 =", shipping_cost)