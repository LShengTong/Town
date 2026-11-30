using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SRPBatcherTest : MonoBehaviour
{
    void Start()
    {
        var urp = GraphicsSettings.currentRenderPipeline
            as UniversalRenderPipelineAsset;

        if (urp == null)
        {
            Debug.LogError("Current pipeline is not URP");
            return;
        }

        urp.useSRPBatcher = false;

        Debug.Log($"URP SRP Batcher: {urp.useSRPBatcher}");
    }
}