// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.WakeUp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Forces a Game Object's Rigid Body to wake up.")]
public class WakeUp : ComponentAction<Rigidbody>
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody))]
  public FsmOwnerDefault gameObject;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    this.DoWakeUp();
    this.Finish();
  }

  private void DoWakeUp()
  {
    if (!this.UpdateCache(this.gameObject.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.gameObject.GameObject.Value))
      return;
    this.rigidbody.WakeUp();
  }
}
