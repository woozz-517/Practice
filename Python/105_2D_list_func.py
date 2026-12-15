"""
2차원 리스트를 함수로 넘기기
"""

def sum(numbers):
    total = 0
    for i in range(len(numbers)):
        for j in range(len(numbers[0])):
            total = total + numbers[i][j]
    return total

def main():
    numbers = [[1,2,3,4,5],
            [6,7,8,9,10],
            [11,12,13,14,15]]

    result = sum(numbers)
    print(result)

    # print(sum(numbers))

main()
