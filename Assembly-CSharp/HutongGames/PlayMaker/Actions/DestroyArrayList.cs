// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyArrayList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Destroys a PlayMakerArrayListProxy Component of a Game Object.")]
public class DestroyArrayList : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList proxy component ( necessary if several component coexists on the same GameObject")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the ArrayList proxy component is destroyed")]
  public FsmEvent successEvent;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the ArrayList proxy component was not found")]
  public FsmEvent notFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.successEvent = (FsmEvent) null;
    this.notFoundEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoDestroyArrayList();
    else
      this.Fsm.Event(this.notFoundEvent);
    this.Finish();
  }

  private void DoDestroyArrayList()
  {
    foreach (PlayMakerArrayListProxy component in this.proxy.GetComponents<PlayMakerArrayListProxy>())
    {
      if (component.referenceName == this.reference.Value)
      {
        Object.Destroy((Object) component);
        this.Fsm.Event(this.successEvent);
        return;
      }
    }
    this.Fsm.Event(this.notFoundEvent);
  }
}
