import os
import cv2
import tkinter as tk
from tkinter import filedialog
import numpy as np

import model_inference as mi
import image_utils as iu


BASE_DIR = os.path.dirname(os.path.abspath(__file__))
MODEL_PATH = os.path.join(BASE_DIR, "PyTorch_Classification_Model.pt")
LABEL_PATH = os.path.join(BASE_DIR, "label_map.txt")


def test_main(image_path):
    class_map = iu.load_label_map(LABEL_PATH)
    num_classes = len(class_map)

    model = mi.load_model(MODEL_PATH, num_classes=num_classes)
    transform_info = mi.get_transform()

    opencv_image = cv2.imdecode(
        np.fromfile(image_path, dtype=np.uint8),
        cv2.IMREAD_COLOR
        )

    if opencv_image is None:
        raise FileNotFoundError(f"Image not found: {image_path}")

    iu.show_image(opencv_image)

    inference_result = mi.inference_image(opencv_image, transform_info, model)
    inference_result = inference_result.detach().cpu().numpy().squeeze()

    iu.print_result(inference_result, class_map)



def pick_image_file():
    root = tk.Tk()
    root.withdraw()

    path = filedialog.askopenfilename(
        title="이미지 파일 선택",
        filetypes=[
            ("Image files", "*.jpg;*.jpeg;*.png;*.bmp;*.webp"),
            ("All files", "*.*"),
        ]
    )

    root.update()
    root.destroy()
    return path


if __name__ == "__main__":
    print("직접 파일 선택 테스트")
    sel_path = pick_image_file()
    if sel_path:
        print(f"Selected: {sel_path}")
        test_main(sel_path)
    else:
        print("선택된 파일이 없습니다.")