using UnityEngine;


public class FPSLimiter : MonoBehaviour

{

    public int FPS = 240;

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = FPS;
    }

    void Update()
    {
        Application.targetFrameRate = FPS;
    }


}