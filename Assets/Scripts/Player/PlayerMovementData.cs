using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Scriptable Objects/PlayerMovementData")]
public class PlayerMovementData : ScriptableObject
{
    [Header("Movement Data")]
    public float WalkMaxSpeed;
    public float Acceleration;
    [HideInInspector] public float AccelerationAmount;
    public float Deceleration;
    [HideInInspector] public float DecelerationAmount;
    public float RunMultiplier;

    [Header("Input Data")]
    public float InputBufferTime;

    private void OnValidate()
    {
        AccelerationAmount = 50 * Acceleration / WalkMaxSpeed;
        DecelerationAmount = 50 * Deceleration / WalkMaxSpeed;

        Acceleration = Mathf.Clamp(Acceleration, 0.01f, WalkMaxSpeed);
        Deceleration = Mathf.Clamp(Deceleration, 0.01f, WalkMaxSpeed);
    }
}
