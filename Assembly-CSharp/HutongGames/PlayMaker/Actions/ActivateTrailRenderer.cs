// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ActivateTrailRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Trail Renderer")]
[HutongGames.PlayMaker.Tooltip("Set trail renderer parameters")]
public class ActivateTrailRenderer : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;
  public FsmBool activate;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.activate = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<TrailRenderer>().enabled = this.activate.Value;
      this.Finish();
    }
    else
      this.Finish();
  }
}
