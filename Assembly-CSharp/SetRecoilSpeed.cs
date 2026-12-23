// Decompiled with JetBrains decompiler
// Type: SetRecoilSpeed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetRecoilSpeed : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  public FsmFloat newRecoilSpeed;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.newRecoilSpeed = new FsmFloat();
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.target.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.target.GameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      Recoil component = gameObject.GetComponent<Recoil>();
      if ((Object) component != (Object) null)
        component.SetRecoilSpeed(this.newRecoilSpeed.Value);
    }
    this.Finish();
  }
}
