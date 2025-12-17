using Unity.Entities;
using UnityEditor.Search;

[UpdateInGroup(typeof(InitializationSystemGroup))]
public partial struct SceneInitSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<InitSceneTag>();
    }
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var entity in SystemAPI.Query<InitSceneTag>().WithEntityAccess())
        {
            // Create your singletons
            var ballSpawner = SystemAPI.GetSingletonRW<BallSpawnerData>();
            var brickSpawner = SystemAPI.GetSingletonRW<BrickSpawnerData>();
            ballSpawner.ValueRW.wereSpawned = false;
            brickSpawner.ValueRW.wereSpawned = false;
            // Destroy the dummy entity
            ecb.DestroyEntity(entity.Item2);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}
