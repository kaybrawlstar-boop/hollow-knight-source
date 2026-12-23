// Decompiled with JetBrains decompiler
// Type: SendExtraDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SendExtraDamage : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  public FsmEnum extraDamageType;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.extraDamageType = new FsmEnum("Extra Damage Type", (System.Type) typeof (ExtraDamageTypes), 0);
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.target.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.target.GameObject.Value;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
    {
      ExtraDamageable component = gameObject.GetComponent<ExtraDamageable>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.RecieveExtraDamage((ExtraDamageTypes) this.extraDamageType.Value);
    }
    this.Finish();
  }
}
