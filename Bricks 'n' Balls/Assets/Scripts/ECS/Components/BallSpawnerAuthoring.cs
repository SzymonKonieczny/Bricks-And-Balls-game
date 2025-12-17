using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public class BallSpawnerAuthoring : MonoBehaviour
{
    public int count = 1;
    public GameObject BallPrefab;
    public class BallBaker : Baker<BallSpawnerAuthoring>
    {
        public override void Bake(BallSpawnerAuthoring authoring)
        {
            var e = GetEntity( TransformUsageFlags.Dynamic);
            AddComponent(e, new BallSpawnerData()
            {
                BallPrefab = GetEntity(authoring.BallPrefab, TransformUsageFlags.Dynamic),
                positionSpawn = authoring.transform.position
            });
        }
    }
}
public struct BallSpawnerData : IComponentData
{
    public Entity BallPrefab;
    public float3 positionSpawn;
    public int amountToSpawn;
    public bool wereSpawned;
}
