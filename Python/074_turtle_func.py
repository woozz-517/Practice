"""
터틀 그래픽에서 정사각형을 그리는 함수
"""

import turtle
t = turtle.Turtle()
t.shape("turtle")

def square(length):
    t.down()
    for i in range(6):
        t.forward(length)
        t.left(300)
    t.up()

count = 0
while count < 100:
    square(50)
    t.left(10)
    t.forward(30)
    count += 1

turtle.mainloop()
turtle.bye()