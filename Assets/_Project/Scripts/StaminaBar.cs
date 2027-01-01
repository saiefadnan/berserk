using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StaminaBar : MonoBehaviour
{
    [Header("UI Sliders")]
    public Slider staminaSlider;
    public Slider easeSlider;
    public float lerpSpeed = 0.05f;

    [Header("Target")]
    [SerializeField] private Stamina targetStamina;

    private Coroutine easeRoutine;

    private void Awake()
    {
        if (staminaSlider == null)
            staminaSlider = GetComponent<Slider>();
        if (easeSlider == null)
            easeSlider = GetComponent<Slider>();

        if (targetStamina == null)
        {
            GameObject player = GameObject.Find("player_controller") ??
                                GameObject.FindWithTag("Player") ??
                                GameObject.Find("player");
            if (player != null)
                targetStamina = player.GetComponent<Stamina>() ?? player.GetComponentInChildren<Stamina>();
        }
    }

    private void OnEnable()
    {
        if (targetStamina != null)
            targetStamina.OnStaminaChanged += HandleStaminaChanged;
    }

    private void OnDisable()
    {
        if (targetStamina != null)
            targetStamina.OnStaminaChanged -= HandleStaminaChanged;
    }

    private void Start()
    {
        if (targetStamina != null)
            HandleStaminaChanged(targetStamina.CurrentStamina, targetStamina.MaxStamina);
    }

    private void HandleStaminaChanged(float current, float max)
    {
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = max;
            staminaSlider.value = current;
        }
        if(easeRoutine!=null) StopCoroutine(easeRoutine);
        easeRoutine = StartCoroutine(SmoothEaseBar(current));
    }

    private IEnumerator SmoothEaseBar(float current)
    {
        while (Mathf.Abs(easeSlider.value - current) > 0.01f)
        {
            easeSlider.value = Mathf.Lerp(easeSlider.value, current, lerpSpeed);
            yield return null;
        }
        easeSlider.value = current;
        easeRoutine = null;
    }
}
