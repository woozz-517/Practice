"""
소수점 자리 표현방법 2가지
1. 반올림 함수 round()
"""

TAX_RATE = 0.075
price = 12345
tax = price * TAX_RATE
# 소수 2번째 자리까지 반올림 한다는 의미
tax = round(tax, 2)
print(tax)
