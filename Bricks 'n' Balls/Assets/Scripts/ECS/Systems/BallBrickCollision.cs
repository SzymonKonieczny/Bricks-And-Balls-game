using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[UpdateAfter(typeof(PhysicsSimulationGroup))]
public partial struct BallBrickCollisionSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerComponentData>();
        state.RequireForUpdate<BallComponentData>();
        state.RequireForUpdate<BrickComponentData>();

    }
    public void OnUpdate(ref SystemState state)
    {
        var simulation = SystemAPI.GetSingleton<SimulationSingleton>();
        var playerData = SystemAPI.GetSingletonRW<PlayerComponentData>();

        var job = new BrickBallCollisionJob
        {
            BallLookup = SystemAPI.GetComponentLookup<BallComponentData>(true),
            BrickLookup = SystemAPI.GetComponentLookup<BrickComponentData>(false),
        };

        state.Dependency = job.Schedule(simulation, state.Dependency);
    }
}
