// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetProperty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.UnityObject)]
[ActionTarget(typeof (Component), "targetProperty", false)]
[ActionTarget(typeof (GameObject), "targetProperty", false)]
[HutongGames.PlayMaker.Tooltip("Gets the value of any public property or field on the targeted Unity Object and stores it in a variable. E.g., Drag and drop any component attached to a Game Object to access its properties.")]
public class GetProperty : FsmStateAction
{
  public FsmProperty targetProperty;
  public bool everyFrame;

  public override void Reset()
  {
    this.targetProperty = new FsmProperty()
    {
      setProperty = false
    };
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.targetProperty.GetValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.targetProperty.GetValue();
}
