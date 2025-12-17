using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class PlayerAuthoring : MonoBehaviour
{

    public class PlayerBaker : Baker<PlayerAuthoring>
    {
        public override void Bake(PlayerAuthoring authoring)
        {
            var e = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(e, new PlayerComponentData());
            AddComponent(e, new InputRecieverDataComponent());

           // var transform = LocalTransform.FromPosition(authoring.transform.position);
           // SetComponent<LocalTransform>(e, transform);
        }
    }

}


public struct PlayerComponentData : IComponentData
{
    public int Score;
}
