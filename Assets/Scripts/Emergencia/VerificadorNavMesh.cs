using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Garantiza que el NavMesh esté cargado/construido al iniciar la escena en el ejecutable.
[DefaultExecutionOrder(-100)]
public class VerificadorNavMesh : MonoBehaviour
{
    void Awake()
    {
        NavMeshSurface superficie = GetComponent<NavMeshSurface>();
        if (superficie != null && NavMesh.CalculateTriangulation().vertices.Length == 0)
        {
            superficie.BuildNavMesh();
        }
    }
}

