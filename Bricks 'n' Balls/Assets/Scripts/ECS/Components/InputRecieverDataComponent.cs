using Unity.Entities;
using Unity.Mathematics;
public struct InputRecieverDataComponent : IComponentData
{
    public float2 moveVector;
    public bool start;
}
