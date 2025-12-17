using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;

partial struct BrickColorSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerComponentData>();
        state.RequireForUpdate<BallComponentData>();
    }
    public void OnUpdate(ref SystemState state)
    {
        int pointsToAdd = 0;
        foreach (var (brick,brickHaloColor, brickColor) in
                 SystemAPI.Query<
                     RefRO<BrickComponentData>,
                     RefRW<URPMaterialPropertyEmissionColor>,
                     RefRW<URPMaterialPropertyBaseColor>>()
                     .WithChangeFilter<BrickComponentData>())
        {
            float4 color;
            float4 haloColor;
            
            switch (brick.ValueRO.health)
            {
                case 1:
                    haloColor = new float4(2, 0, 0, 1);
                    color =     new float4(1, 0, 0, 1);
                    pointsToAdd += 1;
                    break;
                case 2:
                    haloColor = new float4(2, 2, 0, 1);
                    color =     new float4(1, 1, 0, 1);
                    pointsToAdd += 1;
                    break;
                case 3: //freshly spawned one does NOT grant points
                    haloColor = new float4(0, 2, 0, 1);
                    color =     new float4(0, 1, 0, 1);
                    break;
                default:
                    haloColor = new float4(0, 0, 0, 1);
                    color =     new float4(0, 0, 0, 1);
                    pointsToAdd += 1;

                    break;
            }
            brickColor.ValueRW.Value = color;
            brickHaloColor.ValueRW.Value = haloColor;

        }
        if(pointsToAdd>0)
        {
            var playerData = SystemAPI.GetSingletonRW<PlayerComponentData>();
            playerData.ValueRW.Score += pointsToAdd;
        }    
    }
}
