"""
연습문제6: 소수 찾기
2부터 시작하여 50개의 소수를 찾는 프로그램을 작성해보자.
"""

serch = 0
number = range(2, 50000)

while serch < 50:
    for j in number:
        count = 0

        for i in range(1, j + 1):
            if j % i == 0:
                count += 1

        if count == 2:
            print(j, end=" ")
            serch += 1

            if serch == 50:
                break
