// Decompiled with JetBrains decompiler
// Type: GetTMProLeftVertex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class GetTMProLeftVertex : MonoBehaviour
{
  public Vector3[] vertices;
  public float[] vectorX;
  private TextMeshPro textMesh;

  private void Start()
  {
    this.textMesh = this.GetComponent<TextMeshPro>();
    this.vertices = this.textMesh.mesh.vertices;
  }

  public float GetLeftmostVertex() => this.textMesh.mesh.bounds.extents.x;
}
