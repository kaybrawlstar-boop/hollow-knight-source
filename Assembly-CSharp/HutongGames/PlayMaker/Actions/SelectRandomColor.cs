// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SelectRandomColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[Tooltip("Select a random Color from an array of Colors.")]
public class SelectRandomColor : FsmStateAction
{
  [CompoundArray("Colors", "Color", "Weight")]
  public FsmColor[] colors;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmColor storeColor;

  public override void Reset()
  {
    this.colors = new FsmColor[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
    this.storeColor = (FsmColor) null;
  }

  public override void OnEnter()
  {
    this.DoSelectRandomColor();
    this.Finish();
  }

  private void DoSelectRandomColor()
  {
    if (this.colors == null || this.colors.Length == 0 || this.storeColor == null)
      return;
    int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
    if (randomWeightedIndex == -1)
      return;
    this.storeColor.Value = this.colors[randomWeightedIndex].Value;
  }
}
