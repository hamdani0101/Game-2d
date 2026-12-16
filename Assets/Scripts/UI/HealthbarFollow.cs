using UnityEngine;

public class HealthbarFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0,1.2f,0);

    RectTransform rect;
    Camera cam;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 pos = cam.WorldToScreenPoint(target.position + offset);
        rect.position = pos;
    }
}