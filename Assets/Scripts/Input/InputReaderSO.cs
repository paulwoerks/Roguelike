using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
public class InputReaderSO : SO
{
    [SerializeField] string joystickName = "Movement";
    [SerializeField] float deadZone = 0.2f;
    public event UnityAction<float> MoveEvent = delegate { };
    public event UnityAction<Vector2> RotateEvent = delegate { };
    float intensity;
    Vector2 direction;
    public void OnUpdate()
    {
        intensity = UltimateJoystick.GetDistance(joystickName);

        if (intensity < deadZone)
            intensity = 0f;
        MoveEvent.Invoke(intensity);

        if (intensity >= deadZone)
        {
            direction = new Vector2(UltimateJoystick.GetHorizontalAxis(joystickName), UltimateJoystick.GetVerticalAxis(joystickName));
            RotateEvent.Invoke(direction);
        }
    }
}
