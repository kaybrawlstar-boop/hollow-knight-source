// Decompiled with JetBrains decompiler
// Type: BrummFlamePin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BrummFlamePin : MonoBehaviour
{
  private GameManager gm;
  private PlayerData pd;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = this.gm.playerData;
  }

  private void OnEnable()
  {
    this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if (this.pd == null)
      this.pd = this.gm.playerData;
    if (this.pd.GetInt("flamesCollected") >= this.pd.GetInt("flamesRequired") || this.pd.GetBool("gotBrummsFlame") || !this.pd.GetBool("equippedCharm_40") || this.pd.GetInt("grimmChildLevel") != 3)
      this.gameObject.SetActive(false);
    this.gameObject.GetComponent<SpriteRenderer>().enabled = true;
  }
}
