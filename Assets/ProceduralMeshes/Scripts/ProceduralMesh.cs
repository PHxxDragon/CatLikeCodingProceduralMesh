using ProceduralMeshes.Generators;
using UnityEngine;

namespace ProceduralMeshes.Scripts
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class ProceduralMesh: MonoBehaviour
    {
        private Mesh _mesh;

        private void Awake()
        {
            _mesh = new Mesh
            {
                name = "Procedural Mesh"
            };
            
            GenerateMesh();
            GetComponent<MeshFilter>().mesh = _mesh;
        }

        private void GenerateMesh()
        {
            var meshDataArray = Mesh.AllocateWritableMeshData(1);
            var meshData = meshDataArray[0];

            MeshJob<SquareGrid, SingleStream>.ScheduleParallel(_mesh, meshData, default).Complete();
            
            Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, _mesh);
        }
    }
}