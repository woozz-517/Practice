"""
if - else 문법
배송비 계산 프로그램
"""

price = int(input("상품의 가격: "))

if price > 20000:
    shipping_cost = 0
    text = "test"
else:
  shipping_cost = 3000

print("배송비 =", shipping_cost)