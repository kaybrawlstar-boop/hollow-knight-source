// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SelectRandomGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[Tooltip("Selects a Random Game Object from an array of Game Objects.")]
public class SelectRandomGameObject : FsmStateAction
{
  [CompoundArray("Game Objects", "Game Object", "Weight")]
  public FsmGameObject[] gameObjects;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeGameObject;

  public override void Reset()
  {
    this.gameObjects = new FsmGameObject[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
    this.storeGameObject = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    this.DoSelectRandomGameObject();
    this.Finish();
  }

  private void DoSelectRandomGameObject()
  {
    if (this.gameObjects == null || this.gameObjects.Length == 0 || this.storeGameObject == null)
      return;
    int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
    if (randomWeightedIndex == -1)
      return;
    this.storeGameObject.Value = this.gameObjects[randomWeightedIndex].Value;
  }
}
