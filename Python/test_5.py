"""
아침 퀴즈 5차 7번 코드 문제
"""

class Bank:
    def __init__(self, balance = 1000):
        self.__balance = balance

    def deposit(self, money):
        print(f"통장에 {money}원이 입금되었음")
        self.__balance += money
        print("잔액:", self.__balance)

    def withdraw(self, money):
        print(f"통장에서 {money}원이 출금되었음")
        self.__balance += money
        print("잔액:", self.__balance)

mon = Bank()
while True:
    money = int(input("금액 입력: "))
    if money > 0:
        mon.deposit(money)
    elif money < 0:
        mon.withdraw(money)
    else:
        print("종료")
        break