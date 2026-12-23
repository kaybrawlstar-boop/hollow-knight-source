// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListRevertToSnapShot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Revert a PlayMaker ArrayList Proxy component to the prefill data, either defined at runtime or when the action ArrayListTakeSnapShot was used. ")]
public class ArrayListRevertToSnapShot : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListRevertToSnapShot();
    this.Finish();
  }

  public void DoArrayListRevertToSnapShot()
  {
    if (!this.isProxyValid())
      return;
    this.proxy.RevertToSnapShot();
  }
}
