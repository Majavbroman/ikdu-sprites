using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour, Inputs.IPlayerActions
{
    public Action<Vector2> MoveEvent;
    public Action<bool> RunEvent;

    private Inputs inputs;

    private void Awake()
    {
        ServiceLocator.ForSceneOf(this).Register(this as InputReader);
    }

    private void OnEnable()
    {
        if (inputs == null)
        {
            inputs = new Inputs();
            inputs.Player.SetCallbacks(this);
        }
        inputs.Player.Enable();
    }

    private void OnDisable()
    {
        inputs.Player.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        MoveEvent?.Invoke(input);
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        bool isRunning = context.ReadValueAsButton();

        RunEvent?.Invoke(isRunning);
    }
}
