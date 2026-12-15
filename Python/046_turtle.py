import turtle
import math

screen = turtle.Screen()

t = turtle.Turtle()
t.speed(0)
t.hideturtle()

side = 8

width = screen.window_width()
height = screen.window_height()

hex_height = math.sqrt(3) * side


def draw_hexagon(x, y):
    t.penup()
    t.goto(x, y)
    t.setheading(0)
    t.pendown()

    for i in range(6):
        t.forward(side)
        t.left(60)


column = int(width / (side * 1.5)) + 2
row = int(height / hex_height) + 2


for col in range(column):
    for r in range(row):

        x = -width / 2 + col * side * 1.5
        y = -height / 2 + r * hex_height

        if col % 2 == 1:
            y += hex_height / 2

        draw_hexagon(x, y)


turtle.mainloop()