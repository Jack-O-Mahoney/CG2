using UnityEngine;
using System.Collections.Generic;

public class Model
{
   internal List<Vector3> vertices = new List<Vector3>();
   internal List<Vector3Int> faces = new List<Vector3Int>();
   internal List<Vector3Int> texture_index_list = new List<Vector3Int>();
   internal List<Vector2> text_coordinates = new List<Vector2>();
    

    public Model()
    {
        addVertices();
        addTextureCords();
        text_coordinates = converttoUV(1024f);
        addFaces();
       
    }
    private void addTextureCords()
    {
        //Front & Back TextCords
        text_coordinates.Add(new Vector2(135, 61)); //0
        text_coordinates.Add(new Vector2(251, 61)); //1
        text_coordinates.Add(new Vector2(449, 65)); //2
        text_coordinates.Add(new Vector2(569, 65)); //3
        text_coordinates.Add(new Vector2(97, 109)); //4
        text_coordinates.Add(new Vector2(174, 109)); //5
        text_coordinates.Add(new Vector2(212, 109)); //6
        text_coordinates.Add(new Vector2(289, 109)); //7
        text_coordinates.Add(new Vector2(409, 110)); //8
        text_coordinates.Add(new Vector2(489, 110)); //9
        text_coordinates.Add(new Vector2(529, 110)); //10
        text_coordinates.Add(new Vector2(608, 110)); //11
        text_coordinates.Add(new Vector2(97, 250));  //12
        text_coordinates.Add(new Vector2(174, 250)); //13
        text_coordinates.Add(new Vector2(212, 251)); //14
        text_coordinates.Add(new Vector2(489, 244)); //15
        text_coordinates.Add(new Vector2(529, 244)); //16
        text_coordinates.Add(new Vector2(608, 244)); //17
        text_coordinates.Add(new Vector2(135, 298)); //18
        text_coordinates.Add(new Vector2(174, 298)); //19
        text_coordinates.Add(new Vector2(529, 289)); //20
        text_coordinates.Add(new Vector2(569, 289)); //21
        //Top, Bottom & Side TextCords
        text_coordinates.Add(new Vector2(194, 380)); //22
        text_coordinates.Add(new Vector2(234, 380)); //23
        text_coordinates.Add(new Vector2(194, 430)); //24
        text_coordinates.Add(new Vector2(234, 430)); //25
        text_coordinates.Add(new Vector2(156, 453)); //26
        text_coordinates.Add(new Vector2(233, 453)); //27
        text_coordinates.Add(new Vector2(156, 501)); //28
        text_coordinates.Add(new Vector2(233, 501)); //29
        text_coordinates.Add(new Vector2(124, 532)); //30
        text_coordinates.Add(new Vector2(230, 532)); //31
        text_coordinates.Add(new Vector2(124, 570)); //32
        text_coordinates.Add(new Vector2(230, 570)); //33

    }
    private List<Vector2> converttoUV(float s)
    {
        List <Vector2> hold = new List<Vector2> ();
        foreach (Vector2 v in text_coordinates)
        {
            hold.Add(new Vector2(v.x / s, 1 - v.y / s));
            Debug.Log(hold[hold.Count - 1]);
        }
        return hold;
    }
    private void addFaces()
    {
        //Front Faces
        faces.Add(new Vector3Int(0, 5, 2)); texture_index_list.Add(new Vector3Int(0, 7, 4));  //0
        faces.Add(new Vector3Int(0, 1, 5)); texture_index_list.Add(new Vector3Int(0, 1, 7));  //1
        faces.Add(new Vector3Int(6, 8, 3)); texture_index_list.Add(new Vector3Int(6, 14, 5)); //2
        faces.Add(new Vector3Int(3, 8, 9)); texture_index_list.Add(new Vector3Int(5, 14, 13));//3
        faces.Add(new Vector3Int(7, 9, 11)); texture_index_list.Add(new Vector3Int(13, 19, 12));//4
        faces.Add(new Vector3Int(11, 9, 10)); texture_index_list.Add(new Vector3Int(12, 19, 18));//5

        //Back Faces
        faces.Add(new Vector3Int(12, 14, 13)); texture_index_list.Add(new Vector3Int(2, 11, 8));//0
        faces.Add(new Vector3Int(13, 14, 17)); texture_index_list.Add(new Vector3Int(2, 3, 11));//1
        faces.Add(new Vector3Int(15, 20, 18)); texture_index_list.Add(new Vector3Int(10, 16, 9));//2
        faces.Add(new Vector3Int(15, 21, 20)); texture_index_list.Add(new Vector3Int(10, 20, 15));//3
        faces.Add(new Vector3Int(19, 23, 21)); texture_index_list.Add(new Vector3Int(16, 17, 20)); //4
        faces.Add(new Vector3Int(23, 22, 21)); texture_index_list.Add(new Vector3Int(20, 17, 21)); //5

        //Top Faces
        faces.Add(new Vector3Int(0, 13, 1)); texture_index_list.Add(new Vector3Int(30, 33, 31)); //0 
        faces.Add(new Vector3Int(0, 12, 13)); texture_index_list.Add(new Vector3Int(30, 32, 33)); //1
        faces.Add(new Vector3Int(23, 19, 7)); texture_index_list.Add(new Vector3Int(28, 29, 27));//2
        faces.Add(new Vector3Int(23, 7, 11)); texture_index_list.Add(new Vector3Int(28, 27, 26));//3

        //Side Faces
        faces.Add(new Vector3Int(0, 2, 14)); texture_index_list.Add(new Vector3Int(27, 26, 28)); //0
        faces.Add(new Vector3Int(0, 14, 12)); texture_index_list.Add(new Vector3Int(27, 28, 29)); //1
        faces.Add(new Vector3Int(1, 17, 5)); texture_index_list.Add(new Vector3Int(26, 29, 27));//2
        faces.Add(new Vector3Int(1, 13, 17)); texture_index_list.Add(new Vector3Int(26, 28, 29)); //3
        faces.Add(new Vector3Int(15, 3, 7)); texture_index_list.Add(new Vector3Int(32, 30, 31));//4
        faces.Add(new Vector3Int(15, 7, 19)); texture_index_list.Add(new Vector3Int(32, 31, 33));//5
        faces.Add(new Vector3Int(18, 8, 6)); texture_index_list.Add(new Vector3Int(32, 31, 30));//6
        faces.Add(new Vector3Int(18, 20, 8)); texture_index_list.Add(new Vector3Int(32, 33, 31));//7

        //Bottom Face
        faces.Add(new Vector3Int(3, 14, 2)); texture_index_list.Add(new Vector3Int(27, 28, 26)); //0
        faces.Add(new Vector3Int(3, 15, 14)); texture_index_list.Add(new Vector3Int(27, 29, 28)); //1
        faces.Add(new Vector3Int(6, 5, 17)); texture_index_list.Add(new Vector3Int(26, 27, 29));//2
        faces.Add(new Vector3Int(6, 17, 18)); texture_index_list.Add(new Vector3Int(26, 29, 28));//3
        faces.Add(new Vector3Int(10, 23, 11)); texture_index_list.Add(new Vector3Int(27, 28, 26));//4
        faces.Add(new Vector3Int(10, 22, 23)); texture_index_list.Add(new Vector3Int(27, 29, 28));//5
        faces.Add(new Vector3Int(9, 8, 20)); texture_index_list.Add(new Vector3Int(26, 27, 29));//6
        faces.Add(new Vector3Int(9, 20, 21)); texture_index_list.Add(new Vector3Int(26, 29, 28));//7
        faces.Add(new Vector3Int(9, 22, 10)); texture_index_list.Add(new Vector3Int(23, 24, 22));//8
        faces.Add(new Vector3Int(9, 21, 22)); texture_index_list.Add(new Vector3Int(23, 25, 24));//9
    }


    private void addVertices()
    {
        //Front Vertices
        vertices.Add(new Vector3(-1.5f, 2.5f, -1f));  //0
        vertices.Add(new Vector3(1.5f, 2.5f, -1f));   //1
        vertices.Add(new Vector3(-2.5f, 1.5f, -1f));  //2
        vertices.Add(new Vector3(-0.5f, 1.5f, -1f));  //3
        vertices.Add(new Vector3(1.5f, 1.5f, -1f));   //4
        vertices.Add(new Vector3(2.5f, 1.5f, -1f));   //5
        vertices.Add(new Vector3(0.5f, 1.5f, -1f));   //6
        vertices.Add(new Vector3(-0.5f, -1.5f, -1f)); //7
        vertices.Add(new Vector3(0.5f, -1.5f, -1f));  //8
        vertices.Add(new Vector3(-0.5f, -2.5f, -1f)); //9
        vertices.Add(new Vector3(-1.5f, -2.5f, -1f)); //10
        vertices.Add(new Vector3(-2.5f, -1.5f, -1f)); //11

        //Back Vertices
        vertices.Add(new Vector3(-1.5f, 2.5f, 1f)); //12
        vertices.Add(new Vector3(1.5f, 2.5f, 1f)); //13
        vertices.Add(new Vector3(-2.5f, 1.5f, 1f)); //14
        vertices.Add(new Vector3(-0.5f, 1.5f, 1f)); //15
        vertices.Add(new Vector3(1.5f, 1.5f, -1f)); //16
        vertices.Add(new Vector3(2.5f, 1.5f, 1f)); //17
        vertices.Add(new Vector3(0.5f, 1.5f, 1f)); //18
        vertices.Add(new Vector3(-0.5f, -1.5f, 1f)); //19
        vertices.Add(new Vector3(0.5f, -1.5f, 1f)); //20
        vertices.Add(new Vector3(-0.5f, -2.5f, 1f)); //21
        vertices.Add(new Vector3(-1.5f, -2.5f, 1f)); //22
        vertices.Add(new Vector3(-2.5f, -1.5f, 1f)); //23

    }  


        public GameObject CreateUnityGameObject()
        {

       
        Mesh mesh = new Mesh();
        GameObject newGO = new GameObject();
     
        MeshFilter mesh_filter = newGO.AddComponent<MeshFilter>();
        MeshRenderer mesh_renderer = newGO.AddComponent<MeshRenderer>();

        List<Vector3> coords = new List<Vector3>();
        List<int> dummy_indices = new List<int>();
       List<Vector2> text_coords = new List<Vector2>();
        List<Vector3> normalz = new List<Vector3>();

        for (int i = 0; i < faces.Count; i++)
        {
            //Vector3 normal_for_face = normals[i];

            //normal_for_face = new Vector3(normal_for_face.x, normal_for_face.y, -normal_for_face.z);

            coords.Add(vertices[faces[i].x]); dummy_indices.Add(i * 3); text_coords.Add(text_coordinates[texture_index_list[i].x]);// normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].y]); dummy_indices.Add(i * 3 + 2); text_coords.Add(text_coordinates[texture_index_list[i].y]);// normalz.Add(normal_for_face);

            coords.Add(vertices[faces[i].z]); dummy_indices.Add(i * 3 + 1); text_coords.Add(text_coordinates[texture_index_list[i].z]); //normalz.Add(normal_for_face);
        }

        mesh.vertices = coords.ToArray();
        mesh.triangles = dummy_indices.ToArray();
        mesh.uv = text_coords.ToArray();
        mesh.normals = normalz.ToArray();
        mesh_filter.mesh = mesh;

        return newGO;
    }
}
