"""
피자 크기 비교
원의 반지름을 받아서 피자의 면적을 계산하는 함수를 작성해서 사용해보자.
"""


def get_area(radius):
    if radius > 0:
        area = 3.14 * radius**2
    else:
        area = 0
    return area


def main():
    print("20cm 피자 2개의 면적: ", get_area(20) + get_area(20))
    print("20cm 피자 3개의 면적: ", get_area(30))


# 프로그램의 시작점
main()
