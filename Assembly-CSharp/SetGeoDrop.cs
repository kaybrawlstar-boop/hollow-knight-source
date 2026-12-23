// Decompiled with JetBrains decompiler
// Type: SetGeoDrop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetGeoDrop : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  public FsmInt smallGeo;
  public FsmInt mediumGeo;
  public FsmInt largeGeo;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.smallGeo = new FsmInt();
    this.mediumGeo = new FsmInt();
    this.largeGeo = new FsmInt();
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      HealthManager component = safe.GetComponent<HealthManager>();
      if ((Object) component != (Object) null)
      {
        if (!this.smallGeo.IsNone)
          component.SetGeoSmall(this.smallGeo.Value);
        if (!this.mediumGeo.IsNone)
          component.SetGeoMedium(this.mediumGeo.Value);
        if (!this.largeGeo.IsNone)
          component.SetGeoLarge(this.largeGeo.Value);
      }
    }
    this.Finish();
  }
}
