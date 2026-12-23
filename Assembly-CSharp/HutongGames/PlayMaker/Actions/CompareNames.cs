// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CompareNames
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public class CompareNames : FsmStateAction
{
  public FsmString name;
  [ArrayEditor(VariableType.String, "", 0, 0, 65536 /*0x010000*/)]
  public FsmArray strings;
  public FsmEventTarget target;
  public FsmEvent trueEvent;
  public FsmEvent falseEvent;

  public override void Reset()
  {
    this.name = new FsmString();
    this.target = new FsmEventTarget();
    this.strings = new FsmArray();
    this.trueEvent = (FsmEvent) null;
    this.falseEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (!this.name.IsNone && this.name.Value != "")
    {
      foreach (string stringValue in this.strings.stringValues)
      {
        if (this.name.Value.Contains(stringValue))
        {
          this.Fsm.Event(this.target, this.trueEvent);
          this.Finish();
          return;
        }
      }
      this.Fsm.Event(this.target, this.falseEvent);
    }
    this.Finish();
  }
}
