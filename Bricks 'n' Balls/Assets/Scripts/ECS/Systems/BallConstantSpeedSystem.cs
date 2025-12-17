using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial class BallConstantSpeedSystem : SystemBase
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BallComponentData>();
    }
    protected override void OnUpdate()
    {
        foreach (var velocity in
       SystemAPI.Query<RefRW<PhysicsVelocity>>().WithAll<BallComponentData>())
        {
            float3 v = velocity.ValueRO.Linear;
            v.z = 0f;
            float speed = Math.NormalizeWithLength(
                v,
                out float3 dir
            );

            velocity.ValueRW.Linear = dir * 10f;
            

        }
    }
}
