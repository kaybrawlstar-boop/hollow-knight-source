// Decompiled with JetBrains decompiler
// Type: TextMeshSharpener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class TextMeshSharpener : MonoBehaviour
{
  private float lastPixelHeight = -1f;
  private TextMesh textMesh;

  private void Start()
  {
    this.textMesh = this.GetComponent<TextMesh>();
    this.resize();
  }

  private void Update()
  {
    if ((double) Camera.main.pixelHeight == (double) this.lastPixelHeight && (!Application.isEditor || Application.isPlaying))
      return;
    this.resize();
  }

  private void resize()
  {
    float pixelHeight = (float) Camera.main.pixelHeight;
    float num1 = Camera.main.orthographicSize * 2f / pixelHeight;
    float num2 = 128f;
    this.textMesh.characterSize = num1 * Camera.main.orthographicSize / Math.Max(this.transform.localScale.x, this.transform.localScale.y);
    this.textMesh.fontSize = (int) Math.Round((double) num2 / (double) this.textMesh.characterSize);
    this.lastPixelHeight = pixelHeight;
  }
}
