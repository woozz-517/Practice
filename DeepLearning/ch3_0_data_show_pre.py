from matplotlib import pyplot as plt
import cv2

# 이미지 보기
def cv_image_read(image_path):
    print(image_path)
    return cv2.imread(image_path)

def show_image(cv_image):
    rgb = cv2.cvtColor(cv_image, cv2.COLOR_BGR2RGB)
    plt.figure()
    plt.imshow(rgb)
    plt.show()

filepath_1 = './data_ch3/cat_2.jpg'
#위 두 개 메소드로 filepath_1 그림을 화면에 보여주기

show_image(cv_image_read(filepath_1))

