// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetSystemDateTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Time)]
[Tooltip("Gets system date and time info and stores it in a string variable. An optional format string gives you a lot of control over the formatting (see online docs for format syntax).")]
public class GetSystemDateTime : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("Store System DateTime as a string.")]
  public FsmString storeString;
  [Tooltip("Optional format string. E.g., MM/dd/yyyy HH:mm")]
  public FsmString format;
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.storeString = (FsmString) null;
    this.format = (FsmString) "MM/dd/yyyy HH:mm";
  }

  public override void OnEnter()
  {
    this.storeString.Value = DateTime.Now.ToString(this.format.Value);
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    this.storeString.Value = DateTime.Now.ToString(this.format.Value);
  }
}
