using UnityEngine;
using UnityEngine.InputSystem.Android;
using System.IO;

public class DataGenScript : MonoBehaviour
{
    public GameObject real1;
    public GameObject real2;
    public GameObject real3;

    public GameObject Cheat1;
    public GameObject Cheat2;
    public GameObject Cheat3;

    public GameObject Room;
    public GameObject Cam;

    public bool IsTraining = true;

    public int totalImages;
    private float timer;
    private GameObject CurrModel;
    private Vector3 startPos;
    private Vector3 startCamRotation;
    private int count = 0;
    private string currStr = "Teststuff";
    private int num = 0;
    private bool createdPaths = false;

    public int minOcclusionPoints = 5;

    private Transform camStartTransform;

    //occlusion calculations. visible points means from raycast to an object. blocked means that the target is not hit by the raycast. total is the total lol
    private int visiblePoints = 0;
    private int blockedPoints = 0;
    private int totalPoints = 0;


    void Start()
    {
        camStartTransform = Cam.transform;
        startPos = real1.transform.position;
        CurrModel = real1;
        RandomModel();
    }

    void RandomModel()
    {
        CurrModel.SetActive(false);
        num = Random.Range(0, 6);
        if(num ==0)
        {
            CurrModel = real1;
        }
        else if (num == 1)
        {
            CurrModel = real2;
        }
        else if (num == 2)
        {
            CurrModel = real3;
        }
        else if (num == 3)
        {
            CurrModel = Cheat1;
        }
        else if (num == 4)
        {
            CurrModel = Cheat2;
        }
        else if (num == 5)
        {
            CurrModel = Cheat3;
        }
        CurrModel.SetActive(true);
    }

    bool createPaths()
    {
        string folderPath = Path.Combine(
            Application.persistentDataPath,
            "training",
            "legit"
        );

    Directory.CreateDirectory(folderPath);

        folderPath = Path.Combine(
            Application.persistentDataPath,
            "test",
            "legit"
        );
        Directory.CreateDirectory(folderPath);
        folderPath = Path.Combine(
            Application.persistentDataPath,
            "test",
            "cheating"
        );
        Directory.CreateDirectory(folderPath);
        Directory.CreateDirectory(folderPath);
        folderPath = Path.Combine(
            Application.persistentDataPath,
            "training",
            "cheating"
        );
        Directory.CreateDirectory(folderPath);
        return true;
    }



    void checkCheating()
    {
        //since counters are reused, we gotta make sure they back to 000000000.0 (just 0 they ints :3)
        visiblePoints = 0;
        blockedPoints = 0;
        totalPoints = 0;

        // resynchs our physics so our raycasts are acurrate
        Physics.SyncTransforms();

        // Check whether the model is a hack 3d model (using wall hacks)
        bool isHack = CurrModel.name.Contains("Hack");

        // Get model bounds (so the model and all of its children are targets for the raycast )
        Renderer[] renderers = CurrModel.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            currStr = "legit";
            Debug.Log("No renderers found: " + CurrModel.name);
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        // Check whether model is on screen
        Camera cam = Cam.GetComponent<Camera>();

        Vector3 viewportPos = cam.WorldToViewportPoint(bounds.center);

        if (viewportPos.z <= 0 ||
            viewportPos.x < 0 || viewportPos.x > 1 ||
            viewportPos.y < 0 || viewportPos.y > 1)
        {
            currStr = "offscreen";
            Debug.Log(CurrModel.name + " is OFFSCREEN");
            return;
        }

        // Sample the model bounding box. higher res means more samples for classifying if its occluded or not form the viewport. this was way harder than it seems oh my god it took me ages to actually find out how to calculate this.
        int resolution = 5;

        for (int x = 0; x < resolution; x++)
        {
            for (int y = 0; y < resolution; y++)
            {
                for (int z = 0; z < resolution; z++)
                {
                    float fx = x / (float)(resolution - 1);
                    float fy = y / (float)(resolution - 1);
                    float fz = z / (float)(resolution - 1);

                    Vector3 samplePoint = new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, fx),Mathf.Lerp(bounds.min.y, bounds.max.y, fy),Mathf.Lerp(bounds.min.z, bounds.max.z, fz)
                    );

                    Vector3 sampleViewport =
                        cam.WorldToViewportPoint(samplePoint);

                    // Ignore points outside camera view
                    if (sampleViewport.z <= 0 ||sampleViewport.x < 0 || sampleViewport.x > 1 ||sampleViewport.y < 0 || sampleViewport.y > 1)
                    {
                        continue;
                    }

                    totalPoints++;

                    //gives a raycast to detect if we actually hit the object
                    Vector3 direction = samplePoint - cam.transform.position;
                    float distance = direction.magnitude;

                    if (Physics.Raycast(
                        cam.transform.position,
                        direction.normalized,
                        out RaycastHit hit,
                        distance + 0.05f))
                    {
                        //if the first thing we hit is our current model, then we are not occluded. physically (which is useful bc we have to actually hit the target with the raycast for it to be considered not occluded)
                        bool hitTarget =
                            hit.transform == CurrModel.transform ||
                            hit.transform.IsChildOf(CurrModel.transform);

                        if (hitTarget)
                        {
                            visiblePoints++;
                        }
                        else
                        {
                            blockedPoints++;
                        }
                    }
                    else
                    {
                        visiblePoints++;
                    }
                }
            }
        }

        // Calculate occlusion. this is hard because if our occlusion is just small enough to be ignored as offscreen it might be off screen.
        float occlusionPercentage = totalPoints > 0
            ? (float)blockedPoints / totalPoints * 100f
            : 0f;

        // Final classification
        if (!isHack)
        {
            currStr = "legit";
        }
        else if (totalPoints <= minOcclusionPoints)
        {
            currStr = "offscreen";
        }
        //fiddled around with this some but yeah :3
        //seems that around 4% is high enough to catch some that i can notice of cheating, but also not too low that its unnoticably cheating
        else if (occlusionPercentage >= 4f)
        {
            currStr = "cheating";
        }
        else
        {
            currStr = "legit";
        }

        //useful if we need to actually visualize logs
        Debug.Log(
            CurrModel.name +
            " | IsHack: " + isHack +
            " | Visible: " + visiblePoints +
            " | Blocked: " + blockedPoints +
            " | Total: " + totalPoints +
            " | Occlusion: " + occlusionPercentage.ToString("F2") +
            "% | Result: " + currStr
        );
        
    }


    // Update is called once per frame
    void Update()
    {
        if (count < totalImages)
        {
            RandomModel();

            Cam.transform.rotation = Quaternion.Euler(camStartTransform.rotation.eulerAngles + new Vector3(
                0f, Random.Range(-10f, 10f), 0f
            ));

            CurrModel.transform.rotation = Quaternion.Euler(
                0f, Random.Range(0f, 360f), 0f
            );

            Cam.transform.position = camStartTransform.position + new Vector3(Random.Range(-0.05f,0.05f), Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f));

            Vector3 newPos = new Vector3(
                Random.Range(0.0f, 20.0f),
                0.0f,
                Random.Range(16.0f, -13.0f)
            );

            CurrModel.transform.position = startPos + newPos;

            Physics.SyncTransforms();

            checkCheating();

            while (createdPaths == false)
            {
                createdPaths = createPaths();
            }
            if (currStr == "offscreen")
            {
                return;
            }

            string folderPath = Path.Combine(
                Application.persistentDataPath,
                IsTraining ? "training" : "test",
                currStr
            );

            Directory.CreateDirectory(folderPath);

            string screenshotPath = Path.Combine(
                folderPath,
                "screenshot" + count + ".png"
            );

            ScreenCapture.CaptureScreenshot(screenshotPath);
            count++;
        }

        }
}
