// Decompiled with JetBrains decompiler
// Type: EnviroRegion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnviroRegion : MonoBehaviour
{
  public int environmentType;
  private GameManager gm;
  private PlayerData pd;
  private HeroController heroCtrl;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = PlayerData.instance;
    this.heroCtrl = HeroController.instance;
  }

  private void OnTriggerEnter2D()
  {
    this.pd.SetIntSwappedArgs(this.environmentType, "environmentType");
    this.heroCtrl.checkEnvironment();
  }

  private void OnTriggerExit2D()
  {
    this.pd.SetIntSwappedArgs(this.pd.GetInt("environmentTypeDefault"), "environmentType");
    this.heroCtrl.checkEnvironment();
  }
}
