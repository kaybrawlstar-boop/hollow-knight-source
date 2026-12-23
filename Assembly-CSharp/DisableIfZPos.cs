// Decompiled with JetBrains decompiler
// Type: DisableIfZPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DisableIfZPos : MonoBehaviour
{
  [Tooltip("If further than this distance from the hero on Z, will be disabled.")]
  public float limitZ = 1.8f;

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) <= (double) this.limitZ)
      return;
    this.gameObject.SetActive(false);
  }
}
