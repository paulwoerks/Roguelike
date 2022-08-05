using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReaderSO : SO
{
    [SerializeField] string joystickName = "Movement";
    public event UnityAction<float> MoveEvent = delegate { };
    public event UnityAction<Vector2> RotateEvent = delegate { };
    float intensity;
    Vector2 direction;
    public void OnUpdate()
    {
        intensity = UltimateJoystick.GetDistance(joystickName);
        MoveEvent.Invoke(intensity);

        if (intensity > 0f)
        {
            direction = new Vector2(UltimateJoystick.GetHorizontalAxis(joystickName), UltimateJoystick.GetVerticalAxis(joystickName));
            RotateEvent.Invoke(direction);
        }
    }
}
