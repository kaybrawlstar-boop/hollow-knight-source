// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.ActionHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker.AnimationEnums;
using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public static class ActionHelpers
{
  public static RaycastHit mousePickInfo;
  private static float mousePickRaycastTime;
  private static float mousePickDistanceUsed;
  private static int mousePickLayerMaskUsed;

  public static Texture2D WhiteTexture => Texture2D.whiteTexture;

  public static Color BlendColor(ColorBlendMode blendMode, Color c1, Color c2)
  {
    switch (blendMode)
    {
      case ColorBlendMode.Normal:
        return Color.Lerp(c1, c2, c2.a);
      case ColorBlendMode.Multiply:
        return Color.Lerp(c1, c1 * c2, c2.a);
      case ColorBlendMode.Screen:
        Color b = Color.white - (Color.white - c1) * (Color.white - c2);
        return Color.Lerp(c1, b, c2.a);
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static bool IsVisible(GameObject go)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null)
      return false;
    Renderer component = go.GetComponent<Renderer>();
    return (UnityEngine.Object) component != (UnityEngine.Object) null && component.isVisible;
  }

  public static GameObject GetOwnerDefault(FsmStateAction action, FsmOwnerDefault ownerDefault)
  {
    return action.Fsm.GetOwnerDefaultTarget(ownerDefault);
  }

  public static PlayMakerFSM GetGameObjectFsm(GameObject go, string fsmName)
  {
    if (!string.IsNullOrEmpty(fsmName))
    {
      foreach (PlayMakerFSM component in go.GetComponents<PlayMakerFSM>())
      {
        if (component.FsmName == fsmName)
          return component;
      }
      Debug.LogWarning((object) ("Could not find FSM: " + fsmName));
    }
    return go.GetComponent<PlayMakerFSM>();
  }

  public static int GetRandomWeightedIndex(FsmFloat[] weights)
  {
    float maxInclusive = 0.0f;
    foreach (FsmFloat weight in weights)
      maxInclusive += weight.Value;
    float num = UnityEngine.Random.Range(0.0f, maxInclusive);
    for (int randomWeightedIndex = 0; randomWeightedIndex < weights.Length; ++randomWeightedIndex)
    {
      if ((double) num < (double) weights[randomWeightedIndex].Value)
        return randomWeightedIndex;
      num -= weights[randomWeightedIndex].Value;
    }
    return -1;
  }

  public static void AddAnimationClip(GameObject go, AnimationClip animClip)
  {
    if ((UnityEngine.Object) animClip == (UnityEngine.Object) null)
      return;
    Animation component = go.GetComponent<Animation>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.AddClip(animClip, animClip.name);
  }

  public static bool HasAnimationFinished(AnimationState anim, float prevTime, float currentTime)
  {
    if (anim.wrapMode == UnityEngine.WrapMode.Loop || anim.wrapMode == UnityEngine.WrapMode.PingPong)
      return false;
    if ((anim.wrapMode == UnityEngine.WrapMode.Default || anim.wrapMode == UnityEngine.WrapMode.Once) && (double) prevTime > 0.0 && currentTime.Equals(0.0f))
      return true;
    return (double) prevTime < (double) anim.length && (double) currentTime >= (double) anim.length;
  }

  public static Vector3 GetPosition(FsmGameObject fsmGameObject, FsmVector3 fsmVector3)
  {
    return !((UnityEngine.Object) fsmGameObject.Value != (UnityEngine.Object) null) ? fsmVector3.Value : (!fsmVector3.IsNone ? fsmGameObject.Value.transform.TransformPoint(fsmVector3.Value) : fsmGameObject.Value.transform.position);
  }

  public static Quaternion GetTargetRotation(
    RotationOptions option,
    Transform owner,
    Transform target,
    Vector3 rotation)
  {
    if ((UnityEngine.Object) owner == (UnityEngine.Object) null)
      return Quaternion.identity;
    switch (option)
    {
      case RotationOptions.CurrentRotation:
        return owner.rotation;
      case RotationOptions.WorldRotation:
        return Quaternion.Euler(rotation);
      case RotationOptions.LocalRotation:
        return (UnityEngine.Object) owner.parent == (UnityEngine.Object) null ? Quaternion.Euler(rotation) : owner.parent.rotation * Quaternion.Euler(rotation);
      case RotationOptions.WorldOffsetRotation:
        return Quaternion.Euler(rotation) * owner.rotation;
      case RotationOptions.LocalOffsetRotation:
        return owner.rotation * Quaternion.Euler(rotation);
      case RotationOptions.MatchGameObjectRotation:
        return (UnityEngine.Object) target == (UnityEngine.Object) null ? owner.rotation : target.rotation * Quaternion.Euler(rotation);
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static bool GetTargetRotation(
    RotationOptions option,
    Transform owner,
    FsmVector3 rotation,
    FsmGameObject target,
    out Quaternion targetRotation)
  {
    targetRotation = Quaternion.identity;
    if ((UnityEngine.Object) owner == (UnityEngine.Object) null || !ActionHelpers.CanEditTargetRotation(option, (NamedVariable) rotation, target))
      return false;
    targetRotation = ActionHelpers.GetTargetRotation(option, owner, (UnityEngine.Object) target.Value != (UnityEngine.Object) null ? target.Value.transform : (Transform) null, rotation.Value);
    return true;
  }

  private static bool CanEditTargetRotation(
    RotationOptions option,
    NamedVariable rotation,
    FsmGameObject target)
  {
    switch (option)
    {
      case RotationOptions.CurrentRotation:
        return false;
      case RotationOptions.WorldRotation:
      case RotationOptions.LocalRotation:
      case RotationOptions.WorldOffsetRotation:
      case RotationOptions.LocalOffsetRotation:
        return !rotation.IsNone;
      case RotationOptions.MatchGameObjectRotation:
        return (UnityEngine.Object) target.Value != (UnityEngine.Object) null;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static Vector3 GetTargetScale(
    ScaleOptions option,
    Transform owner,
    Transform target,
    Vector3 scale)
  {
    if ((UnityEngine.Object) owner == (UnityEngine.Object) null)
      return Vector3.one;
    switch (option)
    {
      case ScaleOptions.CurrentScale:
        return owner.localScale;
      case ScaleOptions.LocalScale:
        return scale;
      case ScaleOptions.MultiplyScale:
        return new Vector3(owner.localScale.x * scale.x, owner.localScale.y * scale.y, owner.localScale.z * scale.z);
      case ScaleOptions.AddToScale:
        return new Vector3(owner.localScale.x + scale.x, owner.localScale.y + scale.y, owner.localScale.z + scale.z);
      case ScaleOptions.MatchGameObject:
        return (UnityEngine.Object) target == (UnityEngine.Object) null ? owner.localScale : target.localScale;
      default:
        return owner.localScale;
    }
  }

  public static bool GetTargetPosition(
    PositionOptions option,
    Transform owner,
    FsmVector3 position,
    FsmGameObject target,
    out Vector3 targetPosition)
  {
    targetPosition = Vector3.zero;
    if ((UnityEngine.Object) owner == (UnityEngine.Object) null || !ActionHelpers.IsValidTargetPosition(option, (NamedVariable) position, target))
      return false;
    targetPosition = ActionHelpers.GetTargetPosition(option, owner, target == null || !((UnityEngine.Object) target.Value != (UnityEngine.Object) null) ? (Transform) null : target.Value.transform, position.Value);
    return true;
  }

  private static bool IsValidTargetPosition(
    PositionOptions option,
    NamedVariable position,
    FsmGameObject target)
  {
    switch (option)
    {
      case PositionOptions.CurrentPosition:
        return true;
      case PositionOptions.WorldPosition:
      case PositionOptions.LocalPosition:
      case PositionOptions.WorldOffset:
      case PositionOptions.LocalOffset:
        return !position.IsNone;
      case PositionOptions.TargetGameObject:
        return (UnityEngine.Object) target.Value != (UnityEngine.Object) null;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static bool CanEditTargetPosition(
    PositionOptions option,
    NamedVariable position,
    FsmGameObject target)
  {
    switch (option)
    {
      case PositionOptions.CurrentPosition:
        return false;
      case PositionOptions.WorldPosition:
      case PositionOptions.LocalPosition:
      case PositionOptions.WorldOffset:
      case PositionOptions.LocalOffset:
        return !position.IsNone;
      case PositionOptions.TargetGameObject:
        return (UnityEngine.Object) target.Value != (UnityEngine.Object) null;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static Vector3 GetTargetPosition(
    PositionOptions option,
    Transform owner,
    Transform target,
    Vector3 position)
  {
    if ((UnityEngine.Object) owner == (UnityEngine.Object) null)
      return Vector3.zero;
    switch (option)
    {
      case PositionOptions.CurrentPosition:
        return owner.position;
      case PositionOptions.WorldPosition:
        return position;
      case PositionOptions.LocalPosition:
        return (UnityEngine.Object) owner.parent == (UnityEngine.Object) null ? position : owner.parent.TransformPoint(position);
      case PositionOptions.WorldOffset:
        return owner.position + position;
      case PositionOptions.LocalOffset:
        return owner.TransformPoint(position);
      case PositionOptions.TargetGameObject:
        if ((UnityEngine.Object) target == (UnityEngine.Object) null)
          return owner.position;
        return position != Vector3.zero ? target.TransformPoint(position) : target.position;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static bool IsMouseOver(GameObject gameObject, float distance, int layerMask)
  {
    return !((UnityEngine.Object) gameObject == (UnityEngine.Object) null) && (UnityEngine.Object) gameObject == (UnityEngine.Object) ActionHelpers.MouseOver(distance, layerMask);
  }

  public static RaycastHit MousePick(float distance, int layerMask)
  {
    if (!ActionHelpers.mousePickRaycastTime.Equals((float) Time.frameCount) || (double) ActionHelpers.mousePickDistanceUsed < (double) distance || ActionHelpers.mousePickLayerMaskUsed != layerMask)
      ActionHelpers.DoMousePick(distance, layerMask);
    return ActionHelpers.mousePickInfo;
  }

  public static GameObject MouseOver(float distance, int layerMask)
  {
    if (!ActionHelpers.mousePickRaycastTime.Equals((float) Time.frameCount) || (double) ActionHelpers.mousePickDistanceUsed < (double) distance || ActionHelpers.mousePickLayerMaskUsed != layerMask)
      ActionHelpers.DoMousePick(distance, layerMask);
    return (UnityEngine.Object) ActionHelpers.mousePickInfo.collider != (UnityEngine.Object) null && (double) ActionHelpers.mousePickInfo.distance < (double) distance ? ActionHelpers.mousePickInfo.collider.gameObject : (GameObject) null;
  }

  private static void DoMousePick(float distance, int layerMask)
  {
    if ((UnityEngine.Object) Camera.main == (UnityEngine.Object) null)
      return;
    Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out ActionHelpers.mousePickInfo, distance, layerMask);
    ActionHelpers.mousePickLayerMaskUsed = layerMask;
    ActionHelpers.mousePickDistanceUsed = distance;
    ActionHelpers.mousePickRaycastTime = (float) Time.frameCount;
  }

  public static int LayerArrayToLayerMask(FsmInt[] layers, bool invert)
  {
    int num = 0;
    foreach (FsmInt layer in layers)
      num |= 1 << layer.Value;
    if (invert)
      num = ~num;
    return num != 0 ? num : -5;
  }

  public static bool IsLoopingWrapMode(UnityEngine.WrapMode wrapMode)
  {
    return wrapMode == UnityEngine.WrapMode.Loop || wrapMode == UnityEngine.WrapMode.PingPong;
  }

  public static string CheckRayDistance(float rayDistance)
  {
    return (double) rayDistance > 0.0 ? "" : "Ray Distance should be greater than zero!\n";
  }

  public static string CheckForValidEvent(FsmState state, string eventName)
  {
    if (state == null)
      return "Invalid State!";
    if (string.IsNullOrEmpty(eventName))
      return "";
    foreach (FsmTransition globalTransition in state.Fsm.GlobalTransitions)
    {
      if (globalTransition.EventName == eventName)
        return "";
    }
    foreach (FsmTransition transition in state.Transitions)
    {
      if (transition.EventName == eventName)
        return "";
    }
    return "Fsm will not respond to Event: " + eventName;
  }

  public static string CheckPhysicsSetup(FsmOwnerDefault ownerDefault)
  {
    return ownerDefault == null ? "" : ActionHelpers.CheckPhysicsSetup(ownerDefault.GameObject.Value);
  }

  public static string CheckOwnerPhysicsSetup(GameObject gameObject)
  {
    return ActionHelpers.CheckPhysicsSetup(gameObject);
  }

  public static string CheckPhysicsSetup(GameObject gameObject)
  {
    string empty = string.Empty;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null && (UnityEngine.Object) gameObject.GetComponent<Collider>() == (UnityEngine.Object) null && (UnityEngine.Object) gameObject.GetComponent<Rigidbody>() == (UnityEngine.Object) null)
      empty += "GameObject requires RigidBody/Collider!\n";
    return empty;
  }

  public static string CheckPhysics2dSetup(FsmOwnerDefault ownerDefault)
  {
    return ownerDefault == null ? "" : ActionHelpers.CheckPhysics2dSetup(ownerDefault.GameObject.Value);
  }

  public static string CheckOwnerPhysics2dSetup(GameObject gameObject)
  {
    return ActionHelpers.CheckPhysics2dSetup(gameObject);
  }

  public static string CheckPhysics2dSetup(GameObject gameObject)
  {
    string empty = string.Empty;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null && (UnityEngine.Object) gameObject.GetComponent<Collider2D>() == (UnityEngine.Object) null && (UnityEngine.Object) gameObject.GetComponent<Rigidbody2D>() == (UnityEngine.Object) null)
      empty += "GameObject requires a RigidBody2D or Collider2D component!\n";
    return empty;
  }

  public static void DebugLog(Fsm fsm, LogLevel logLevel, string text, bool sendToUnityLog = false)
  {
    if (!Application.isEditor & sendToUnityLog)
    {
      string message = ActionHelpers.FormatUnityLogString(text);
      switch (logLevel)
      {
        case LogLevel.Warning:
          Debug.LogWarning((object) message);
          break;
        case LogLevel.Error:
          Debug.LogError((object) message);
          break;
        default:
          Debug.Log((object) message);
          break;
      }
    }
    if (!FsmLog.LoggingEnabled || fsm == null)
      return;
    switch (logLevel)
    {
      case LogLevel.Info:
        fsm.MyLog.LogAction(FsmLogType.Info, text, sendToUnityLog);
        break;
      case LogLevel.Warning:
        fsm.MyLog.LogAction(FsmLogType.Warning, text, sendToUnityLog);
        break;
      case LogLevel.Error:
        fsm.MyLog.LogAction(FsmLogType.Error, text, sendToUnityLog);
        break;
    }
  }

  public static void LogError(string text)
  {
    ActionHelpers.DebugLog(FsmExecutionStack.ExecutingFsm, LogLevel.Error, text, true);
  }

  public static void LogWarning(string text)
  {
    ActionHelpers.DebugLog(FsmExecutionStack.ExecutingFsm, LogLevel.Warning, text, true);
  }

  public static string FormatUnityLogString(string text)
  {
    if (FsmExecutionStack.ExecutingFsm == null)
      return text;
    string str = Fsm.GetFullFsmLabel(FsmExecutionStack.ExecutingFsm);
    if (FsmExecutionStack.ExecutingState != null)
      str = $"{str} : {FsmExecutionStack.ExecutingStateName}";
    if (FsmExecutionStack.ExecutingAction != null)
      str += FsmExecutionStack.ExecutingAction.Name;
    return $"{str} : {text}";
  }

  public static string GetValueLabel(INamedVariable variable) => "";

  public static string GetValueLabel(Fsm fsm, FsmOwnerDefault ownerDefault)
  {
    if (ownerDefault == null)
      return "[null]";
    return ownerDefault.OwnerOption == OwnerDefaultOption.UseOwner ? "Owner" : ActionHelpers.GetValueLabel((INamedVariable) ownerDefault.GameObject);
  }

  public static string AutoName(FsmStateAction action, params INamedVariable[] exposedFields)
  {
    return action != null ? ActionHelpers.AutoName(((object) action).GetType().Name, exposedFields) : (string) null;
  }

  public static string AutoName(string actionName, params INamedVariable[] exposedFields)
  {
    string str = actionName + " :";
    foreach (INamedVariable exposedField in exposedFields)
      str = $"{str} {ActionHelpers.GetValueLabel(exposedField)}";
    return str;
  }

  public static string AutoNameRange(FsmStateAction action, NamedVariable min, NamedVariable max)
  {
    return action != null ? ActionHelpers.AutoNameRange(((object) action).GetType().Name, min, max) : (string) null;
  }

  public static string AutoNameRange(string actionName, NamedVariable min, NamedVariable max)
  {
    return $"{actionName} : {ActionHelpers.GetValueLabel((INamedVariable) min)} - {ActionHelpers.GetValueLabel((INamedVariable) max)}";
  }

  public static string AutoNameSetVar(
    FsmStateAction action,
    NamedVariable var,
    NamedVariable value)
  {
    return action != null ? ActionHelpers.AutoNameSetVar(((object) action).GetType().Name, var, value) : (string) null;
  }

  public static string AutoNameSetVar(string actionName, NamedVariable var, NamedVariable value)
  {
    return $"{actionName} : {ActionHelpers.GetValueLabel((INamedVariable) var)} = {ActionHelpers.GetValueLabel((INamedVariable) value)}";
  }

  public static string AutoNameConvert(
    FsmStateAction action,
    NamedVariable fromVariable,
    NamedVariable toVariable)
  {
    return action != null ? ActionHelpers.AutoNameConvert(((object) action).GetType().Name, fromVariable, toVariable) : (string) null;
  }

  public static string AutoNameConvert(
    string actionName,
    NamedVariable fromVariable,
    NamedVariable toVariable)
  {
    return $"{actionName.Replace("Convert", "")} : {ActionHelpers.GetValueLabel((INamedVariable) fromVariable)} to {ActionHelpers.GetValueLabel((INamedVariable) toVariable)}";
  }

  public static string AutoNameGetProperty(
    FsmStateAction action,
    NamedVariable property,
    NamedVariable store)
  {
    return action != null ? ActionHelpers.AutoNameGetProperty(((object) action).GetType().Name, property, store) : (string) null;
  }

  public static string AutoNameGetProperty(
    string actionName,
    NamedVariable property,
    NamedVariable store)
  {
    return $"{actionName} : {ActionHelpers.GetValueLabel((INamedVariable) property)} -> {ActionHelpers.GetValueLabel((INamedVariable) store)}";
  }

  [Obsolete("Use LogError instead.")]
  public static void RuntimeError(FsmStateAction action, string error)
  {
    action.LogError($"{((object) action)?.ToString()} : {error}");
  }
}
