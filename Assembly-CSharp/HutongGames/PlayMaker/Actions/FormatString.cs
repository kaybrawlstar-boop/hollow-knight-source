// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FormatString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Replaces each format item in a specified string with the text equivalent of variable's value. Stores the result in a string variable.")]
public class FormatString : FsmStateAction
{
  [RequiredField]
  [Tooltip("E.g. Hello {0} and {1}\nWith 2 variables that replace {0} and {1}\nSee C# string.Format docs.")]
  public FsmString format;
  [Tooltip("Variables to use for each formatting item.")]
  public FsmVar[] variables;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the formatted result in a string variable.")]
  public FsmString storeResult;
  [Tooltip("Repeat every frame. This is useful if the variables are changing.")]
  public bool everyFrame;
  private object[] objectArray;

  public override void Reset()
  {
    this.format = (FsmString) null;
    this.variables = (FsmVar[]) null;
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.objectArray = new object[this.variables.Length];
    this.DoFormatString();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFormatString();

  private void DoFormatString()
  {
    for (int index = 0; index < this.variables.Length; ++index)
    {
      this.variables[index].UpdateValue();
      this.objectArray[index] = this.variables[index].GetValue();
    }
    try
    {
      this.storeResult.Value = string.Format(this.format.Value, this.objectArray);
    }
    catch (FormatException ex)
    {
      this.LogError(ex.Message);
      this.Finish();
    }
  }
}
