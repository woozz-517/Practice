"""
주급 계산 프로그램
주 단위로 봉급을 받는 알바생이 있다고 하자. 현재 시급과 일한 시간을 입력하면 
주급을 계산해주는 함수 weeklyPay(rate, hour)를 만들고 이 함수를 호출하여
주급을 출력하는 프로그램을 작성해보자. 30시간이 넘는 근무시간에 대해서는 
시급의 1.5배를 지급한다고 하자. 
"""
def weeklyPay(rate, hour):
    money = 0
    if hour > 30:
        money = rate * 30 + rate * 1.5 * (hour - 30)
    else:
        money = rate * hour
    return money

rate = int(input("시급을 입력하시오: "))
hour = int(input("근무 시간을 입력하시오: "))
print("주급은 %d" % weeklyPay(rate, hour), "원")
