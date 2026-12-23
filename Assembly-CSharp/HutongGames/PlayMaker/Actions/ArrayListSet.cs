// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Set an item at a specified index to a PlayMaker array List component")]
public class ArrayListSet : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component (necessary if several component coexists on the same GameObject)")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [Tooltip("The index of the Data in the ArrayList")]
  [UIHint(UIHint.FsmString)]
  public FsmInt atIndex;
  public bool everyFrame;
  [ActionSection("Data")]
  [Tooltip("The variable to add.")]
  public FsmVar variable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.variable = (FsmVar) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.SetToArrayList();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.SetToArrayList();

  public void SetToArrayList()
  {
    if (!this.isProxyValid())
      return;
    this.proxy.Set(this.atIndex.Value, PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable), this.variable.Type.ToString());
  }
}
