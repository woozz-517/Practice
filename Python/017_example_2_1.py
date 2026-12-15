"""
text = "As SoonAs Possible“ 이 문자열에서“ASAP”만 출력하도록
문자열 인덱스를 활용해 구현하시오. 결과는print(result)로 한번만 출력하시오.
"""

text = "As SoonAs Possible"

text_result = text[0] + text[3] + text[0] + text[-8]
print(text_result)
