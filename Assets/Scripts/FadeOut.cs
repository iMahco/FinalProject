using UnityEngine;

public class FadeOut : MonoBehaviour
{
    //public Renderer rend;
    public SkinnedMeshRenderer  rend;
    private Color originalColor;

    void Awake()
    {
        //rend = GetComponentInChildren<Renderer>();
        rend = GetComponentInChildren<SkinnedMeshRenderer >();
        originalColor = rend.material.color;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FadeIt(float duration = 1f)
    {
        StartCoroutine(FadeRoutine(duration));
    }
    private System.Collections.IEnumerator FadeRoutine(float duration)
    {
        /*float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / duration);
            Color c = originalColor;
            c.a = alpha;
            rend.material.color = c;
            yield return null;
        }
        //gameObject.SetActive(false);
        Destroy(gameObject);*/

        Material mat = rend.material;

        mat.renderQueue = 6000;

        // Switch to transparent mode
        mat.SetFloat("_Surface", 1); // URP: 0 = Opaque, 1 = Transparent
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);

        Color c = mat.color;
        float startAlpha = c.a;
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;
            c.a = Mathf.Lerp(startAlpha, 0f, t);
            mat.color = c;

            time += Time.deltaTime;
            yield return null;
        }

        c.a = 0f;
        mat.color = c;

        Destroy(gameObject);
    }
}
