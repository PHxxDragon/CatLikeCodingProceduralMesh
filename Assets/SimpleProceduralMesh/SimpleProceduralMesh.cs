using System;
using UnityEngine;

namespace SimpleProceduralMesh
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SimpleProceduralMesh : MonoBehaviour
    {
        private void OnEnable()
        {
            var mesh = new Mesh()
            {
                name = "Procedural Mesh",
            };

            mesh.vertices = new[]
            {
                Vector3.zero, Vector3.right, Vector3.up, new Vector3(1f, 1f)
            };

            mesh.normals = new[]
            {
                Vector3.back, Vector3.back, Vector3.back,
                Vector3.back
            };

            mesh.uv = new[]
            {
                Vector2.zero, Vector2.right, Vector2.up,
                Vector2.one
            };
            
            mesh.triangles = new[]
            {
                0, 1, 2, 0, 2, 1, 
                1, 2, 3, 1, 3, 2
            };
            
            mesh.tangents = new Vector4[] {
                new(1f, 0f, 0f, -1f),
                new(1f, 0f, 0f, -1f),
                new(1f, 0f, 0f, -1f),
                new(1f, 0f, 0f, -1f)
            };
            
            GetComponent<MeshFilter>().mesh = mesh;
        }
    }
}
