// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StartCoroutine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.ScriptControl)]
[HutongGames.PlayMaker.Tooltip("Start a Coroutine in a Behaviour on a Game Object. See Unity StartCoroutine docs.")]
public class StartCoroutine : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The game object that owns the Behaviour.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Behaviour)]
  [HutongGames.PlayMaker.Tooltip("The Behaviour that contains the method to start as a coroutine.")]
  public FsmString behaviour;
  [RequiredField]
  [UIHint(UIHint.Coroutine)]
  [HutongGames.PlayMaker.Tooltip("The name of the coroutine method.")]
  public FunctionCall functionCall;
  [HutongGames.PlayMaker.Tooltip("Stop the coroutine when the state is exited.")]
  public bool stopOnExit;
  private MonoBehaviour component;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.behaviour = (FsmString) null;
    this.functionCall = (FunctionCall) null;
    this.stopOnExit = false;
  }

  public override void OnEnter()
  {
    this.DoStartCoroutine();
    this.Finish();
  }

  private void DoStartCoroutine()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.component = ownerDefaultTarget.GetComponent(ReflectionUtils.GetGlobalType(this.behaviour.Value)) as MonoBehaviour;
    if ((Object) this.component == (Object) null)
    {
      this.LogWarning($"StartCoroutine: {ownerDefaultTarget.name} missing behaviour: {this.behaviour.Value}");
    }
    else
    {
      string parameterType = this.functionCall.ParameterType;
      if (parameterType == null)
        return;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(parameterType))
      {
        case 398550328:
          if (!(parameterType == "string"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.StringParameter.Value);
          break;
        case 810547195:
          if (!(parameterType == "None"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName);
          break;
        case 1796249895:
          if (!(parameterType == "Rect"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.RectParamater.Value);
          break;
        case 2197844016:
          if (!(parameterType == "Vector2"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.Vector2Parameter.Value);
          break;
        case 2214621635:
          if (!(parameterType == "Vector3"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.Vector3Parameter.Value);
          break;
        case 2515107422:
          if (!(parameterType == "int"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.IntParameter.Value);
          break;
        case 2571916692:
          if (!(parameterType == "Texture"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.TextureParameter.Value);
          break;
        case 2797886853:
          if (!(parameterType == "float"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.FloatParameter.Value);
          break;
        case 3289806692:
          if (!(parameterType == "GameObject"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.GameObjectParameter.Value);
          break;
        case 3365180733:
          if (!(parameterType == "bool"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.BoolParameter.Value);
          break;
        case 3419754368:
          if (!(parameterType == "Material"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.MaterialParameter.Value);
          break;
        case 3731074221:
          if (!(parameterType == "Quaternion"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.QuaternionParameter.Value);
          break;
        case 3851314394:
          if (!(parameterType == "Object"))
            break;
          this.component.StartCoroutine(this.functionCall.FunctionName, (object) this.functionCall.ObjectParameter.Value);
          break;
      }
    }
  }

  public override void OnExit()
  {
    if ((Object) this.component == (Object) null || !this.stopOnExit)
      return;
    this.component.StopCoroutine(this.functionCall.FunctionName);
  }
}
