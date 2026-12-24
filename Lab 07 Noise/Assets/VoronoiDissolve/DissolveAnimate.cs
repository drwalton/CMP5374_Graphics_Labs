using UnityEngine;

public class DissolveAnimate : MonoBehaviour
{
    public float dissolveSpeed = 0.1f;
    public float dissolveThreshold = 0.0f;
    Material mat;
    int dissolveThresholdID;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat = GetComponent<Renderer>().materials[0];
        dissolveThresholdID = Shader.PropertyToID("_DissolveThreshold");
        mat.SetFloat(dissolveThresholdID, dissolveThreshold);
    }

    // Update is called once per frame
    void Update()
    {
        if(dissolveThreshold < 1.0f)
        {
            dissolveThreshold += dissolveSpeed * Time.deltaTime;
            mat.SetFloat(dissolveThresholdID, dissolveThreshold);
        }
    }
}
