"""
리스트 슬라이싱
list[start : stop : step] -> start 부터 stop -1 까지, step씩 증가
"""

numbers = [10,20,30,40,50,60,70,80,90]

# 2번째 인덱스 ~ 6번째 인덱스
#sublist = numbers[2:7]
# 0번째 인덱스 ~ 2번째 인덱스
#sublist = numbers[:3]
# 3번째 인덱스 ~ 마지막 인덱스
#sublist = numbers[3:]
# 모든 인덱스
#sublist = numbers[:]

# 2번째 인덱스 ~ 6번째 인덱스, 2씩 증가
#sublist = numbers[2:7:2]
# -2번째 인덱스 ~ -9번째 인덱스, 2씩 감소(-2씩 증가)
#sublist = numbers[-2::-2]

# 리스트를 역순으로 만드는 방법
# -1번째 인덱스 ~ -9번째 인덱스, 1씩 감소(-1씩 증가)
sublist = numbers[::-1]

print(sublist)
