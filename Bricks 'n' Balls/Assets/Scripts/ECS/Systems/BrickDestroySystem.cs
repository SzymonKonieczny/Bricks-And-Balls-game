using Unity.Burst;
using Unity.Entities;

partial struct BrickDestroySystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BrickComponentData>();
    }
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);
        foreach (var brick in SystemAPI.Query<RefRO<BrickComponentData>>()
            .WithChangeFilter<BrickComponentData>().WithEntityAccess())
        {
            if (brick.Item1.ValueRO.health < 1)
            {
                ecb.AddComponent<DestroyTagDataComponent>(brick.Item2, new DestroyTagDataComponent());
            }
        }
    }

}
