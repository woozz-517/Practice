"""
드모르간의 법칙
"""

country = input("나라 입력: ")
city = input("도시 입력: ")

if not (country == "한국" and city != "제주"):
    shipping_cost = 8000
else:
    shipping_cost = 2000

print(shipping_cost)

# 드모르간의 법칙 적용
country = input("나라 입력: ")
city = input("도시 입력: ")

if country != "한국" or city == "제주":
    shipping_cost = 8000
else:
    shipping_cost = 2000

print(shipping_cost)
