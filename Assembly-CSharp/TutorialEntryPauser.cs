// Decompiled with JetBrains decompiler
// Type: TutorialEntryPauser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class TutorialEntryPauser : MonoBehaviour
{
  private GameManager gm;
  private PlayerData pd;
  private HeroController hc;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = PlayerData.instance;
    this.hc = HeroController.instance;
    if ((bool) (Object) this.hc)
    {
      if (!this.pd.GetBool("openingCreditsPlayed") && !this.pd.GetBool("visitedDirtmouth"))
      {
        this.hc.enterWithoutInput = true;
        this.hc.IgnoreInput();
        this.hc.FaceRight();
        if (this.pd == null)
          return;
        this.pd.SetBoolSwappedArgs(true, "disablePause");
      }
      else
      {
        if (!(this.gm.entryGateName == "top1"))
          return;
        this.hc.enterWithoutInput = true;
        this.hc.IgnoreInput();
        this.hc.FaceRight();
        this.Invoke("EnableControl", 3f);
      }
    }
    else
      Debug.LogError((object) "Entry Pauser could not find hero");
  }

  private void EnableControl()
  {
    this.hc.enterWithoutInput = false;
    this.hc.AcceptInput();
  }
}
