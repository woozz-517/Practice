"""
객체(인스턴스)를 함수의 인자로 전달할 때
함수의 인자로 인스턴스를 보내면 call by reference
"""

class Television:
    def __init__(self, channel, volume, on):
        self.channel = channel
        self.volume = volume
        self.on = on

    def show(self):
        print(self.channel, self.volume, self.on)

# 인스턴스 메서드 아님, 그냥 함수
def setSilentMood(t):
    t.volume = 2

# setSilentMode()을 호출하여 객체의 내용이 변경되는지를 확인
myTV = Television(11,10,True)
myTV.show()
setSilentMood(myTV)
myTV.show()