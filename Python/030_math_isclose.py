"""
실수 비교
비교할때 math.isclose 사용
정확한 계산이 필요할때 decimal.Decimal 사용
"""

from math import isclose
from decimal import Decimal

print(0.1 + 0.2 == 0.3)
print(isclose(0.1 + 0.2, 0.3))

# 정확한 계산이 필요하면 decimal 모듈 사용
print(Decimal("0.1") + Decimal("0.2"))
