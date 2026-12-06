using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public static class TraceMesh {
 public static Mesh Bake(TraceGuideData data) {
  var v=new List<Vector3>();var n=new List<Vector3>();var uv=new List<Vector2>();var meta=new List<Vector2>();var tri=new List<int>();
  foreach(var s in data.strokes){if(s.points==null||s.points.Length<2)continue;int start=v.Count;float len=0;
   for(int i=0;i<s.points.Length;i++) {if(i>0)len+=Vector3.Distance(s.points[i],s.points[i-1]);Vector3 t=s.points[Mathf.Min(i+1,s.points.Length-1)]-s.points[Mathf.Max(0,i-1)];if(t.sqrMagnitude<.000001f)t=Vector3.up;t.Normalize();Vector3 a=Vector3.Cross(t,Mathf.Abs(t.y)<.9f?Vector3.up:Vector3.right).normalized,b=Vector3.Cross(t,a);
    for(int j=0;j<6;j++){float r=j*Mathf.PI/3;v.Add(s.points[i]);n.Add(a*Mathf.Cos(r)+b*Mathf.Sin(r));uv.Add(new Vector2(len,0));meta.Add(new Vector2(s.part,s.level));}
    if(i>0)for(int j=0;j<6;j++){int a0=start+(i-1)*6+j,a1=start+(i-1)*6+(j+1)%6,b0=start+i*6+j,b1=start+i*6+(j+1)%6;tri.AddRange(new[]{a0,b1,b0,a0,a1,b1});}
   }
   int m=v.Count;Vector3[] dirs={Vector3.up,Vector3.down,Vector3.left,Vector3.right,Vector3.forward,Vector3.back};foreach(var d in dirs){v.Add(s.points[0]);n.Add(d);uv.Add(Vector2.zero);meta.Add(new Vector2(s.part,s.level+10));}int[] faces={0,4,3,0,2,4,0,5,2,0,3,5,1,3,4,1,4,2,1,2,5,1,5,3};foreach(int id in faces)tri.Add(m+id);
  }
  var mesh=new Mesh();mesh.name=data.title;mesh.indexFormat=v.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16;mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetUVs(0,uv);mesh.SetUVs(1,meta);mesh.SetTriangles(tri,0);mesh.RecalculateBounds();var bounds=mesh.bounds;bounds.Expand(.15f);mesh.bounds=bounds;return mesh;
 }
 public static void Normalize(TraceGuideData d){var b=new Bounds();bool first=true;foreach(var s in d.strokes)foreach(var p in s.points){if(first){b=new Bounds(p,Vector3.zero);first=false;}else b.Encapsulate(p);}float scale=1.8f/Mathf.Max(.01f,Mathf.Max(b.size.x,Mathf.Max(b.size.y,b.size.z)));foreach(var s in d.strokes)for(int i=0;i<s.points.Length;i++)s.points[i]=(s.points[i]-b.center)*scale;}
}
