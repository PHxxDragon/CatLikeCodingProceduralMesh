using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace SimpleProceduralMesh
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class AdvancedMultiStreamProceduralMesh : MonoBehaviour {
        private void OnEnable ()
        {
            const int vertexAttributeCount = 4;
            const int vertexCount = 4;
            const int triangleIndexCount = 6;
            
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            var meshData = meshDataArray[0];
           
            var vertexAttributes = new NativeArray<VertexAttributeDescriptor>(
                vertexAttributeCount, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            vertexAttributes[0] = new VertexAttributeDescriptor(dimension: 3);
            vertexAttributes[1] = new VertexAttributeDescriptor(VertexAttribute.Normal, dimension: 3, stream:1);
            vertexAttributes[2] = new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float16, 4, 2);
            vertexAttributes[3] = new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2, 3);
            
            meshData.SetVertexBufferParams(vertexCount, vertexAttributes);
            vertexAttributes.Dispose();

            var positions = meshData.GetVertexData<float3>();
            positions[0] = 0f;
            positions[1] = right();
            positions[2] = up();
            positions[3] = float3(1f, 1f, 0f);
            
            var normals = meshData.GetVertexData<float3>(1);
            normals[0] = normals[1] = normals[2] = normals[3] = back();
            
            var tangents = meshData.GetVertexData<half4>(2);
            tangents[0] = tangents[1] = tangents[2] = tangents[3] = half4((half)1f, (half)0f, (half)0f, (half)(-1f));
            
            var texCoords = meshData.GetVertexData<half2>(3);
            texCoords[0] = (half2)0f;
            texCoords[1] = half2((half)1f, (half)0f);
            texCoords[2] = half2((half)0f, (half)1f);
            texCoords[3] = (half2)1f;
            
            meshData.SetIndexBufferParams(triangleIndexCount, IndexFormat.UInt16);
            var triangleIndices = meshData.GetIndexData<ushort>();
            triangleIndices[0] = 0;
            triangleIndices[1] = 2;
            triangleIndices[2] = 1;
            triangleIndices[3] = 1;
            triangleIndices[4] = 2;
            triangleIndices[5] = 3;

            var bounds = new Bounds(new Vector3(0.5f, 0.5f), new Vector3(1f, 1f));
            
            meshData.subMeshCount = 1;
            meshData.SetSubMesh(0, new SubMeshDescriptor(0, triangleIndexCount)
            {
                bounds = bounds,
                vertexCount = vertexCount
            }, MeshUpdateFlags.DontRecalculateBounds);
            
            var mesh = new Mesh {
                bounds = bounds,
                name = "Procedural Mesh"
            };
            
            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh);
            GetComponent<MeshFilter>().mesh = mesh;
        }
    }
}