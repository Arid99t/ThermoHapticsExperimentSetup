using UnityEngine;

[ExecuteInEditMode]
public class LiquidScaler : MonoBehaviour
{
    [Header("Scale Settings")]
    [Range(0f, 1f)]
    public float fillAmount = 0.5f;

    [Header("Height Configuration")]
    public float minHeight = 0.1f;
    public float maxHeight = 0.95f;

    [Header("Input Settings")]
    public float fillSpeed = 0.5f;

    [Header("Debug")]
    [SerializeField] private float bottomLocalY;
    [SerializeField] private bool initialized = false;

    [ContextMenu("Reset Bottom Position")]
    void CaptureBottom()
    {
        initialized = false;
    }

    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        if (initialized) return;

        bottomLocalY = transform.localPosition.y - transform.localScale.y;
        initialized = true;

        Debug.Log($"Bottom local Y set to: {bottomLocalY}");
    }

    void Update()
    {
        if (!initialized) Initialize();

        HandleInput();
        ApplyScale();
    }

    void HandleInput()
    {
        if (!Application.isPlaying) return;

        if (Input.GetKey(KeyCode.W))
        {
            fillAmount += fillSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            fillAmount -= fillSpeed * Time.deltaTime;
        }

        fillAmount = Mathf.Clamp01(fillAmount);
    }

    void ApplyScale()
    {
        float newScaleY = Mathf.Lerp(minHeight, maxHeight, fillAmount);

        transform.localScale = new Vector3(
            transform.localScale.x,
            newScaleY,
            transform.localScale.z
        );

        transform.localPosition = new Vector3(
            transform.localPosition.x,
            bottomLocalY + newScaleY,
            transform.localPosition.z
        );
    }

    public void SetFillAmount(float amount)
    {
        fillAmount = Mathf.Clamp01(amount);
    }

    public void SetTemperature(float temp, float minTemp, float maxTemp)
    {
        fillAmount = Mathf.InverseLerp(minTemp, maxTemp, temp);
    }
}