// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListAddRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Add several items to a PlayMaker Array List Proxy component")]
public class ArrayListAddRange : ArrayListActions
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
  [Tooltip("The variables to add.")]
  public FsmVar[] variables;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.variables = new FsmVar[2];
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListAddRange();
    this.Finish();
  }

  public void DoArrayListAddRange()
  {
    if (!this.isProxyValid())
      return;
    foreach (FsmVar variable in this.variables)
      this.proxy.Add(PlayMakerUtils.GetValueFromFsmVar(this.Fsm, variable), variable.Type.ToString(), true);
  }
}
