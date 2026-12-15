"""
연습문제5 : 모든 조합 출력하기
식당에서 식사하는 사람의 모든 조합을 출력해보자.
"""

persons = ["Kim", "Park", "Lee", "Choi"]
restaurants = ["Korean", "American", "French", "Chinese"]

for i in persons:
    for j in restaurants:
        print(f"{i}이 {j} 식당을 방문")