"""
리스트에서 랜덤으로 선택하기 - random모듈이 가지고 있는 choice()
"""

import random

# 실행할 때마다 다른 결과가 출력된다
numberList = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
print("랜덤하게 선택한 항목 =", random.choice(numberList))