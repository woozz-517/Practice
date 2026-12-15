"""
세일 가격 계산 예제
논리연산자, 관계연산자 같이 사용
관계연산자가 더 우선순위
"""

price = int(input("가격을 입력하시오: "))
card = input("카드 종류를 입력하시오: ")

# if price >= 20000 and card == "python":
if price >= 20000 or card == "python":
    print("배송료가 없습니다.")
else:
    print("배송료는 3000원입니다.")
