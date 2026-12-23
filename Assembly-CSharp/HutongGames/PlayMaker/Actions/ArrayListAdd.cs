// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Add an item to a PlayMaker Array List Proxy component")]
public class ArrayListAdd : ArrayListActions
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
  [RequiredField]
  [Tooltip("The variable to add.")]
  public FsmVar variable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.variable = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.AddToArrayList();
    this.Finish();
  }

  public void AddToArrayList()
  {
    if (!this.isProxyValid())
      return;
    this.proxy.Add(PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable), this.variable.Type.ToString());
  }
}
