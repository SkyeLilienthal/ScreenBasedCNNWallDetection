from pathlib import Path

from sklearn.metrics import classification_report, confusion_matrix, ConfusionMatrixDisplay
from tensorflow import keras
import numpy as np
import matplotlib.pyplot as plt

# Image configuration
IMG_HEIGHT = 400
IMG_WIDTH = 826
BATCH_SIZE = 16
SEED = 42

# Load testing data
test_data = keras.utils.image_dataset_from_directory(
    "Data/test",
    image_size=(IMG_HEIGHT, IMG_WIDTH),
    batch_size=BATCH_SIZE,
    color_mode="rgb",
    class_names=["legit", "cheating"],
    shuffle=False
)

# Load the best saved model
model = keras.models.load_model("best_xray_modelfinal.keras")

# Evaluate testing data
results = model.evaluate(test_data)

for name, value in zip(model.metrics_names, results):
    print(f"{name}: {value}")

# Get actual labels
y_true = np.concatenate([
    labels.numpy() for images, labels in test_data
])

# Get model predictions
y_scores = model.predict(test_data).flatten()

# Convert probabilities to binary predictions
y_pred = (y_scores >= 0.5).astype(int)

# Generate confusion matrix
cm = confusion_matrix(y_true, y_pred)
display = ConfusionMatrixDisplay(confusion_matrix=cm, display_labels=["Legit", "Cheating"])
display.plot(cmap="Blues")
Path("Results").mkdir(parents=True, exist_ok=True)
display.figure_.savefig("Results/confusion_matrixfinal.png", dpi=300, bbox_inches="tight")
plt.close(display.figure_)
print("\nConfusion matrix saved under Results as 'confusion_matrixfinal.png'.")

# Generate classification report
with open("Results/classificationreportfinal.txt", "w", encoding="utf-8") as file:
    file.write("Classification Report:\n")
    file.write(classification_report(
        y_true,
        y_pred,
        target_names=["Legit", "Cheating"]
    ))

    file.write("\nPrediction Distribution:\n")
    file.write(f"Predicted Legit: {np.sum(y_pred == 0)}\n")
    file.write(f"Predicted Cheating: {np.sum(y_pred == 1)}\n")

    file.write("\nPrediction Probability Statistics:\n")
    file.write(f"Minimum: {np.min(y_scores)}\n")
    file.write(f"Maximum: {np.max(y_scores)}\n")
    file.write(f"Mean: {np.mean(y_scores)}\n")
    file.write(f"Median: {np.median(y_scores)}\n")
print("\nClassification report saved under Results as 'classificationreportfinal.txt'.")