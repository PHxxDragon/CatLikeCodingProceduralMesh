using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ProceduralMeshes.Streams;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProceduralMeshes
{
    public interface IMeshStream
    {
        public void Setup(Mesh.MeshData data, Bounds bounds, int vertexCount, int indexCount);
        public void SetVertex(int index, Vertex data);
        public void SetTriangle(int index, int3 triangle);
    }
    
    public interface IMeshGenerator
    {
        public void Execute<TMeshStream> (int i, TMeshStream stream) where TMeshStream : struct, IMeshStream;
        public int VertexCount { get; }
        public int IndexCount { get; }
        public int JobLength { get; }
        public Bounds Bounds { get; }
    }

    [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, CompileSynchronously = true)]
    public struct MeshJob<G, S> : IJobFor where G : struct, IMeshGenerator where S : struct, IMeshStream
    {
        public static JobHandle ScheduleParallel(Mesh mesh, Mesh.MeshData meshData, JobHandle dependency)
        {
            var job = new MeshJob<G, S>();
            job._stream.Setup(meshData, mesh.bounds = job._generator.Bounds, job._generator.VertexCount, job._generator.IndexCount);
            return job.ScheduleParallel(job._generator.JobLength, 1, dependency);
        }
        
        private G _generator;
        [WriteOnly]
        private S _stream;
        public void Execute(int index)
        {
            _generator.Execute(index, _stream);
        }
    }

    public struct SingleStream : IMeshStream
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct Stream0
        {
            public float3 position, normal;
            public float4 tangent;
            public float2 texCoord0;
        }

        [NativeDisableContainerSafetyRestriction]
        private NativeArray<Stream0> _stream0;
        
        [NativeDisableContainerSafetyRestriction]
        private NativeArray<TriangleUInt16> _triangles;
        
        public void Setup(Mesh.MeshData meshData, Bounds bounds, int vertexCount, int indexCount)
        {
            var descriptor = new NativeArray<VertexAttributeDescriptor>(
                4, Allocator.Temp, NativeArrayOptions.UninitializedMemory
            );
            descriptor[0] = new VertexAttributeDescriptor(dimension: 3);
            descriptor[1] = new VertexAttributeDescriptor(
                VertexAttribute.Normal, dimension: 3
            );
            descriptor[2] = new VertexAttributeDescriptor(
                VertexAttribute.Tangent, dimension: 4
            );
            descriptor[3] = new VertexAttributeDescriptor(
                VertexAttribute.TexCoord0, dimension: 2
            );
            meshData.SetVertexBufferParams(vertexCount, descriptor);
            descriptor.Dispose();

            meshData.SetIndexBufferParams(indexCount, IndexFormat.UInt16);
			
            meshData.subMeshCount = 1;
            meshData.SetSubMesh(0, 
                new SubMeshDescriptor(0, indexCount) { bounds = bounds, vertexCount = vertexCount}, 
                MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices
            );

            _stream0 = meshData.GetVertexData<Stream0>();
            _triangles = meshData.GetIndexData<ushort>().Reinterpret<TriangleUInt16>(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetVertex(int index, Vertex vertex)
        {
            _stream0[index] = new Stream0()
            {
                position = vertex.Position,
                normal = vertex.Normal,
                tangent = vertex.Tangent,
                texCoord0 = vertex.TEXCoord0
            };
        }

        public void SetTriangle(int index, int3 triangle)
        {
            _triangles[index] = triangle;
        }
    }
    
    public struct MultiStream : IMeshStream
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct Stream0
        {
            public float3 position, normal;
            public float4 tangent;
            public float2 texCoord0;
        }

        [NativeDisableContainerSafetyRestriction]
        private NativeArray<Stream0> _stream0;
        
        [NativeDisableContainerSafetyRestriction]
        private NativeArray<TriangleUInt16> _triangles;
        
        public void Setup(Mesh.MeshData meshData, Bounds bounds, int vertexCount, int indexCount)
        {
            var descriptor = new NativeArray<VertexAttributeDescriptor>(
                4, Allocator.Temp, NativeArrayOptions.UninitializedMemory
            );
            descriptor[0] = new VertexAttributeDescriptor(dimension: 3);
            descriptor[1] = new VertexAttributeDescriptor(
                VertexAttribute.Normal, dimension: 3
            );
            descriptor[2] = new VertexAttributeDescriptor(
                VertexAttribute.Tangent, dimension: 4
            );
            descriptor[3] = new VertexAttributeDescriptor(
                VertexAttribute.TexCoord0, dimension: 2
            );
            meshData.SetVertexBufferParams(vertexCount, descriptor);
            descriptor.Dispose();

            meshData.SetIndexBufferParams(indexCount, IndexFormat.UInt16);
			
            meshData.subMeshCount = 1;
            meshData.SetSubMesh(0, 
                new SubMeshDescriptor(0, indexCount) { bounds = bounds, vertexCount = vertexCount}, 
                MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices
            );

            _stream0 = meshData.GetVertexData<Stream0>();
            _triangles = meshData.GetIndexData<ushort>().Reinterpret<TriangleUInt16>(2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetVertex(int index, Vertex vertex)
        {
            _stream0[index] = new Stream0()
            {
                position = vertex.Position,
                normal = vertex.Normal,
                tangent = vertex.Tangent,
                texCoord0 = vertex.TEXCoord0
            };
        }

        public void SetTriangle(int index, int3 triangle)
        {
            _triangles[index] = triangle;
        }
    }
    
    public struct Vertex 
    {
        public float3 Position, Normal;
        public float4 Tangent;
        public float2 TEXCoord0;
    }
}
