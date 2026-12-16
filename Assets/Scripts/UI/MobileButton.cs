using UnityEngine;
using UnityEngine.EventSystems;

public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType { Left, Right, Jump, Attack }
    public ButtonType buttonType;

    public void OnPointerDown(PointerEventData eventData)
    {
        SetState(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SetState(false);
    }

    void SetState(bool state)
    {
        switch (buttonType)
        {
            case ButtonType.Left:
                MobileInput.moveLeft = state;
                break;
            case ButtonType.Right:
                MobileInput.moveRight = state;
                break;
            case ButtonType.Jump:
                MobileInput.jump = state;
                break;
            case ButtonType.Attack:
                MobileInput.attack = state;
                break;
        }
    }
}
