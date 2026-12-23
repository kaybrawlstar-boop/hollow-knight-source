// Decompiled with JetBrains decompiler
// Type: DeactivateIfPlayerdataFalseDelayed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DeactivateIfPlayerdataFalseDelayed : MonoBehaviour
{
  public string boolName;
  public float delay;
  private GameManager gm;
  private PlayerData pd;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = this.gm.playerData;
  }

  private void OnEnable()
  {
    if ((double) this.delay <= 0.0)
      this.DoCheck();
    else
      this.Invoke("DoCheck", this.delay);
  }

  private void DoCheck()
  {
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if (this.pd == null)
      this.pd = this.gm.playerData;
    if (this.pd.GetBool(this.boolName))
      return;
    this.gameObject.SetActive(false);
  }
}
