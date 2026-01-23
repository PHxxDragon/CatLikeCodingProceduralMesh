using UnityEngine;
using static Unity.Mathematics.math;

namespace ProceduralMeshes.Generators
{
    public struct SquareGrid : IMeshGenerator
    {
        public void Execute<TMeshStream>(int i, TMeshStream stream) where TMeshStream : struct, IMeshStream
        {
            
            var vertex = new Vertex();
            vertex.Normal.z = -1f;
            vertex.Tangent.xw = float2(1f, -1f);
            
            stream.SetVertex(0, vertex);

            vertex.Position = right();
            vertex.TEXCoord0 = float2(1f, 0f);
            stream.SetVertex(1, vertex);

            vertex.Position = up();
            vertex.TEXCoord0 = float2(0f, 1f);
            stream.SetVertex(2, vertex);

            vertex.Position = float3(1f, 1f, 0f);
            vertex.TEXCoord0 = 1f;
            stream.SetVertex(3, vertex);
            
            
            stream.SetTriangle(0, int3(0, 2, 1));
            stream.SetTriangle(1, int3(1, 2, 3));
        }

        public int VertexCount => 4;
        public int IndexCount => 6;
        public int JobLength => 1;
        public Bounds Bounds => new(new Vector3(0.5f, 0.5f), new Vector3(1f, 1f));
    }
}