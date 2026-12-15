"""
자판기에서 음료수 사기
"""

money = 5000
drink_count = 3
drink_price = 1000

print("=== 자판기 영업을 시작합니다 ===")
print()

while True:
    print(f"[현재 남은 돈: {money}원 | 음료수 재고: {drink_count}개]")
    input_money = int(input(
        f"돈을 넣어주세요 (음료수 1개에 {drink_price}원) : "))

    if input_money < drink_price:
        print ("최소 1000원 이상 넣으셔야 합니다. 다시 입력하세요.")
        print()
    else:
        if money < drink_price:
            print("잔액이 부족합니다")
            print()
            break
        else:
            print("음료수가 나왔습니다!")
            print()
            money -= drink_price
            drink_count -= 1

    if drink_count == 0:
        print("재고가 모두 소진되었습니다. 오늘 영업을 종료합니다.")
        break

print("자판기 영업 종료")