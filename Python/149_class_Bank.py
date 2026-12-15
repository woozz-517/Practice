"""
은행 계좌
우리는 은행 계좌에 돈을 저금할 수 있고 인출할 수도 있다. 은행계좌를 클래스로 
모델링하여 보자. 은행계좌는 현재잔액(balance)만을 인스턴스 변수로 가진다. 생성자와 
출금메소드 withdraw()와 입금메소드 deposit() 만을 가정하자. 은행 계좌의 잔액은 
외부에서 직접 접근하지 못하도록 하라. 통장잔고는 100원이 있다고 선언하고, 
만약 입금액이 0보다 크면 입금메서드를 호출하고 0보다 작으면 출금메서드를 호출하시오.
0이 입금되면 프로그램을 종료하도록 작성하시오
"""

class BankAccount:
    def __init__(self, balance):
        self.__balance = 100

    def withdraw(self, amount):
        self.__balance += amount
        print(f"통장에서 {amount}원이 출금 되었음")
        return self.__balance

    def deposit(self, amount):
        self.__balance += amount
        print(f"통장에 {amount}원이 입금 되었음")
        return self.__balance

a = BankAccount()
while True:
    money = int(input("금액 입력: "))
    if money > 0:
        print("잔액:", a.deposit(money))
    elif money < 0:
        print("잔약:", a.withdraw(money))
    else:
        print("종료")
        break