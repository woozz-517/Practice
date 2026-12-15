"""
전역 변수
global 전역변수 앞에 붙여주면 컴파일러에게 전역변수 값을
변경한다는 것을 알려 줄 수 있다.
"""

gx = 100

def myfunc():
    gx = 200
    print(gx)

def myfunc_g():
    global gx
    gx = 200
    print(gx)

myfunc()
print(gx)
print()
myfunc_g()
print(gx)

