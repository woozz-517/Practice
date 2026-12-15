"""
리스트 함축
피타고라스 구하기
중첩의 for 함축
"""

Alist = [(x,y,z) for x in range(1, 30) for y in range(x, 30) for z in range(y, 30)
         if x**2 + y**2 == z**2]
print(Alist)


# Alist1 = [(x,y,z) for x in range(1, 30) for y in range(1, 30) for z in range(1, 30)
#          if x**2 + y**2 == z**2 or x**2 + z**2 == y**2 or y**2 + z**2 == x**2]
# print(Alist1)