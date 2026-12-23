// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetTagCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Gets the number of Game Objects in the scene with the specified Tag.")]
public class GetTagCount : FsmStateAction
{
  [UIHint(UIHint.Tag)]
  public FsmString tag;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt storeResult;

  public override void Reset()
  {
    this.tag = (FsmString) "Untagged";
    this.storeResult = (FsmInt) null;
  }

  public override void OnEnter()
  {
    GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag(this.tag.Value);
    if (this.storeResult != null)
      this.storeResult.Value = gameObjectsWithTag != null ? gameObjectsWithTag.Length : 0;
    this.Finish();
  }
}
