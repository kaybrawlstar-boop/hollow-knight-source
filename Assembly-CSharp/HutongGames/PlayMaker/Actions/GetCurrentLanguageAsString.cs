// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCurrentLanguageAsString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Get currently set language as a string.")]
public class GetCurrentLanguageAsString : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;

  public override void Reset() => this.stringVariable = (FsmString) null;

  public override void OnEnter()
  {
    this.stringVariable.Value = Language.Language.CurrentLanguage().ToString();
    this.Finish();
  }
}
