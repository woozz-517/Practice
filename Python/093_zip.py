"""
zip() - 2개의 리스트를 받아서 항목 2개를 묶어서 제공
같은 인덱스끼리 묶어서
"""

questions = ['name', 'quest', 'color']
answers = ['Kim', '파이썬', 'blue']

for q, a in zip(questions, answers):
    print(f"What is your {q}? It is {a}")