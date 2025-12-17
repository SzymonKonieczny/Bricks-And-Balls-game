using Unity.Burst;
using Unity.Entities;
using static UnityEngine.EventSystems.EventTrigger;

partial struct DestroyTaggedSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<DestroyTagDataComponent>();
    }
    public void OnUpdate(ref SystemState state)
    {
    var ecb = SystemAPI
    .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
    .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var entity in SystemAPI.Query<DestroyTagDataComponent>().WithEntityAccess())
        {
            ecb.DestroyEntity(entity.Item2);
        }
    }

}
