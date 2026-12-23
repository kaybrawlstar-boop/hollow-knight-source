// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiInputFieldRebuild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Rebuild a UGui Graphics component.")]
public class uGuiInputFieldRebuild : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Graphic))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the ui canvas Element component.")]
  public FsmOwnerDefault gameObject;
  public CanvasUpdate canvasUpdate;
  [HutongGames.PlayMaker.Tooltip("Only Rebuild when state exits.")]
  public bool rebuildOnExit;
  private Graphic _graphic;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.canvasUpdate = CanvasUpdate.LatePreRender;
    this.rebuildOnExit = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._graphic = ownerDefaultTarget.GetComponent<Graphic>();
    if (!this.rebuildOnExit)
      this.DoAction();
    this.Finish();
  }

  private void DoAction()
  {
    if (!((Object) this._graphic != (Object) null))
      return;
    this._graphic.Rebuild(this.canvasUpdate);
  }

  public override void OnExit()
  {
    if (!this.rebuildOnExit)
      return;
    this.DoAction();
  }
}
