// Decompiled with JetBrains decompiler
// Type: GateSnap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class GateSnap : MonoBehaviour
{
  private float snapX = 0.5f;
  private float snapY = 0.5f;

  private void Update()
  {
    Vector2 position = (Vector2) this.transform.position;
    position.x = Mathf.Round(position.x / this.snapX) * this.snapX;
    position.y = Mathf.Round(position.y / this.snapY) * this.snapY;
    this.transform.position = (Vector3) position;
  }
}
