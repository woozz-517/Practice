import requests, zipfile, io

# import tensorflow as tf

# url = "https://download.mlcc.google.com/mledu-datasets/cats_and_dogs_filtered.zip"

# path = tf.keras.utils.get_file(
#     "cats_and_dogs.zip",
#     origin=url,
#     extract=True  #e다운로드 후 압축 자동 풀기
# )

# print(path)

# 파일 다운로드 (wget 대체)
url = "https://raw.githubusercontent.com/jetsonai/DeepLearning4Projects/master/Chap3/data.zip"
# url = "https://storage.googleapis.com/mledu-datasets/cats_and_dogs_filtered.zip"

print("다운로드 중...")
r = requests.get(url)
r.raise_for_status()  # 다운로드 실패 시 오류 발생

path_str = "data_ch3"
#path_str = ""
# zip 파일 메모리에서 바로 압축 해제 (unzip 대체)
with zipfile.ZipFile(io.BytesIO(r.content)) as z:
    z.extractall(path_str)  # 압축 해제 폴더명
