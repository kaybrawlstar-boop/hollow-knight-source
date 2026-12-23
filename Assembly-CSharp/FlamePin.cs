// Decompiled with JetBrains decompiler
// Type: FlamePin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class FlamePin : MonoBehaviour
{
  private PlayerData pd;
  public float level;

  private void Start() => this.pd = PlayerData.instance;

  private void OnEnable()
  {
    this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
    if (this.pd == null)
      this.pd = PlayerData.instance;
    if (this.pd.GetVariable<List<string>>("scenesFlameCollected").Contains(this.name) || (double) this.pd.GetInt("grimmChildLevel") != (double) this.level || this.pd.GetInt("flamesCollected") >= this.pd.GetInt("flamesRequired") || !this.pd.GetBool("equippedCharm_40"))
      this.gameObject.SetActive(false);
    else
      this.gameObject.GetComponent<SpriteRenderer>().enabled = true;
  }
}
