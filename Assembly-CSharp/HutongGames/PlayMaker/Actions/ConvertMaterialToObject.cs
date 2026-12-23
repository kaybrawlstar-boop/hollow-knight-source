// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertMaterialToObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[HutongGames.PlayMaker.Tooltip("Converts a Material variable to an Object variable. Useful if you want to use Set Property (which only works on Object variables).")]
public class ConvertMaterialToObject : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Material variable to convert to an Object.")]
  public FsmMaterial materialVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in an Object variable.")]
  public FsmObject objectVariable;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the Material variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.materialVariable = (FsmMaterial) null;
    this.objectVariable = (FsmObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertMaterialToObject();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertMaterialToObject();

  private void DoConvertMaterialToObject()
  {
    this.objectVariable.Value = (Object) this.materialVariable.Value;
  }
}
