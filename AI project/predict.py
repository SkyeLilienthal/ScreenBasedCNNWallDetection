import tensorflow as tf
from tensorflow import keras
import numpy as np
import sys
import os

# Load trained model
model = keras.models.load_model("best_xray_modelfinal.keras")

def predict_image(image_path):

    if not os.path.exists(image_path):
        print("Error: Image file not found.")
        return
    
    # Load and preprocess image
    img = keras.utils.load_img(
        image_path,
        target_size=(400, 826),
        color_mode="rgb"
    )

    img_array = keras.utils.img_to_array(img)
    img_array = np.expand_dims(img_array, axis=0)

    # Get prediction
    prediction = model.predict(img_array, verbose=0)[0][0]

    print("\nPrediction Results")
    print("------------------")

    print(f"Cheating probability: {prediction:.2%}")
    print(f"Legit probability: {(1 - prediction):.2%}")

    if prediction >= 0.5:
        print("\nResult: CHEATING")
    else:
        print("\nResult: LEGIT")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Usage: python predict.py image_path")
    else:
        predict_image(sys.argv[1])