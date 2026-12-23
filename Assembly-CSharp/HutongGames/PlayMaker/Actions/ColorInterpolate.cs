// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ColorInterpolate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[HutongGames.PlayMaker.Tooltip("Interpolate through an array of Colors over a specified amount of Time.")]
public class ColorInterpolate : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Array of colors to interpolate through.")]
  public FsmColor[] colors;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Interpolation time.")]
  public FsmFloat time;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the interpolated color in a Color variable.")]
  public FsmColor storeColor;
  [HutongGames.PlayMaker.Tooltip("Event to send when the interpolation finishes.")]
  public FsmEvent finishEvent;
  [HutongGames.PlayMaker.Tooltip("Ignore TimeScale")]
  public bool realTime;
  private float startTime;
  private float currentTime;

  public override void Reset()
  {
    this.colors = new FsmColor[3];
    this.time = (FsmFloat) 1f;
    this.storeColor = (FsmColor) null;
    this.finishEvent = (FsmEvent) null;
    this.realTime = false;
  }

  public override void OnEnter()
  {
    this.startTime = FsmTime.RealtimeSinceStartup;
    this.currentTime = 0.0f;
    if (this.colors.Length < 2)
    {
      if (this.colors.Length == 1)
        this.storeColor.Value = this.colors[0].Value;
      this.Finish();
    }
    else
      this.storeColor.Value = this.colors[0].Value;
  }

  public override void OnUpdate()
  {
    if (this.realTime)
      this.currentTime = FsmTime.RealtimeSinceStartup - this.startTime;
    else
      this.currentTime += Time.deltaTime;
    if ((double) this.currentTime > (double) this.time.Value)
    {
      this.Finish();
      this.storeColor.Value = this.colors[this.colors.Length - 1].Value;
      if (this.finishEvent == null)
        return;
      this.Fsm.Event(this.finishEvent);
    }
    else
    {
      float f = (float) (this.colors.Length - 1) * this.currentTime / this.time.Value;
      Color color1;
      if (f.Equals(0.0f))
        color1 = this.colors[0].Value;
      else if (f.Equals((float) (this.colors.Length - 1)))
      {
        color1 = this.colors[this.colors.Length - 1].Value;
      }
      else
      {
        Color a = this.colors[Mathf.FloorToInt(f)].Value;
        Color color2 = this.colors[Mathf.CeilToInt(f)].Value;
        f -= Mathf.Floor(f);
        Color b = color2;
        double t = (double) f;
        color1 = Color.Lerp(a, b, (float) t);
      }
      this.storeColor.Value = color1;
    }
  }

  public override string ErrorCheck()
  {
    return this.colors.Length >= 2 ? (string) null : "Define at least 2 colors to make a gradient.";
  }
}
