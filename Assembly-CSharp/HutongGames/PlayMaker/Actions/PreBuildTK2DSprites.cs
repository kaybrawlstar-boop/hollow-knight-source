// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PreBuildTK2DSprites
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Activate or deactivate all children on a GameObject.")]
public class PreBuildTK2DSprites : FsmStateAction
{
  [RequiredField]
  public FsmGameObject gameObject;
  public bool useChildren;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.useChildren = true;
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.gameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      foreach (tk2dBaseSprite tk2dBaseSprite in this.useChildren ? gameObject.GetComponentsInChildren<tk2dSprite>(true) : gameObject.GetComponents<tk2dSprite>())
        tk2dBaseSprite.ForceBuild();
    }
    this.Finish();
  }
}
