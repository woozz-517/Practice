import os
import cv2
import numpy as np
import matplotlib.pyplot as plt


def load_label_map(text_file):
    return np.loadtxt(text_file, dtype=str, delimiter='\t')


def cv_image_read(image_path):
    print(image_path)
    return cv2.imread(image_path)


def show_image(cv_image):
    rgb = cv2.cvtColor(cv_image, cv2.COLOR_BGR2RGB)
    plt.figure()
    plt.imshow(rgb)
    plt.axis("off")
    plt.show()


def print_result(inference_result, class_map):
    pred_index = np.argmax(inference_result)
    class_text = class_map[pred_index]
    print(f"예측 결과: {class_text}")
