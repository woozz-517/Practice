"""
리스트 합병과 복제
 + : 합병
 * : 복제
"""

heroes1 = ["아이언맨", "토르"]
heroes2 = ["헐크", "스칼렛 위치"]
# 리스트를 더해주면 리스트 합병이 됨
avengers = heroes1 + heroes2

print(avengers)

# 리스트를 곱하는 횟수만큼 곱해주면 복제가 됨
numbers = [ 1, 2, 3, 4 ] * 4 
print(numbers)