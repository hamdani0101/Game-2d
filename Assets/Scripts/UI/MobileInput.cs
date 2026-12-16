using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static bool moveLeft;
    public static bool moveRight;
    public static bool jump;
    public static bool attack;

    [SerializeField] private GameObject mobileControls;
    [SerializeField] private bool forceShowMobileUI = false;

    private void Start()
    {
        bool showMobileUI = forceShowMobileUI;

#if UNITY_ANDROID || UNITY_IOS
        showMobileUI = true;

#elif UNITY_WEBGL && !UNITY_EDITOR
        showMobileUI = DeviceDetector.IsMobile();

#else
        showMobileUI = false;
#endif

        mobileControls.SetActive(showMobileUI);
    }

    public static void ResetInput()
    {
        moveLeft = false;
        moveRight = false;
        jump = false;
        attack = false;
    }
}