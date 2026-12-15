"""
elif 활용 거북이로 그림 그리기
도형, 가로, 세로, 반지름 등을 입력받아 그리는 코드
"""

import turtle
t= turtle.Turtle()
t.shape("turtle")

s = turtle.textinput("","도형을 입력하시오: ")

if s == "사각형":
    w = int(turtle.textinput("","가로: "))
    h = int(turtle.textinput("","세로: "))
    t.forward(w)
    t.left(90)
    t.forward(h)
    t.left(90)
    t.forward(w)
    t.left(90)
    t.forward(h)

elif s == "삼각형":
    side = int(turtle.textinput("","한 변의 길이: "))
    t.forward(side)
    t.left(120)
    t.forward(side)
    t.left(120)
    t.forward(side)

elif s =="원":
    r = int(turtle.textinput("","반지름: "))
    t.circle(r)

else:
    print("사각형, 삼각형, 원 중에서 입력하세요.")

turtle.mainloop()
