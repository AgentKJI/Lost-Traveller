using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class BakeLevel : MonoBehaviour
{

    public NavMeshSurface surface2D;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    //surface2D.BuildNavMesh();
    //    surface2D.UpdateNavMesh(surface2D.navMeshData);

    //    Debug.Log("NavMesh rebuilt");
    //    Debug.Log("Surface sources: " + surface2D.navMeshData.sourceBounds);


    //}



    IEnumerator Start() // delayed start to ensure level is fully spawned before baking navmesh
    {

        yield return null;     
        yield return null;      
        yield return new WaitForEndOfFrame(); 

        surface2D.BuildNavMesh();
    }

}
