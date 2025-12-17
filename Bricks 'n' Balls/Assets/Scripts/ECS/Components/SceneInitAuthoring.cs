using Unity.Entities;
using UnityEngine;

public class SceneInitAuthoring : MonoBehaviour
{
    class Baker : Baker<SceneInitAuthoring>
    {
        public override void Bake(SceneInitAuthoring authoring)
        {
            var e = GetEntity(TransformUsageFlags.None);
            AddComponent(e,new InitSceneTag());
        }
    }
}
public struct InitSceneTag : IComponentData { }