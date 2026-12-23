// Decompiled with JetBrains decompiler
// Type: KeepWorldPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class KeepWorldPosition : MonoBehaviour
{
  public bool keepX;
  public float xPosition;
  public bool keepY;
  public float yPosition;

  private void Update()
  {
    if (this.keepX)
      this.transform.position = new Vector3(this.xPosition, this.transform.position.y, this.transform.position.z);
    if (!this.keepY)
      return;
    this.transform.position = new Vector3(this.transform.position.x, this.yPosition, this.transform.position.z);
  }
}
