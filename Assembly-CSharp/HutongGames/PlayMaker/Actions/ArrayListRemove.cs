// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListRemove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Remove an element of a PlayMaker Array List Proxy component")]
public class ArrayListRemove : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component (necessary if several component coexists on the same GameObject)")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [ActionSection("Data")]
  [Tooltip("The type of Variable to remove.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [Tooltip("Event sent if this arraList does not contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent notFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.notFoundEvent = (FsmEvent) null;
    this.variable = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoRemoveFromArrayList();
    this.Finish();
  }

  public void DoRemoveFromArrayList()
  {
    if (!this.isProxyValid() || this.proxy.Remove(PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable), this.variable.Type.ToString()))
      return;
    this.Fsm.Event(this.notFoundEvent);
  }
}
