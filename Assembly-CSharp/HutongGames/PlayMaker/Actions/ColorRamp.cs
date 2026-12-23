// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ColorRamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[HutongGames.PlayMaker.Tooltip("Samples a Color on a continuous Colors gradient.")]
public class ColorRamp : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Array of colors to defining the gradient.")]
  public FsmColor[] colors;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Point on the gradient to sample. Should be between 0 and the number of colors in the gradient.")]
  public FsmFloat sampleAt;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the sampled color in a Color variable.")]
  public FsmColor storeColor;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.colors = new FsmColor[3];
    this.sampleAt = (FsmFloat) 0.0f;
    this.storeColor = (FsmColor) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoColorRamp();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoColorRamp();

  private void DoColorRamp()
  {
    if (this.colors == null || this.colors.Length == 0 || this.sampleAt == null || this.storeColor == null)
      return;
    float f = Mathf.Clamp(this.sampleAt.Value, 0.0f, (float) (this.colors.Length - 1));
    Color color1;
    if ((double) f == 0.0)
      color1 = this.colors[0].Value;
    else if ((double) f == (double) this.colors.Length)
    {
      color1 = this.colors[this.colors.Length - 1].Value;
    }
    else
    {
      Color a = this.colors[Mathf.FloorToInt(f)].Value;
      Color color2 = this.colors[Mathf.CeilToInt(f)].Value;
      float num = f - Mathf.Floor(f);
      Color b = color2;
      double t = (double) num;
      color1 = Color.Lerp(a, b, (float) t);
    }
    this.storeColor.Value = color1;
  }

  public override string ErrorCheck()
  {
    return this.colors.Length < 2 ? "Define at least 2 colors to make a gradient." : (string) null;
  }
}
