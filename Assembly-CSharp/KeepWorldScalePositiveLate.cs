// Decompiled with JetBrains decompiler
// Type: KeepWorldScalePositiveLate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class KeepWorldScalePositiveLate : MonoBehaviour
{
  public bool x;
  public bool y;

  private void LateUpdate()
  {
    if ((double) this.transform.lossyScale.x >= 0.0)
      return;
    this.transform.localScale = new Vector3(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
  }
}
