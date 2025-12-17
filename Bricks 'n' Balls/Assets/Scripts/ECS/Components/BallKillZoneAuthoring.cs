using Unity.Entities;
using UnityEngine;


public class BallKillZoneAuthoring : MonoBehaviour
{
    public class BallKillZoneBaker : Baker<BallKillZoneAuthoring>
    {
        public override void Bake(BallKillZoneAuthoring authoring)
        {
            var e = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(e, new BallKillZoneDataComponent());
        }
    }
}


public struct BallKillZoneDataComponent : IComponentData
{
    
}
