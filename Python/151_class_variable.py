"""
클래스 변수
클래스 변수를 사용할 때는 반드시 클래스명을 적어주고 접근한다.
    클래스 내부에서도 클래스명.클래스변수 로 사용
"""

class Television:
    serialNumber = 0        # 클래스 변수 선언

    def __init__(self, channel, volume, on):
        self.channel = channel
        self.volume = volume
        self.on = on
        Television.serialNumber += 1
        #self.serialNumber += 1         # 오류 발생
        self.number = Television.serialNumber

    def show(self):
        print(self.channel, self.volume, self.on, self.number)

# 인스턴스 메서드 아님, 그냥 함수
def setSilentMood(t):
    t.volume = 2

# setSilentMode()을 호출하여 객체의 내용이 변경되는지를 확인
myTV = Television(11,10,True)
myTV.show()
setSilentMood(myTV)
myTV.show()