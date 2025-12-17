using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial class PlayerMovementSystem : SystemBase
{
    float speed = 15f;
    protected override void OnCreate()
    {

    }
    protected override void OnUpdate()
    {
        foreach (var (input, velocity,transform) in
            SystemAPI.Query<RefRO<InputRecieverDataComponent>,RefRW<PhysicsVelocity>, RefRW<LocalTransform>>()
            .WithAll<PlayerComponentData>())
        {
            var moveVec = input.ValueRO.moveVector;
            velocity.ValueRW.Linear = new float3(moveVec.x, moveVec.y, 0) * speed;
            velocity.ValueRW.Angular = new float3(0, 0, 0);

            transform.ValueRW.Rotation.value = quaternion.EulerXYZ(0, 0, math.radians(90f)).value; //rigidbody rotation freeze constraint does not seem to bake into the entities
            var ballSpawner = SystemAPI.GetSingletonRW<BallSpawnerData>();
            if(input.ValueRO.start && !ballSpawner.ValueRO.wereSpawned)
            {
                ballSpawner.ValueRW.amountToSpawn = 10;
                ballSpawner.ValueRW.positionSpawn = transform.ValueRO.Position + new float3(0,1,0);
                ballSpawner.ValueRW.wereSpawned = true;
            }
        }
    }
}
