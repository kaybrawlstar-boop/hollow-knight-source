// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListExists
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Check if an ArrayList Proxy component exists.")]
public class ArrayListExists : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component (necessary if several component coexists on the same GameObject)")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [ActionSection("Result")]
  [HutongGames.PlayMaker.Tooltip("Store in a bool wether it exists or not")]
  [UIHint(UIHint.Variable)]
  public FsmBool doesExists;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arrayList exists ")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent doesExistsEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arrayList does not exists")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent doesNotExistsEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.doesExists = (FsmBool) null;
    this.doesExistsEvent = (FsmEvent) null;
    this.doesNotExistsEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    bool flag = (Object) this.GetArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value, true) != (Object) null;
    this.doesExists.Value = flag;
    if (flag)
      this.Fsm.Event(this.doesExistsEvent);
    else
      this.Fsm.Event(this.doesNotExistsEvent);
    this.Finish();
  }
}
