using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class BrickSpawnerAuthoring : MonoBehaviour
{
    public Transform min;
    public Transform max;
    public GameObject brickPrefab;
    public class BrickSpawnerBaker : Baker<BrickSpawnerAuthoring>
    {
        public override void Bake(BrickSpawnerAuthoring authoring)
        {
            var e = GetEntity(TransformUsageFlags.None);
            AddComponent(e, new BrickSpawnerData()
            {
                brickPrefab = GetEntity(authoring.brickPrefab, TransformUsageFlags.Dynamic),
                min = authoring.min.position,
                max = authoring.max.position
            });
        }
    }


}


public struct BrickSpawnerData: IComponentData
{
    public float3 max;
    public float3 min;
    public Entity brickPrefab;
    public bool wereSpawned;

}
