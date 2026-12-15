"""
아침 퀴즈 3차 7번 코드 문제
"""

import menu

def main1():
    while True:
        select_num = menu.menu1()
        if select_num == 1:
            t1 = menu.input_c()
            t2 = menu.ctof(t1)
            print("화씨온도 = ", t2)
        elif select_num == 2:
            t1 = menu.input_f()
            t2 = menu.ftoc(t1)
            print("섭씨온도 = ", t2)
        elif select_num == 3:
            print("종료합니다")
            break
        else:
            print("잘못 입력")

main1()