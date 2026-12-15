"""
아침 퀴즈 2차 6번 코드 문제
"""

drink_count = 4
money = 5000

print("=== 자판기 영업을 시작합니다 ===")
while True:
    print(f"[현재 남은 돈: {money}원 | 음료수 재고: {drink_count}개]")
    insert_money = int(input("돈을 넣어주세요 (음료수 1개에 1200원): "))

    if insert_money < 1200:
        print("최소 1200원 이상 넣으셔야 합니다. 다시 입력하세요.")
        continue
    else:
        print("음료수가 나왔습니다!")
        change_money_500 = (insert_money - 1200) // 500
        change_money_100 = ((insert_money - 1200) % 500) / 100
        print(f"잔돈은 500원 {change_money_500}, 100원 {change_money_100}입니다")
        drink_count -= 1
        money -= 1200
        print()

        if drink_count == 0:
            print("재고가 모두 소진되었습니다. 오늘 영업을 종료합니다.")
            break

print("자판기 영업 종료")