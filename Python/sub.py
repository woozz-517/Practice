"""
던더 네임
syb.py 파일
"""

def greeting():
    print("안녕하세요! sub 모듈입니다.")

#__name__ 변수에 뭐가 들어있는지 출력해보기
print("sub.py의 __name__ 값: ", __name__)

if __name__ == "__main__":
    print("sub.py가 직접 실행되었습니다!")