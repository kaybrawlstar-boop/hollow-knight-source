// Decompiled with JetBrains decompiler
// Type: ShowBossSummaryUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class ShowBossSummaryUI : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmBool activate = (FsmBool) true;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.activate = new FsmBool((FsmBool) true);
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      BossSummaryBoard component = safe.GetComponent<BossSummaryBoard>();
      if ((bool) (Object) component)
      {
        if (this.activate.Value)
          component.Show();
        else
          component.Hide();
      }
    }
    this.Finish();
  }
}
