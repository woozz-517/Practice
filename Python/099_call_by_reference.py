"""
리스트 변경 함수
어떤 회사에서 리스트에 직원들의 월급을 저장하고있다. 회사에서 일괄적으로 30%의
월급 인상을 하기로 하였다. 리스트의 모든 요소들을 30% 증가시키는 함수 modify()를
선언하고 테스트해보자.
"""

salaries = [200, 250, 300, 280, 500]

def modify(values, factor):
    for i in range(len(values)):
        values[i] = values[i] * factor

print("인상 전", salaries)
modify(salaries, 1.3)
print("인상 후", salaries)