"""
윤년 출력 프로그램
"""

year = int(input("윤년을 입력: "))

if (year % 4 == 0 and year % 100 != 0) or year % 400 == 0:
    print(f"{year}년은 윤년입니다")
else:
    print(f"{year}년은 평년입니다")
