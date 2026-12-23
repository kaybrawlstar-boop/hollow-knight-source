// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetRandomObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Gets a Random Game Object from the scene.\nOptionally filter by Tag.")]
public class GetRandomObject : FsmStateAction
{
  [UIHint(UIHint.Tag)]
  public FsmString withTag;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.withTag = (FsmString) "Untagged";
    this.storeResult = (FsmGameObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetRandomObject();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetRandomObject();

  private void DoGetRandomObject()
  {
    GameObject[] gameObjectArray = !(this.withTag.Value != "Untagged") ? (GameObject[]) UnityEngine.Object.FindObjectsOfType((System.Type) typeof (GameObject)) : GameObject.FindGameObjectsWithTag(this.withTag.Value);
    if (gameObjectArray.Length != 0)
      this.storeResult.Value = gameObjectArray[UnityEngine.Random.Range(0, gameObjectArray.Length)];
    else
      this.storeResult.Value = (GameObject) null;
  }
}
