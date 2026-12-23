// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListContains
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Check if an item is contains in a particula PlayMaker ArrayList Proxy component")]
public class ArrayListContains : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component (necessary if several component coexists on the same GameObject)")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [ActionSection("Data")]
  [RequiredField]
  [Tooltip("The variable to check.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [Tooltip("Store in a bool wether it contains or not that element (described below)")]
  [UIHint(UIHint.Variable)]
  public FsmBool isContained;
  [Tooltip("Event sent if this arraList contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isContainedEvent;
  [Tooltip("Event sent if this arraList does not contains that element ( described below)")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isNotContainedEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.variable = (FsmVar) null;
    this.isContained = (FsmBool) null;
    this.isContainedEvent = (FsmEvent) null;
    this.isNotContainedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.doesArrayListContains();
    this.Finish();
  }

  public void doesArrayListContains()
  {
    if (!this.isProxyValid())
      return;
    bool flag = false;
    PlayMakerUtils.RefreshValueFromFsmVar(this.Fsm, this.variable);
    switch (this.variable.Type)
    {
      case VariableType.Float:
        flag = this.proxy.arrayList.Contains((object) this.variable.floatValue);
        break;
      case VariableType.Int:
        flag = this.proxy.arrayList.Contains((object) this.variable.intValue);
        break;
      case VariableType.Bool:
        flag = this.proxy.arrayList.Contains((object) this.variable.boolValue);
        break;
      case VariableType.GameObject:
        flag = this.proxy.arrayList.Contains((object) this.variable.gameObjectValue);
        break;
      case VariableType.String:
        flag = this.proxy.arrayList.Contains((object) this.variable.stringValue);
        break;
      case VariableType.Vector2:
        flag = this.proxy.arrayList.Contains((object) this.variable.vector2Value);
        break;
      case VariableType.Vector3:
        flag = this.proxy.arrayList.Contains((object) this.variable.vector3Value);
        break;
      case VariableType.Color:
        flag = this.proxy.arrayList.Contains((object) this.variable.colorValue);
        break;
      case VariableType.Rect:
        flag = this.proxy.arrayList.Contains((object) this.variable.rectValue);
        break;
      case VariableType.Material:
        flag = this.proxy.arrayList.Contains((object) this.variable.materialValue);
        break;
      case VariableType.Texture:
        flag = this.proxy.arrayList.Contains((object) this.variable.textureValue);
        break;
      case VariableType.Quaternion:
        flag = this.proxy.arrayList.Contains((object) this.variable.quaternionValue);
        break;
      case VariableType.Object:
        flag = this.proxy.arrayList.Contains((object) this.variable.objectReference);
        break;
    }
    this.isContained.Value = flag;
    if (flag)
      this.Fsm.Event(this.isContainedEvent);
    else
      this.Fsm.Event(this.isNotContainedEvent);
  }
}
