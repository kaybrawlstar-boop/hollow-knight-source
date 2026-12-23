// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetFarthestGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Return the farthest GameObject within an arrayList from a transform or position.")]
public class ArrayListGetFarthestGameObject : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Compare the distance of the items in the list to the position of this gameObject")]
  public FsmGameObject distanceFrom;
  [HutongGames.PlayMaker.Tooltip("If DistanceFrom declared, use OrDistanceFromVector3 as an offset")]
  public FsmVector3 orDistanceFromVector3;
  public bool everyframe;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject farthestGameObject;
  [UIHint(UIHint.Variable)]
  public FsmInt farthestIndex;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.distanceFrom = (FsmGameObject) null;
    this.orDistanceFromVector3 = (FsmVector3) null;
    this.farthestGameObject = (FsmGameObject) null;
    this.farthestIndex = (FsmInt) null;
    this.everyframe = true;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoFindFarthestGo();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFindFarthestGo();

  private void DoFindFarthestGo()
  {
    if (!this.isProxyValid())
      return;
    Vector3 vector3 = this.orDistanceFromVector3.Value;
    GameObject gameObject = this.distanceFrom.Value;
    if ((Object) gameObject != (Object) null)
      vector3 += gameObject.transform.position;
    float num1 = float.PositiveInfinity;
    int num2 = 0;
    foreach (GameObject array in this.proxy.arrayList)
    {
      if ((Object) array != (Object) null)
      {
        float sqrMagnitude = (array.transform.position - vector3).sqrMagnitude;
        if ((double) sqrMagnitude <= (double) num1)
        {
          num1 = sqrMagnitude;
          this.farthestGameObject.Value = array;
          this.farthestIndex.Value = num2;
        }
      }
      ++num2;
    }
  }
}
