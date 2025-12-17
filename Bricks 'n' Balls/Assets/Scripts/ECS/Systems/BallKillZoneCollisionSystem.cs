using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[UpdateAfter(typeof(PhysicsSimulationGroup))]
partial struct BallKillZoneCollisionSystem : ISystem
{
    public partial struct AddDeleteTagJob : ICollisionEventsJob
    {
        [ReadOnly] public ComponentLookup<BallComponentData> BallLookup;
        [ReadOnly] public ComponentLookup<BallKillZoneDataComponent> KZLookup;
        public EntityCommandBuffer ecb;
        public void Execute(CollisionEvent collisionEvent)
        {

            Entity a = collisionEvent.EntityA;
            Entity b = collisionEvent.EntityB;

            bool aBall = BallLookup.HasComponent(a);
            bool bBall = BallLookup.HasComponent(b);

            bool aKZ = KZLookup.HasComponent(a);
            bool bKZ = KZLookup.HasComponent(b);

            if (aBall && bKZ)
            {
                ecb.AddComponent<DestroyTagDataComponent>(a);
            }
            else if (bBall && aKZ)
            {
                ecb.AddComponent<DestroyTagDataComponent>(b);
            }
        }
    }

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BallKillZoneDataComponent>();
        state.RequireForUpdate<BallComponentData>();

    }
    public void OnUpdate(ref SystemState state)
    {
        var simulation = SystemAPI.GetSingleton<SimulationSingleton>();
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.TempJob);

        var job = new AddDeleteTagJob
        {
            BallLookup = SystemAPI.GetComponentLookup<BallComponentData>(true),
            KZLookup = SystemAPI.GetComponentLookup<BallKillZoneDataComponent>(true),
            ecb = ecb,
        };

        state.Dependency = job.Schedule(simulation, state.Dependency);
        state.Dependency.Complete();
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}
