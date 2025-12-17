using Unity.Burst;
using Unity.Entities;
using UnityEngine;

partial class InputSystem : SystemBase
{
    public ControlInputActions inputActions = null;
    protected override void OnCreate()
    {
        inputActions = new ControlInputActions();
        inputActions.Enable();
    }

    protected override void OnUpdate()
    {

        foreach (var ControlReviever in SystemAPI.Query<RefRW<InputRecieverDataComponent>>())
        {
            ControlReviever.ValueRW.moveVector.x = inputActions.Player.Move.ReadValue<Vector2>().x;
            ControlReviever.ValueRW.start = inputActions.Player.Jump.WasPressedThisFrame();
        }
    }
}
