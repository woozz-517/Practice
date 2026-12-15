"""
아침 퀴즈 3차 7번 코드 문제
"""


def menu1():
    print("1. 섭씨 온도 -> 화씨 온도")
    print("2. 화씨 온도 -> 섭씨 온도")
    print("3. 종료")
    select_num = int(input("메뉴를 선택하세요: "))
    return select_num


def ctof(c):
    temp = c * 9.0 / 5.0 + 32
    return temp

def ftoc(f):
    temp = (f - 32.0) * 5.0 / 9.0
    return temp

def input_f():
    f = eval(input("화씨 온도를 입력하시오: "))
    return f

def input_c():
    c = eval(input("섭씨 온도를 입력하시오: "))
    return c