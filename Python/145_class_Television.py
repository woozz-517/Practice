"""
Television 클래스 정의
"""

class Television:
    # 매개 변수 없는 생성자
    def __init__(self):
        self.channel = 0
        self.volume = 0
        self.on = True

    # 매개 변수 3개인 생성자
    def __init__(self, channel, volume, on):
        self.channel = channel
        self.volume = volume
        self.on = on

    def show(self):
        print(self.channel, self.volume, self.on)

    def setChannel(self, channel):
        self.channel = channel

    def getChannel(self):
        return self.channel


t = Television(9, 10, True)     # 객체 생성, 생성자 호출(매개변수 3개인)
t.show()

t.setChannel(11)                # 반환형이 없는 메서드 호출
t.show()

print(t.getChannel())           # 반환형이 있는 메서드 호출