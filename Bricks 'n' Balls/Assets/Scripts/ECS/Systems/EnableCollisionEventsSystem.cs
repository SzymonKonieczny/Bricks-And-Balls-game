using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;

[UpdateInGroup(typeof(InitializationSystemGroup))]
[UpdateBefore(typeof(PhysicsInitializeGroup))]
partial struct EnableCollisionEventsSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EnableCollisionEventsTag>();
    }
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI
            .GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);

        foreach (var (colliderRW, entity) in
                 SystemAPI.Query<RefRW<PhysicsCollider>>()
                 .WithAll<EnableCollisionEventsTag>()
                 .WithEntityAccess())
        {
            ref PhysicsCollider collider = ref colliderRW.ValueRW;

            if (!collider.IsValid)
                continue;

            // Clone the collider blob
            var cloned = collider.Value.Value.Clone();

            unsafe
            {
                var colliderPtr = (Collider*)cloned.GetUnsafePtr();
                var c = (SphereCollider*)colliderPtr;
                var m = c->Material;
                m.CollisionResponse |= CollisionResponsePolicy.CollideRaiseCollisionEvents;
                c->Material = m;
            }

            collider.Value = cloned;

            ecb.SetComponent(entity, new PhysicsCollider { Value = cloned });
            ecb.RemoveComponent<EnableCollisionEventsTag>(entity);
        }
    }
}
