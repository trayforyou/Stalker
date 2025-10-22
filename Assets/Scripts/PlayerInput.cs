using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private const string JUMP = "Jump";
    private const string MOUSE_Y = "Mouse Y";
    private const string MOUSE_X = "Mouse X";
    private const string VERTICAL = "Vertical";
    private const string HORIZONTAL = "Horizontal";

    private Vector3 _oldMousePosition;
    private float _oldHorizontalValue = 0;
    private float _oldVerticalValue = 0;
    private bool _isMoveMouse;
    private bool _isButtonPressed;

    public event Action Jumping;
    public event Action<Vector2> MousePositionChanged;
    public event Action<float> ChangedHorizontal;
    public event Action<float> ChangedVertical;

    private void Update()
    {
        if (Input.GetButtonDown(JUMP))
            Jumping?.Invoke();

        RefreshHorizontal();
        RefreshVertical();
        RefreshMousePosition();
    }

    private void RefreshHorizontal()
    {
        if (_oldHorizontalValue == Input.GetAxisRaw(HORIZONTAL))
            return;

        _oldHorizontalValue = Input.GetAxisRaw(HORIZONTAL);
        ChangedHorizontal?.Invoke(_oldHorizontalValue);
    }

    private void RefreshVertical()
    {
        if (_oldVerticalValue == Input.GetAxisRaw(VERTICAL))
            return;

        _oldVerticalValue = Input.GetAxisRaw(VERTICAL);
        ChangedVertical?.Invoke(_oldVerticalValue);
    }

    private void RefreshMousePosition()
    {
        if (_oldMousePosition == Input.mousePosition)
            return;

        _oldMousePosition = Input.mousePosition;
        MousePositionChanged?.Invoke(new Vector2(Input.GetAxis(MOUSE_X), Input.GetAxis(MOUSE_Y)));
    }
}