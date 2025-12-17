using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;


partial struct BrickSpawnerSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<BrickSpawnerData>();
    }
    public void OnUpdate(ref SystemState state)
    {

        var spawner =  SystemAPI.GetSingletonRW<BrickSpawnerData>();
        if (spawner.ValueRO.wereSpawned)
            return;
        float lengthCount = (math.abs(spawner.ValueRO.max.x - spawner.ValueRO.min.x)/3);
        float heightCount = (math.abs(spawner.ValueRO.max.y - spawner.ValueRO.min.y)/2);

        float lengthPadding = (lengthCount - (int)lengthCount); /// lengthCount;
        float heightPadding = (heightCount - (int)heightCount); /// heightCount;
        var ecb = new EntityCommandBuffer(Allocator.Temp);

        for (int i = 0; i < (int)lengthCount; i++)
        {
            float xOffset = (i+lengthPadding) * 3 ;
            for (int k = 0; k < (int)heightCount; k++)
            {
                float yOffset = (k+heightPadding) * 2;

                var entity = state.EntityManager.Instantiate(spawner.ValueRO.brickPrefab);
                LocalTransform transform = state.EntityManager.GetComponentData<LocalTransform>(entity);

                transform.Position = (spawner.ValueRO.min + new float3(xOffset, yOffset, 0));

                ecb.SetComponent<LocalTransform>(entity, transform);
                var brickData = new BrickComponentData
                {
                    health = 3
                };
                ecb.AddComponent<BrickComponentData>(entity, brickData);
            }
        }

        spawner.ValueRW.wereSpawned = true;
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}
