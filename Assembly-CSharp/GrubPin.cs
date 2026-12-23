// Decompiled with JetBrains decompiler
// Type: GrubPin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GrubPin : MonoBehaviour
{
  private PlayerData pd;

  private void Start() => this.pd = PlayerData.instance;

  private void OnEnable()
  {
    if (this.pd == null)
      this.pd = PlayerData.instance;
    if (!this.pd.GetVariable<List<string>>("scenesGrubRescued").Contains(this.name))
      return;
    this.gameObject.SetActive(false);
  }
}
