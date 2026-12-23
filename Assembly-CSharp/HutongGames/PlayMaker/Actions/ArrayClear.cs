// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayClear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Sets all items in an Array to their default value: 0, empty string, false, or null depending on their type. Optionally defines a reset value to use.")]
public class ArrayClear : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to clear.")]
  public FsmArray array;
  [MatchElementType("array")]
  [Tooltip("Optional reset value. Leave as None for default value.")]
  public FsmVar resetValue;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.resetValue = new FsmVar() { useVariable = true };
  }

  public override void OnEnter()
  {
    int length = this.array.Length;
    this.array.Reset();
    this.array.Resize(length);
    if (!this.resetValue.IsNone)
    {
      this.resetValue.UpdateValue();
      object obj = this.resetValue.GetValue();
      for (int index = 0; index < length; ++index)
        this.array.Set(index, obj);
    }
    this.Finish();
  }
}
