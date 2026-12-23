// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetMinValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Return the minimum value within an arrayList. It can use float, int, vector2 and vector3 ( uses magnitude), rect ( uses surface), gameobject ( using bounding box volume), and string ( use lenght)")]
public class ArrayListGetMinValue : ArrayListActions
{
  private static VariableType[] supportedTypes = new VariableType[7]
  {
    VariableType.Float,
    VariableType.Int,
    VariableType.Rect,
    VariableType.Vector2,
    VariableType.Vector3,
    VariableType.GameObject,
    VariableType.String
  };
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [Tooltip("Performs every frame. WARNING, it could be affecting performances.")]
  public bool everyframe;
  [ActionSection("Result")]
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Minimum Value")]
  public FsmVar minimumValue;
  [UIHint(UIHint.Variable)]
  [Tooltip("The index of the Maximum Value within that arrayList")]
  public FsmInt minimumValueIndex;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.minimumValue = (FsmVar) null;
    this.minimumValueIndex = (FsmInt) null;
    this.everyframe = true;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoFindMinimumValue();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFindMinimumValue();

  private void DoFindMinimumValue()
  {
    if (!this.isProxyValid())
      return;
    VariableType type = this.minimumValue.Type;
    if (!ArrayListGetMinValue.supportedTypes.Contains(this.minimumValue.Type))
      return;
    float num1 = float.PositiveInfinity;
    int index = 0;
    int num2 = 0;
    foreach (object array in this.proxy.arrayList)
    {
      float floatFromObject = PlayMakerUtils.GetFloatFromObject(array, type, true);
      if ((double) num1 > (double) floatFromObject)
      {
        num1 = floatFromObject;
        index = num2;
      }
      ++num2;
    }
    this.minimumValueIndex.Value = index;
    PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.minimumValue, this.proxy.arrayList[index]);
  }

  public override string ErrorCheck()
  {
    return !ArrayListGetMinValue.supportedTypes.Contains(this.minimumValue.Type) ? $"A {this.minimumValue.Type.ToString()} can not be processed as a minimum" : "";
  }
}
