// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetLanguageString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Game Text")]
[Tooltip("Grab a string from the Hollow Knight game text database in the correct language.")]
public class GetLanguageString : FsmStateAction
{
  [RequiredField]
  public FsmString sheetName;
  [RequiredField]
  public FsmString convName;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeValue;

  public override void Reset()
  {
    this.sheetName = (FsmString) null;
    this.convName = (FsmString) null;
    this.storeValue = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.storeValue.Value = Language.Language.Get(this.convName.Value, this.sheetName.Value);
    this.storeValue.Value = this.storeValue.Value.Replace("<br>", "\n");
    this.Finish();
  }
}
