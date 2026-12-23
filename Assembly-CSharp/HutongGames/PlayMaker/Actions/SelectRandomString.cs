// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SelectRandomString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Select a Random String from an array of Strings.")]
public class SelectRandomString : FsmStateAction
{
  [CompoundArray("Strings", "String", "Weight")]
  public FsmString[] strings;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeString;

  public override void Reset()
  {
    this.strings = new FsmString[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
    this.storeString = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoSelectRandomString();
    this.Finish();
  }

  private void DoSelectRandomString()
  {
    if (this.strings == null || this.strings.Length == 0 || this.storeString == null)
      return;
    int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
    if (randomWeightedIndex == -1)
      return;
    this.storeString.Value = this.strings[randomWeightedIndex].Value;
  }
}
