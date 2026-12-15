"""
연습문제: 성적 처리 프로그램
학생들의 성적을 사용자로부터 입력받아서 리스트에저 장한다. 성적의 평균을 구하고
최대점수, 최소점수, 80점이상 성적을 받은 학생의 숫자를 계산하여 출력해보자.
"""

lst = []

for i in range(5):
    lst.append(int(input("성적을 입력하세요: ")))

print("성적 평균 = ", sum(lst) / len(lst))
print("최대 점수 = ", max(lst))
print("최소 점수 = ", min(lst))

count = 0
for i in range(len(lst)):
    if lst[i] >= 80:
        count += 1

print("80점 이상 = ", count)