"""
while + turtle
선을 사용해 그림 그리기
"""

import turtle

colors = ["red", "purple", "blue", "green", "yellow", "orange"]
t = turtle.Turtle()

turtle.bgcolor("black")
t.speed(0)
t.width(3)
length = 10

while length < 500:
    t.forward(length)
    t.pencolor(colors[length % 6])
    t.right(144)
    length += 5

turtle.mainloop()
turtle.bye()