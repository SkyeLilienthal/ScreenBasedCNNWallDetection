We developed this project to simulate and detect rendering behind walls (representing a cheating player using wallhacks in a video game).

Unity:
* You can utilize the Unity project to generate training and testing data. You can swap between testing and training via the boolean in the experiment manager gameobject. 
* You obtain data by running the project (you do not need to export it). 
* Make sure that the screenshots that you obtain fit the CNN's resolution. Change the game view to fit the pixel width and height images needed. Our resolution is 826 x 400, make sure that you change the resolution to match your CNN structure if you change our CNN code.
* You can search for the files in your LocalLow folder. For my machine, files are stored in: C:\Users\there\AppData\LocalLow\DefaultCompany\AI project; however, yours may differ.

Python files:
Used to train, test, and observe the success rates of a CNN.
REQUIREMENTS: 
* The training and evaluation files rely on the generated data folders (test and training) being moved to a directory called Data at the level under "AI project" (AI project/Data/test & AI project/Data/training)
* In order to be able to run these programs, you need to have python 3.11, tensorflow, matplotlib, scikit-learn, seaborn, and pillow installed. If you have a different version of python already, you can create a venv environment to run 3.11.

training.py: Uses generated data to train and validate a CNN, creates an accuracy/loss learning curve graph after training, and stores the model in a keras file
evaluatemodel.py: Loads keras file for model and runs through test data, creates a confusion matrix and classification report
predict.py: Running "python predict.py [image path]" will run the model against the image you provided and show the percent likelihood of the image being legit vs cheating and give you the final prediction based on that
