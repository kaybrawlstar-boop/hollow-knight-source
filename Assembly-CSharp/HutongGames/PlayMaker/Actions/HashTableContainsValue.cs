// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableContainsValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Check if a value exists in a PlayMaker HashTable Proxy component (PlayMakerHashTablePRoxy)")]
public class HashTableContainsValue : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component (necessary if several component coexists on the same GameObject)")]
  public FsmString reference;
  [Tooltip("The variable to check for.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the result of the test")]
  public FsmBool containsValue;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when value is found")]
  public FsmEvent valueFoundEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when value is not found")]
  public FsmEvent valueNotFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.containsValue = (FsmBool) null;
    this.valueFoundEvent = (FsmEvent) null;
    this.valueNotFoundEvent = (FsmEvent) null;
    this.variable = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.doContainsValue();
    this.Finish();
  }

  public void doContainsValue()
  {
    if (!this.isProxyValid())
      return;
    this.containsValue.Value = this.proxy.hashTable.ContainsValue(PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable));
    if (this.containsValue.Value)
      this.Fsm.Event(this.valueFoundEvent);
    else
      this.Fsm.Event(this.valueNotFoundEvent);
  }
}
