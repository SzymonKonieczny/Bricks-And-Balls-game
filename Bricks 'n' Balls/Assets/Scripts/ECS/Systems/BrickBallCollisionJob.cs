using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using UnityEngine;

public partial struct BrickBallCollisionJob : ICollisionEventsJob
{
    [ReadOnly] public ComponentLookup<BallComponentData> BallLookup;
    public ComponentLookup<BrickComponentData> BrickLookup;

    public void Execute(CollisionEvent collision)
    {
        Entity a = collision.EntityA;
        Entity b = collision.EntityB;

        bool aBall = BallLookup.HasComponent(a);
        bool bBall = BallLookup.HasComponent(b);

        bool aBrick = BrickLookup.HasComponent(a);
        bool bBrick = BrickLookup.HasComponent(b);

        if (aBall && bBrick)
        {
            DamageBrick(b);
        }
        else if (bBall && aBrick)
        {
            DamageBrick(a);
        }
    }

    void DamageBrick(Entity brick)
    {
        var data = BrickLookup[brick];
        data.health--;
        BrickLookup[brick] = data;
    }
}
