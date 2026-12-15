"""
for문 + turtle 활용
n각형 그리기
"""

import turtle

t = turtle.Turtle()
t.shape("turtle")

s = turtle.textinput("", "몇각형을 원하시나요?: ")
n = int(s)

for i in range(n):
    t.forward(70)
    t.left(360/n)

turtle.mainloop()