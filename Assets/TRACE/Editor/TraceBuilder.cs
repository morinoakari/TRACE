using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.TextCore.LowLevel;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;
using UdonSharp;
using UdonSharp.Compiler;
using UdonSharpEditor;
using VRC.SDK3.Components;

public static class TraceBuilder {
 public const string Root="Assets/TRACE",Gen=Root+"/Generated",Scene=Gen+"/TraceStudio.unity",Prefab=Gen+"/TRACE.prefab";
 static TMP_FontAsset font;
 [MenuItem("Ludo/TRACE/Open Studio")]public static void Open(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(Scene);}
 public static void Register(GameObject instance,TraceGuideData data){var p=instance.GetComponent<TraceController>();if(!p)throw new Exception("TRACE root required");string path=AssetDatabase.GetAssetPath(data),meshPath=Path.ChangeExtension(path,null)+"_Mesh.asset",thumbPath=Path.ChangeExtension(path,null)+"_Preview.png";var mesh=TraceMesh.Bake(data);Asset(mesh,meshPath);mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);RenderMesh(mesh,thumbPath,640);Undo.RecordObject(p,"Register TRACE guide");var meshes=p.guides.ToList();int index=meshes.FindIndex(x=>x==mesh);if(index<0){index=meshes.Count;meshes.Add(mesh);p.guides=meshes.ToArray();Array.Resize(ref p.thumbnails,index+1);Array.Resize(ref p.titles,index+1);Array.Resize(ref p.categories,index+1);Array.Resize(ref p.partNames,(index+1)*6);}p.thumbnails[index]=AssetDatabase.LoadAssetAtPath<Texture2D>(thumbPath);p.titles[index]=data.title;p.categories[index]=data.category;for(int i=0;i<6;i++)p.partNames[index*6+i]=i<data.parts.Length?data.parts[i]:"パーツ "+(i+1);UdonSharpEditorUtility.CopyProxyToUdon(p);EditorUtility.SetDirty(p);PrefabUtility.RecordPrefabInstancePropertyModifications(p);}
 public static void PreserveProgram(){var a=UdonSharpProgramAsset.GetProgramAssetForClass(typeof(TraceController)).SerializedProgramAsset;string path=AssetDatabase.GetAssetPath(a);if(!path.StartsWith(Root+"/")){string err=AssetDatabase.MoveAsset(path,Gen+"/Programs/"+a.name+".asset");if(err!="")throw new Exception(err);}}
 public static void Validate(){var p=UnityEngine.Object.FindObjectOfType<TraceController>();if(!p||p.guides.Length<3||p.partNames.Length!=p.guides.Length*6)throw new Exception("TRACE catalog invalid");if(p.guideRoot.GetComponentsInChildren<Collider>(true).Length>0)throw new Exception("Guide collider found");foreach(var m in p.guides)if(!m||m.vertexCount<20||m.vertexCount>150000)throw new Exception("Guide geometry invalid");foreach(var t in p.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Missing script");}
 static void Asset(UnityEngine.Object value,string path){var existing=AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);if(existing){if(value is Mesh){var src=(Mesh)value;var dst=(Mesh)existing;dst.Clear();dst.indexFormat=src.indexFormat;dst.vertices=src.vertices;dst.normals=src.normals;dst.uv=src.uv;dst.uv2=src.uv2;dst.triangles=src.triangles;dst.bounds=src.bounds;EditorUtility.SetDirty(dst);}else EditorUtility.CopySerialized(value,existing);}else AssetDatabase.CreateAsset(value,path);}
 static Material Mat(string name,Color color,string shader="Standard"){string path=Gen+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find(shader));AssetDatabase.CreateAsset(m,path);}m.color=color;return m;}
 static void Box(Transform parent,string name,Vector3 pos,Vector3 size,Material mat,bool collider){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;if(!collider)UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());}
 static RectTransform Rect(string name,Transform p,Vector2 pos,Vector2 size){var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(p,false);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
 static TMP_Text Label(Transform p,string text,float x,float y,float w,float h,float size){var r=Rect(text,p,new Vector2(x,y),new Vector2(w,h));var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=text;t.fontSize=size;t.richText=false;t.raycastTarget=false;t.alignment=TextAlignmentOptions.Center;t.color=new Color(.93f,.91f,.83f);return t;}
 static Image Button(Transform parent,string text,float x,float y,float w,float h,TraceController p,string method){var r=Rect(method,parent,new Vector2(x,y),new Vector2(w,h));var image=r.gameObject.AddComponent<Image>();image.color=new Color(.07f,.16f,.2f);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=image;Label(r,text,0,0,w-8,h-4,23);UnityEventTools.AddStringPersistentListener(b.onClick,UdonSharpEditorUtility.GetBackingUdonBehaviour(p).SendCustomEvent,method);return image;}
 public static void RenderMesh(Mesh mesh,string path,int size){var o=new GameObject("Temporary guide photo");o.layer=30;o.AddComponent<MeshFilter>().sharedMesh=mesh;var r=o.AddComponent<MeshRenderer>();var m=new Material(Shader.Find("TRACE/Guide"));m.SetColor("_Color",new Color(.46f,.95f,.87f,.85f));m.SetFloat("_Level",1);m.SetFloat("_Part",-1);m.SetFloat("_Markers",0);m.SetFloat("_Dash",0);m.SetFloat("_Width",.003f);r.sharedMaterial=m;var c=new GameObject("Temporary camera").AddComponent<Camera>();c.transform.position=new Vector3(2.7f,1.7f,-4);c.transform.LookAt(Vector3.zero);c.orthographic=true;c.orthographicSize=1.25f;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.025f,.055f,.075f);c.cullingMask=1<<30;SaveCamera(c,path,size,size);UnityEngine.Object.DestroyImmediate(o);UnityEngine.Object.DestroyImmediate(c.gameObject);UnityEngine.Object.DestroyImmediate(m);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer){importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=1024;importer.SaveAndReimport();}}
 public static void SaveCamera(Camera c,string path,int w,int h){var rt=new RenderTexture(w,h,24);rt.antiAliasing=4;c.targetTexture=rt;c.Render();var prev=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(w,h,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());RenderTexture.active=prev;c.targetTexture=null;UnityEngine.Object.DestroyImmediate(tex);rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
}
