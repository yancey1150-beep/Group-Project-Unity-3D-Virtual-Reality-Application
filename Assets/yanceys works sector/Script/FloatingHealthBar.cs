using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FloatingHealthBar : MonoBehaviour
{
    public BallController targetBall;
    public Slider hpSlider;
    public TMP_Text hpText;
    public Vector3 worldOffset = new Vector3(0f, 1.4f, 0f);

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        // Detach from ball hierarchy so ball rotation does not spin the Canvas
        if (targetBall != null)
        {
            transform.SetParent(null);
            targetBall.OnHealthChanged += UpdateBar;
            UpdateBar(targetBall.CurrentHP, targetBall.MaxHP);
        }
    }

    private void LateUpdate()
    {
        if (targetBall == null || !targetBall.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = targetBall.transform.position + worldOffset;
        if (mainCamera != null)
            transform.rotation = mainCamera.transform.rotation;
    }

    private void UpdateBar(float current, float max)
    {
        if (hpSlider != null) hpSlider.value = max > 0 ? current / max : 0f;
        if (hpText != null) hpText.text = Mathf.CeilToInt(current).ToString();
    }

    private void OnDestroy()
    {
        if (targetBall != null)
            targetBall.OnHealthChanged -= UpdateBar;
    }
}
