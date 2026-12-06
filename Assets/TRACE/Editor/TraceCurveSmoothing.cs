using System;
using System.Collections.Generic;
using UnityEngine;

// Editor-only, bounded curve fairing. Does not move the source mesh.
public static class TraceCurveSmoothing {
 public static float Limit(int strength){return strength==1?.002f:strength==2?.005f:strength>=3?.009f:0;}
 public static List<Vector3> Apply(List<Vector3> input,int strength){
  strength=Mathf.Clamp(strength,0,3);if(strength==0||input.Count<3)return input;
  bool closed=(input[0]-input[input.Count-1]).sqrMagnitude<1e-10f;
  float radius=strength==1?.012f:strength==2?.024f:.040f,limit=Limit(strength);
  var arc=new float[input.Count];for(int i=1;i<input.Count;i++)arc[i]=arc[i-1]+Vector3.Distance(input[i-1],input[i]);
  float length=arc[arc.Length-1];if(length<radius*3)return input;
  int steps=Mathf.CeilToInt(length/(radius/8));if(steps>32000)throw new Exception("線が長すぎます。元モデルを整理してください。");
  int count=closed?steps:steps+1;float step=length/steps;var original=new Vector3[count];int segment=1;
  for(int i=0;i<count;i++){float distance=i*step;while(segment<arc.Length-1&&arc[segment]<distance)segment++;original[i]=Vector3.Lerp(input[segment-1],input[segment],Mathf.InverseLerp(arc[segment-1],arc[segment],distance));}
  // Keep isolated, explicit corners exactly. Otherwise uniform sampling itself
  // could shortcut a corner before the smoothing weights get a chance to protect it.
  var pinned=new bool[count];for(int i=1;i<input.Count-1;i++){
   var incoming=input[i]-input[i-1];var outgoing=input[i+1]-input[i];
   if(incoming.magnitude>=radius&&outgoing.magnitude>=radius&&Vector3.Angle(incoming,outgoing)>=65){int at=Mathf.Clamp(Mathf.RoundToInt(arc[i]/step),0,count-1);original[at]=input[i];pinned[at]=true;}
  }
  var weights=new float[count];int reach=Mathf.CeilToInt(radius/step),cornerReach=reach*2;
  for(int i=0;i<count;i++){
   int before=closed?(i-cornerReach%count+count)%count:Math.Max(0,i-cornerReach);
   int after=closed?(i+cornerReach)%count:Math.Min(count-1,i+cornerReach);
   float turn=Vector3.Angle(original[i]-original[before],original[after]-original[i]);
   weights[i]=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(35,65,turn));
   if(!closed)weights[i]*=Mathf.Clamp01(Math.Min(i,count-1-i)/(float)reach);if(pinned[i])weights[i]=0;
  }
  var current=(Vector3[])original.Clone();
  for(int pass=0;pass<3;pass++){var next=new Vector3[count];for(int i=0;i<count;i++){
   Vector3 sum=Vector3.zero;float total=0;
   for(int offset=-reach;offset<=reach;offset++){int j=i+offset;if(closed)j=(j%count+count)%count;else if(j<0||j>=count)continue;float u=offset*step/radius;float w=Mathf.Exp(-2*u*u);sum+=current[j]*w;total+=w;}
   Vector3 candidate=Vector3.Lerp(current[i],sum/total,.65f*weights[i]);
   next[i]=original[i]+Vector3.ClampMagnitude(candidate-original[i],limit*weights[i]);
  }current=next;}
  var result=new List<Vector3>(current);if(closed)result.Add(result[0]);else{result[0]=input[0];result[result.Count-1]=input[input.Count-1];}return result;
 }
}
