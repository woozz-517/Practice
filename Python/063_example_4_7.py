"""
연습문제 7 : 거북이 랜덤 워크
 윈도우상에서거북이가술에취한것처럼랜덤하게움직이게하여보자.
 30번반복
 [1,100]사이의난수를발생하여변수length에저장
 거북이를length만큼움직임
 [-180,180]사이의 난수를발생하여변수angle에저장
 거북이를angle만큼회전
"""

import turtle
from random import randint

t1 = turtle.Turtle()
t1.shape("turtle")
t2 = turtle.Turtle()
t2.shape("turtle")
t3 = turtle.Turtle()
t3.shape("turtle")

for i in range(30):
    length = randint(1, 100)
    angle = randint(-180, 180)
    t1.forward(length)
    t1.right(angle)

    length = randint(1, 100)
    angle = randint(-180, 180)
    t2.forward(length)
    t2.right(angle)

    length = randint(1, 100)
    angle = randint(-180, 180)
    t3.forward(length)
    t3.right(angle)

turtle.mainloop()
