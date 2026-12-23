// Decompiled with JetBrains decompiler
// Type: RotationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RotationController : MonoBehaviour
{
  public float speed = 1f;

  private void Update()
  {
    if ((double) Input.GetAxis("Horizontal") == 0.0)
      return;
    Vector3 eulerAngles = this.transform.eulerAngles;
    eulerAngles.y += Input.GetAxis("Horizontal") * this.speed;
    this.transform.eulerAngles = eulerAngles;
  }
}
