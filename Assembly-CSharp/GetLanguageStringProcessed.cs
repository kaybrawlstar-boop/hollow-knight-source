// Decompiled with JetBrains decompiler
// Type: GetLanguageStringProcessed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
[ActionCategory("Game Text")]
public class GetLanguageStringProcessed : FsmStateAction
{
  [RequiredField]
  public FsmString sheetName;
  [RequiredField]
  public FsmString convName;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeValue;
  [ObjectType(typeof (LocalisationHelper.FontSource))]
  public FsmEnum fontSource;

  public override void Reset()
  {
    this.sheetName = (FsmString) null;
    this.convName = (FsmString) null;
    this.storeValue = (FsmString) null;
    this.fontSource = (FsmEnum) null;
  }

  public override void OnEnter()
  {
    this.storeValue.Value = Language.Language.Get(this.convName.Value, this.sheetName.Value);
    this.storeValue.Value = this.storeValue.Value.Replace("<br>", "\n");
    this.storeValue.Value = this.storeValue.Value.GetProcessed((LocalisationHelper.FontSource) this.fontSource.Value);
    this.Finish();
  }
}
