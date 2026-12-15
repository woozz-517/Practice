"""
상속 예제
자동차를 나타내는 클래스로 부모클래스 선언
"""

class Car:                  # 자동차를 나타내는 클래스로 부모클래스 선언
    def __init__(self, make, model, color, price):
        self.make = make
        self.model = model
        self.color = color
        self.price = price

    def setMake(self, make):
        self.make = make

    def getMake(self):
        return self.make

    # 차량에 대한 정보를 문자열로 요약하여서 반환한다.
    def getDesc(self):
        return "차량 = ("+str(self.make)+", "+\
                            str(self.model)+", "+\
                            str(self.color)+", "+\
                            str(self.price)+")"

class ElectricCar(Car):     # 부모클래스 Car로부터 상속받은 자식클래스 선언
    def __init__(self, make, model, color, price, batterySize):
        # 자식 클래스가 부모 클래스의 생성자(__init__)에 “접근(호출)”하는 방법은
        # 보통 super().__init__()를 이용해서 부모 생성자를 호출하는 것
        super().__init__(make, model, color, price)
        self.batterySize = batterySize

    def setBatterySize(self, batterySize):      # 설정자 메소드_겟터속성
        self.batterySize = batterySize

    def getBatterySize(self):                   # 접근자 메소드_셋터 속성
        return self.batterySize

def main():
    myCar = ElectricCar("Tisla", "Model S", "white", 10000, 0)
    print(myCar.getDesc())
    
    myCar.setMake("Tesla")
    print(myCar.getDesc())

    myCar.setBatterySize(60)
    print(myCar.batterySize)

main()