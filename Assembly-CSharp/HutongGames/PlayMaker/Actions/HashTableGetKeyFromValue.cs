// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableGetKeyFromValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Return the key for a value ofna PlayMaker hashtable Proxy component. It will return the first entry found.")]
public class HashTableGetKeyFromValue : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Value")]
  [RequiredField]
  [Tooltip("The value to search")]
  public FsmVar theValue;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [Tooltip("The key of that value")]
  public FsmString result;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when value is found")]
  public FsmEvent KeyFoundEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when value is not found")]
  public FsmEvent KeyNotFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.SortHashTableByValues();
    this.Finish();
  }

  public void SortHashTableByValues()
  {
    if (!this.isProxyValid())
      return;
    object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.theValue);
    foreach (DictionaryEntry dictionaryEntry in this.proxy.hashTable)
    {
      if (dictionaryEntry.Value.Equals(valueFromFsmVar))
      {
        this.result.Value = (string) dictionaryEntry.Key;
        this.Fsm.Event(this.KeyFoundEvent);
        return;
      }
    }
    this.Fsm.Event(this.KeyNotFoundEvent);
  }
}
