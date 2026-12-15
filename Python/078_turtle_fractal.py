"""
프랙탈 그래픽
순환적으로 나무를 그리는 프랙탈(fractal) 프로그램을 작성해보자
"""

import turtle

def drawTree(branch, t):
    if branch > 5:
        t.forward(branch)
        t.right(20)
        drawTree(branch-15, t)
        t.left(40)
        drawTree(branch-15, t)
        t.right(20)
        t.backward(branch)

def main():
    t = turtle.Turtle()
    t.shape("turtle")   

    window = turtle.Screen()
    t.left(90)     
    t.up()
    t.backward(200)
    t.down()
    t.color("green")
    drawTree(100, t)
    window.exitonclick()

main()