"""
리스트의 요소들을 크기 순(기본값: 오름차순)으로 정렬 - sort()
원본리스트가 변경된다
"""

a = [3,2,1,5,4]
a.sort()
print(a)

heroes = ["아이언맨", "헐크", "토르", "블랙위도우"]
heroes.sort()
print(heroes)

# 역순으로 정렬
a = [3,2,1,5,4]
a.sort(reverse=True)
print(a)