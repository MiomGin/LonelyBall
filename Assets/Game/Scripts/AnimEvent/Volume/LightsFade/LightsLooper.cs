using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LightsLooper : MonoBehaviour
{
    // Global Volume In MainMenu Scene
    public Volume volume;
    // ColorAdjustments
    private ColorAdjustments colorAdjustments;

    public float loopSpeed = 0.5f;
    public float minExposure = 0f;
    public float maxExposure = 0.2f;

    // 闪烁强度
    public float flickerStrength = 0.15f;
    // 噪声值
    private float noiseOffset;

    // Start is called before the first frame update
    void Start()
    {
        if (volume != null && volume.profile.TryGet(out colorAdjustments))
        {
            // 启用 override
            colorAdjustments.postExposure.overrideState = true;
        }
        else
        {
            Debug.LogWarning("找不到 ColorAdjustments 组件");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(colorAdjustments != null)
        {
            //float t = Mathf.PingPong(Time.time * loopSpeed, 1f);
            noiseOffset += Time.deltaTime * loopSpeed;
            float noiseValue = Mathf.PerlinNoise(noiseOffset, 0f);
            float randomFlicker = Random.Range(0f, flickerStrength);

            colorAdjustments.postExposure.value = Mathf.SmoothStep(minExposure, maxExposure, noiseValue) + randomFlicker;
            //mainMenuVolume.profile = mainMenuVolume.profile;
            //colorAdjustments.postExposure.overrideState = true;

        }
    }
}
