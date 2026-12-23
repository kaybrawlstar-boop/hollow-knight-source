// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetObjectValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.UnityObject)]
[Tooltip("Sets the value of an Object Variable.")]
public class SetObjectValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmObject objectVariable;
  [RequiredField]
  public FsmObject objectValue;
  [Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.objectVariable = (FsmObject) null;
    this.objectValue = (FsmObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.objectVariable.Value = this.objectValue.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.objectVariable.Value = this.objectValue.Value;
}
