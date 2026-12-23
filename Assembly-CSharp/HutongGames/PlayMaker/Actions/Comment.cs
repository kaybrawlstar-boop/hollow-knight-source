// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Comment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Debug)]
[Tooltip("Adds a text area to the action list. NOTE: Doesn't do anything, just for notes...")]
public class Comment : FsmStateAction
{
  [UIHint(UIHint.Comment)]
  public string comment;

  public override void Reset() => this.comment = "";

  public override void OnEnter() => this.Finish();
}
