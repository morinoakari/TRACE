using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using UdonSharp;
using UdonSharp.Compiler;
using UdonSharpEditor;
public static class TraceRepositoryVerify {
 static void A(bool ok,string message){if(!ok)throw new Exception(message);}
 public static void Check(){TraceBuilder.Validate();var p=UnityEngine.Object.FindObjectOfType<TraceController>();A(p.guides.Length==8&&p.thumbnails.Length==8&&p.titles.Length==8&&p.categories.Length==8&&p.partNames.Length==48,"Catalog arrays");A(p.guides.All(m=>m)&&p.thumbnails.All(t=>t),"Missing catalog assets");A(p.selected==0&&p.meshFilter.sharedMesh==p.guides[0],"Initial guide");A(p.guides.All(m=>!AssetDatabase.GetAssetPath(m).Contains("Mesh12")&&!AssetDatabase.GetAssetPath(m).Contains("Mesh24")),"Excluded mesh included");
  foreach(var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())foreach(var r in root.GetComponentsInChildren<Renderer>(true))foreach(var m in r.sharedMaterials)A(m&&m.shader&&m.shader.name!="Hidden/InternalErrorShader","Material/shader missing");
  foreach(var t in p.GetComponentsInChildren<TMP_Text>(true))A(t.font&&t.font.sourceFontFile&&t.font.material&&t.font.material.shader,"Japanese font references");
  var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TraceBuilder.Gen+"/Japanese.asset");A(font&&font.sourceFontFile,"Font source missing");string visible=string.Concat(p.GetComponentsInChildren<TMP_Text>(true).Select(t=>t.text))+string.Concat(p.titles)+string.Concat(p.partNames);visible=new string(visible.Where(c=>!char.IsControl(c)&&!char.IsWhiteSpace(c)).Distinct().ToArray());A(font.HasCharacters(visible,out uint[] missing,true,true),"Japanese glyphs missing: "+string.Join(",",missing??new uint[0]));
  var program=UdonSharpProgramAsset.GetProgramAssetForClass(typeof(TraceController));A(program&&program.SerializedProgramAsset&&program.SerializedProgramAsset.RetrieveProgram()!=null,"Udon program missing");
  A(Directory.GetFiles("Assets/TRACE/Generated/Guides","Guide*.asset").Length==8,"Unexpected guide file");
  var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);try{var r=TraceSurfaceExtractor.Extract(sphere,new TraceSurfaceExtractor.Settings{curveSmoothing=2});A(r.guide.strokes.Count>0,"Curve extraction unavailable");var mesh=TraceMesh.Bake(r.guide);A(mesh.vertexCount>0&&mesh.vertexCount<120000,"Curve mesh invalid");UnityEngine.Object.DestroyImmediate(mesh);UnityEngine.Object.DestroyImmediate(r.guide);}finally{UnityEngine.Object.DestroyImmediate(sphere);}
 }
 public static void Run(){
  string output="Verification/local";Directory.CreateDirectory(output);
  try{
   A(Application.unityVersion=="2022.3.22f1","Unity version changed");
   foreach(var id in new[]{"com.vrchat.base","com.vrchat.worlds"})
    A(File.ReadAllText("Packages/"+id+"/package.json").Contains("\"version\": \"3.10.3\""),"SDK version changed");
   EditorSceneManager.OpenScene(TraceBuilder.Scene);UdonSharpCompilerV1.CompileSync();Check();
   var roots=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
   foreach(var root in roots)foreach(var t in root.GetComponentsInChildren<Transform>(true))
    A(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Scene missing script");
   var prefab=PrefabUtility.LoadPrefabContents(TraceBuilder.Prefab);
   try{foreach(var t in prefab.GetComponentsInChildren<Transform>(true))
    A(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Prefab missing script");
    var c=prefab.GetComponent<TraceController>();A(c&&c.guides.Length==8&&c.guides.All(m=>m),"Prefab catalog");
   }finally{PrefabUtility.UnloadPrefabContents(prefab);}
   File.WriteAllText(output+"/EditorValidation.json","{\"status\":\"PASS\",\"unity\":\"2022.3.22f1\",\"sdk\":\"3.10.3\",\"guides\":8,\"missingScripts\":0,\"udonCompile\":\"PASS\",\"fontGlyphs\":\"PASS\",\"guideCreator\":\"PASS\",\"realVRChat\":\"NOT_TESTED\"}");
   EditorApplication.Exit(0);
  }catch(Exception e){File.WriteAllText(output+"/EditorError.txt",e.ToString());Debug.LogException(e);EditorApplication.Exit(1);}
 }
}
