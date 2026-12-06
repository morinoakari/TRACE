using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class TraceStroke { public string name="Stroke"; public int part; [Range(0,2)] public int level; public Vector3[] points; }
public class TraceGuideData : ScriptableObject {
 public string title; public int category; public string[] parts={"本体","頭部","腕・前脚","脚・土台","翼・装飾","尾・小物"};
 public List<TraceStroke> strokes=new List<TraceStroke>();
}
