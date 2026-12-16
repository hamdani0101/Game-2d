using UnityEngine;
using UnityEngine.UI;

public enum TargetType
{
    Warrior,
    Princess
}

public class UIHealthBar : MonoBehaviour
{
    [SerializeField] private TargetType targetType;
    [SerializeField] private Image fillImage;

    private Entity target;

    private void Start()
    {
        target = targetType == TargetType.Warrior
            ? GameManager.Instance.player
            : GameManager.Instance.princess;
    }

   private void Update()
    {
        fillImage.fillAmount = target.HealthPercent;

    }
}