using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.UIElements;


public struct EnableCollisionEventsTag : IComponentData { }


partial struct BallSpawnerSystem : ISystem
{
    float timeSinceLastSpawn;
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BallSpawnerData>();
        timeSinceLastSpawn = 0;
    }

    public void OnUpdate(ref SystemState state)
    {

        var spawner =  SystemAPI.GetSingletonRW<BallSpawnerData>();
        timeSinceLastSpawn += SystemAPI.Time.DeltaTime;

        if (spawner.ValueRO.amountToSpawn>0 && timeSinceLastSpawn > 0.3f)
        {
            var ecb = SystemAPI
            .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);
            Debug.Log("Spawner system spawning balls!");

            var entity = ecb.Instantiate(spawner.ValueRO.BallPrefab);

            ecb.SetComponent(entity,
                LocalTransform.FromPosition(spawner.ValueRO.positionSpawn));

            ecb.SetComponent(entity, new PhysicsVelocity
            {
                Linear = new float3(1, 2, 0)
            });
            spawner.ValueRW.amountToSpawn = spawner.ValueRO.amountToSpawn - 1;
            timeSinceLastSpawn = 0;

            ecb.AddComponent<BallComponentData>(entity);
            ecb.AddComponent<EnableCollisionEventsTag>(entity);

        }

        //  LocalTransform transform = state.EntityManager.GetComponentData<LocalTransform>(spawner);
        //  state.EntityManager.SetComponentData<LocalTransform>(entity,LocalTransform.FromPosition())

    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
