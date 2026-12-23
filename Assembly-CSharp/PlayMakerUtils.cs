// Decompiled with JetBrains decompiler
// Type: PlayMakerUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
public class PlayMakerUtils
{
  public static void SendEventToGameObject(
    PlayMakerFSM fromFsm,
    GameObject target,
    string fsmEvent,
    bool includeChildren)
  {
    PlayMakerUtils.SendEventToGameObject(fromFsm, target, fsmEvent, includeChildren, (FsmEventData) null);
  }

  public static void SendEventToGameObject(
    PlayMakerFSM fromFsm,
    GameObject target,
    string fsmEvent)
  {
    PlayMakerUtils.SendEventToGameObject(fromFsm, target, fsmEvent, false, (FsmEventData) null);
  }

  public static void SendEventToGameObject(
    PlayMakerFSM fromFsm,
    GameObject target,
    string fsmEvent,
    FsmEventData eventData)
  {
    PlayMakerUtils.SendEventToGameObject(fromFsm, target, fsmEvent, false, eventData);
  }

  public static void SendEventToGameObject(
    PlayMakerFSM fromFsm,
    GameObject target,
    string fsmEvent,
    bool includeChildren,
    FsmEventData eventData)
  {
    if (eventData != null)
      Fsm.EventData = eventData;
    if ((UnityEngine.Object) fromFsm == (UnityEngine.Object) null)
      return;
    FsmEventTarget eventTarget = new FsmEventTarget();
    eventTarget.excludeSelf = (FsmBool) false;
    FsmOwnerDefault fsmOwnerDefault = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.SpecifyGameObject,
      GameObject = new FsmGameObject()
    };
    fsmOwnerDefault.GameObject.Value = target;
    eventTarget.gameObject = fsmOwnerDefault;
    eventTarget.target = FsmEventTarget.EventTarget.GameObject;
    eventTarget.sendToChildren = (FsmBool) includeChildren;
    fromFsm.Fsm.Event(eventTarget, fsmEvent);
  }

  public static bool DoesTargetImplementsEvent(FsmEventTarget target, string eventName)
  {
    if (target.target == FsmEventTarget.EventTarget.BroadcastAll)
      return FsmEvent.IsEventGlobal(eventName);
    if (target.target == FsmEventTarget.EventTarget.FSMComponent)
      return PlayMakerUtils.DoesFsmImplementsEvent(target.fsmComponent, eventName);
    if (target.target == FsmEventTarget.EventTarget.GameObject)
      return PlayMakerUtils.DoesGameObjectImplementsEvent(target.gameObject.GameObject.Value, eventName);
    if (target.target == FsmEventTarget.EventTarget.GameObjectFSM)
      return PlayMakerUtils.DoesGameObjectImplementsEvent(target.gameObject.GameObject.Value, target.fsmName.Value, eventName);
    if (target.target == FsmEventTarget.EventTarget.Self)
      Debug.LogError((object) "Self target not supported yet");
    if (target.target == FsmEventTarget.EventTarget.SubFSMs)
      Debug.LogError((object) "subFsms target not supported yet");
    if (target.target == FsmEventTarget.EventTarget.HostFSM)
      Debug.LogError((object) "HostFSM target not supported yet");
    return false;
  }

  public static bool DoesGameObjectImplementsEvent(GameObject go, string fsmEvent)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null || string.IsNullOrEmpty(fsmEvent))
      return false;
    foreach (PlayMakerFSM component in go.GetComponents<PlayMakerFSM>())
    {
      if (PlayMakerUtils.DoesFsmImplementsEvent(component, fsmEvent))
        return true;
    }
    return false;
  }

  public static bool DoesGameObjectImplementsEvent(GameObject go, string fsmName, string fsmEvent)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null || string.IsNullOrEmpty(fsmEvent))
      return false;
    bool flag = !string.IsNullOrEmpty(fsmName);
    foreach (PlayMakerFSM component in go.GetComponents<PlayMakerFSM>())
    {
      if (flag && object.Equals((object) component, (object) fsmName) && PlayMakerUtils.DoesFsmImplementsEvent(component, fsmEvent))
        return true;
    }
    return false;
  }

  public static bool DoesFsmImplementsEvent(PlayMakerFSM fsm, string fsmEvent)
  {
    if ((UnityEngine.Object) fsm == (UnityEngine.Object) null || string.IsNullOrEmpty(fsmEvent))
      return false;
    foreach (FsmTransition globalTransition in fsm.FsmGlobalTransitions)
    {
      if (globalTransition.EventName.Equals(fsmEvent))
        return true;
    }
    foreach (FsmState fsmState in fsm.FsmStates)
    {
      foreach (FsmTransition transition in fsmState.Transitions)
      {
        if (transition.EventName.Equals(fsmEvent))
          return true;
      }
    }
    return false;
  }

  public static PlayMakerFSM FindFsmOnGameObject(GameObject go, string fsmName)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null || string.IsNullOrEmpty(fsmName))
      return (PlayMakerFSM) null;
    foreach (PlayMakerFSM component in go.GetComponents<PlayMakerFSM>())
    {
      if (string.Equals(component.FsmName, fsmName))
        return component;
    }
    return (PlayMakerFSM) null;
  }

  public static void RefreshValueFromFsmVar(Fsm fromFsm, FsmVar fsmVar)
  {
    if (fromFsm == null || fsmVar == null || !fsmVar.useVariable)
      return;
    switch (fsmVar.Type)
    {
      case VariableType.Float:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmFloat(fsmVar.variableName));
        break;
      case VariableType.Int:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmInt(fsmVar.variableName));
        break;
      case VariableType.Bool:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmBool(fsmVar.variableName));
        break;
      case VariableType.GameObject:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmGameObject(fsmVar.variableName));
        break;
      case VariableType.String:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmString(fsmVar.variableName));
        break;
      case VariableType.Vector2:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmVector2(fsmVar.variableName));
        break;
      case VariableType.Vector3:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmVector3(fsmVar.variableName));
        break;
      case VariableType.Color:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmColor(fsmVar.variableName));
        break;
      case VariableType.Rect:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmRect(fsmVar.variableName));
        break;
      case VariableType.Material:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmMaterial(fsmVar.variableName));
        break;
      case VariableType.Texture:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmVector3(fsmVar.variableName));
        break;
      case VariableType.Quaternion:
        fsmVar.GetValueFrom((INamedVariable) fromFsm.Variables.GetFsmQuaternion(fsmVar.variableName));
        break;
    }
  }

  public static object GetValueFromFsmVar(Fsm fromFsm, FsmVar fsmVar)
  {
    if (fromFsm == null)
      return (object) null;
    if (fsmVar == null)
      return (object) null;
    if (fsmVar.useVariable)
    {
      string variableName = fsmVar.variableName;
      switch (fsmVar.Type)
      {
        case VariableType.Float:
          return (object) fromFsm.Variables.GetFsmFloat(variableName).Value;
        case VariableType.Int:
          return (object) fromFsm.Variables.GetFsmInt(variableName).Value;
        case VariableType.Bool:
          return (object) fromFsm.Variables.GetFsmBool(variableName).Value;
        case VariableType.GameObject:
          return (object) fromFsm.Variables.GetFsmGameObject(variableName).Value;
        case VariableType.String:
          return (object) fromFsm.Variables.GetFsmString(variableName).Value;
        case VariableType.Vector2:
          return (object) fromFsm.Variables.GetFsmVector2(variableName).Value;
        case VariableType.Vector3:
          return (object) fromFsm.Variables.GetFsmVector3(variableName).Value;
        case VariableType.Color:
          return (object) fromFsm.Variables.GetFsmColor(variableName).Value;
        case VariableType.Rect:
          return (object) fromFsm.Variables.GetFsmRect(variableName).Value;
        case VariableType.Material:
          return (object) fromFsm.Variables.GetFsmMaterial(variableName).Value;
        case VariableType.Texture:
          return (object) fromFsm.Variables.GetFsmTexture(variableName).Value;
        case VariableType.Quaternion:
          return (object) fromFsm.Variables.GetFsmQuaternion(variableName).Value;
        case VariableType.Object:
          return (object) fromFsm.Variables.GetFsmObject(variableName).Value;
      }
    }
    else
    {
      switch (fsmVar.Type)
      {
        case VariableType.Float:
          return (object) fsmVar.floatValue;
        case VariableType.Int:
          return (object) fsmVar.intValue;
        case VariableType.Bool:
          return (object) fsmVar.boolValue;
        case VariableType.GameObject:
          return (object) fsmVar.gameObjectValue;
        case VariableType.String:
          return (object) fsmVar.stringValue;
        case VariableType.Vector2:
          return (object) fsmVar.vector2Value;
        case VariableType.Vector3:
          return (object) fsmVar.vector3Value;
        case VariableType.Color:
          return (object) fsmVar.colorValue;
        case VariableType.Rect:
          return (object) fsmVar.rectValue;
        case VariableType.Material:
          return (object) fsmVar.materialValue;
        case VariableType.Texture:
          return (object) fsmVar.textureValue;
        case VariableType.Quaternion:
          return (object) fsmVar.quaternionValue;
        case VariableType.Object:
          return (object) fsmVar.objectReference;
      }
    }
    return (object) null;
  }

  public static bool ApplyValueToFsmVar(Fsm fromFsm, FsmVar fsmVar, object value)
  {
    if (fromFsm == null || fsmVar == null)
      return false;
    if (value == null)
    {
      if (fsmVar.Type == VariableType.Bool)
        fromFsm.Variables.GetFsmBool(fsmVar.variableName).Value = false;
      else if (fsmVar.Type == VariableType.Color)
        fromFsm.Variables.GetFsmColor(fsmVar.variableName).Value = Color.black;
      else if (fsmVar.Type == VariableType.Int)
        fromFsm.Variables.GetFsmInt(fsmVar.variableName).Value = 0;
      else if (fsmVar.Type == VariableType.Float)
        fromFsm.Variables.GetFsmFloat(fsmVar.variableName).Value = 0.0f;
      else if (fsmVar.Type == VariableType.GameObject)
        fromFsm.Variables.GetFsmGameObject(fsmVar.variableName).Value = (GameObject) null;
      else if (fsmVar.Type == VariableType.Material)
        fromFsm.Variables.GetFsmMaterial(fsmVar.variableName).Value = (Material) null;
      else if (fsmVar.Type == VariableType.Object)
        fromFsm.Variables.GetFsmObject(fsmVar.variableName).Value = (UnityEngine.Object) null;
      else if (fsmVar.Type == VariableType.Quaternion)
        fromFsm.Variables.GetFsmQuaternion(fsmVar.variableName).Value = Quaternion.identity;
      else if (fsmVar.Type == VariableType.Rect)
        fromFsm.Variables.GetFsmRect(fsmVar.variableName).Value = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
      else if (fsmVar.Type == VariableType.String)
        fromFsm.Variables.GetFsmString(fsmVar.variableName).Value = "";
      else if (fsmVar.Type == VariableType.String)
        fromFsm.Variables.GetFsmTexture(fsmVar.variableName).Value = (Texture) null;
      else if (fsmVar.Type == VariableType.Vector2)
        fromFsm.Variables.GetFsmVector2(fsmVar.variableName).Value = Vector2.zero;
      else if (fsmVar.Type == VariableType.Vector3)
        fromFsm.Variables.GetFsmVector3(fsmVar.variableName).Value = Vector3.zero;
      return true;
    }
    System.Type type1 = value.GetType();
    System.Type type2 = (System.Type) null;
    switch (fsmVar.Type)
    {
      case VariableType.Float:
        type2 = typeof (float);
        break;
      case VariableType.Int:
        type2 = typeof (int);
        break;
      case VariableType.Bool:
        type2 = typeof (bool);
        break;
      case VariableType.GameObject:
        type2 = typeof (GameObject);
        break;
      case VariableType.String:
        type2 = typeof (string);
        break;
      case VariableType.Vector2:
        type2 = typeof (Vector2);
        break;
      case VariableType.Vector3:
        type2 = typeof (Vector3);
        break;
      case VariableType.Color:
        type2 = typeof (Color);
        break;
      case VariableType.Rect:
        type2 = typeof (Rect);
        break;
      case VariableType.Material:
        type2 = typeof (Material);
        break;
      case VariableType.Texture:
        type2 = typeof (Texture2D);
        break;
      case VariableType.Quaternion:
        type2 = typeof (Quaternion);
        break;
      case VariableType.Object:
        type2 = typeof (UnityEngine.Object);
        break;
    }
    bool flag = true;
    if (!type2.Equals(type1))
    {
      flag = false;
      if (type2.Equals(typeof (UnityEngine.Object)))
        flag = true;
      if (!flag)
      {
        if (type1.Equals(typeof (double)))
          flag = true;
        if (type1.Equals(typeof (long)))
          flag = true;
        if (type1.Equals(typeof (byte)))
          flag = true;
      }
    }
    if (!flag)
    {
      Debug.LogError((object) $"The fsmVar value <{type2?.ToString()}> doesn't match the value <{type1?.ToString()}>");
      return false;
    }
    if (type1 == typeof (bool))
      fromFsm.Variables.GetFsmBool(fsmVar.variableName).Value = (bool) value;
    else if (type1 == typeof (Color))
      fromFsm.Variables.GetFsmColor(fsmVar.variableName).Value = (Color) value;
    else if (type1 == typeof (int))
      fromFsm.Variables.GetFsmInt(fsmVar.variableName).Value = Convert.ToInt32(value);
    else if (type1 == typeof (byte))
      fromFsm.Variables.GetFsmInt(fsmVar.variableName).Value = Convert.ToInt32(value);
    else if (type1 == typeof (long))
    {
      if (fsmVar.Type == VariableType.Int)
        fromFsm.Variables.GetFsmInt(fsmVar.variableName).Value = Convert.ToInt32(value);
      else if (fsmVar.Type == VariableType.Float)
        fromFsm.Variables.GetFsmFloat(fsmVar.variableName).Value = Convert.ToSingle(value);
    }
    else if (type1 == typeof (float))
      fromFsm.Variables.GetFsmFloat(fsmVar.variableName).Value = (float) value;
    else if (type1 == typeof (double))
      fromFsm.Variables.GetFsmFloat(fsmVar.variableName).Value = Convert.ToSingle(value);
    else if (type1 == typeof (GameObject))
      fromFsm.Variables.GetFsmGameObject(fsmVar.variableName).Value = (GameObject) value;
    else if (type1 == typeof (Material))
      fromFsm.Variables.GetFsmMaterial(fsmVar.variableName).Value = (Material) value;
    else if (type1 == typeof (UnityEngine.Object) || type2 == typeof (UnityEngine.Object))
      fromFsm.Variables.GetFsmObject(fsmVar.variableName).Value = (UnityEngine.Object) value;
    else if (type1 == typeof (Quaternion))
      fromFsm.Variables.GetFsmQuaternion(fsmVar.variableName).Value = (Quaternion) value;
    else if (type1 == typeof (Rect))
      fromFsm.Variables.GetFsmRect(fsmVar.variableName).Value = (Rect) value;
    else if (type1 == typeof (string))
      fromFsm.Variables.GetFsmString(fsmVar.variableName).Value = (string) value;
    else if (type1 == typeof (Texture2D))
      fromFsm.Variables.GetFsmTexture(fsmVar.variableName).Value = (Texture) value;
    else if (type1 == typeof (Vector2))
      fromFsm.Variables.GetFsmVector2(fsmVar.variableName).Value = (Vector2) value;
    else if (type1 == typeof (Vector3))
      fromFsm.Variables.GetFsmVector3(fsmVar.variableName).Value = (Vector3) value;
    else
      Debug.LogWarning((object) ("?!?!" + type1?.ToString()));
    return true;
  }

  public static float GetFloatFromObject(
    object _obj,
    VariableType targetType,
    bool fastProcessingIfPossible)
  {
    if (targetType == VariableType.Int || targetType == VariableType.Float)
      return Convert.ToSingle(_obj);
    if (targetType == VariableType.Vector2)
    {
      Vector2 vector2 = (Vector2) _obj;
      if (vector2 != Vector2.zero)
        return !fastProcessingIfPossible ? vector2.magnitude : vector2.sqrMagnitude;
    }
    if (targetType == VariableType.Vector3)
    {
      Vector3 vector3 = (Vector3) _obj;
      if (vector3 != Vector3.zero)
        return !fastProcessingIfPossible ? vector3.magnitude : vector3.sqrMagnitude;
    }
    if (targetType == VariableType.GameObject)
    {
      GameObject gameObject = (GameObject) _obj;
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
      {
        MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
          return component.bounds.size.x * component.bounds.size.y * component.bounds.size.z;
      }
    }
    if (targetType == VariableType.Rect)
    {
      Rect rect = (Rect) _obj;
      return rect.width * rect.height;
    }
    if (targetType == VariableType.String)
    {
      string s = (string) _obj;
      if (s != null)
        return float.Parse(s);
    }
    return 0.0f;
  }

  public static string ParseFsmVarToString(Fsm fsm, FsmVar fsmVar)
  {
    if (fsmVar == null)
      return "";
    object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(fsm, fsmVar);
    if (valueFromFsmVar == null)
      return "";
    if (fsmVar.Type == VariableType.String)
      return (string) valueFromFsmVar;
    if (fsmVar.Type == VariableType.Bool)
      return !(bool) valueFromFsmVar ? "0" : "1";
    if (fsmVar.Type == VariableType.Float)
      return float.Parse(valueFromFsmVar.ToString()).ToString();
    if (fsmVar.Type == VariableType.Int)
      return int.Parse(valueFromFsmVar.ToString()).ToString();
    if (fsmVar.Type == VariableType.Vector2)
    {
      Vector2 vector2 = (Vector2) valueFromFsmVar;
      return $"{vector2.x.ToString()},{vector2.y.ToString()}";
    }
    if (fsmVar.Type == VariableType.Vector3)
    {
      Vector3 vector3 = (Vector3) valueFromFsmVar;
      return $"{vector3.x.ToString()},{vector3.y.ToString()},{vector3.z.ToString()}";
    }
    if (fsmVar.Type == VariableType.Quaternion)
    {
      Quaternion quaternion = (Quaternion) valueFromFsmVar;
      return $"{quaternion.x.ToString()},{quaternion.y.ToString()},{quaternion.z.ToString()},{quaternion.w.ToString()}";
    }
    if (fsmVar.Type == VariableType.Rect)
    {
      Rect rect = (Rect) valueFromFsmVar;
      string[] strArray = new string[7];
      strArray[0] = rect.x.ToString();
      strArray[1] = ",";
      float num = rect.y;
      strArray[2] = num.ToString();
      strArray[3] = ",";
      num = rect.width;
      strArray[4] = num.ToString();
      strArray[5] = ",";
      num = rect.height;
      strArray[6] = num.ToString();
      return string.Concat(strArray);
    }
    if (fsmVar.Type == VariableType.Color)
    {
      Color color = (Color) valueFromFsmVar;
      return $"{color.r.ToString()},{color.g.ToString()},{color.b.ToString()},{color.a.ToString()}";
    }
    if (fsmVar.Type == VariableType.GameObject)
      return ((UnityEngine.Object) valueFromFsmVar).name;
    if (fsmVar.Type == VariableType.Material)
      return ((UnityEngine.Object) valueFromFsmVar).name;
    if (fsmVar.Type == VariableType.Texture)
      return ((UnityEngine.Object) valueFromFsmVar).name;
    Debug.LogWarning((object) ("ParseValueToString type not supported " + valueFromFsmVar.GetType()?.ToString()));
    return $"<{fsmVar.Type.ToString()}> not supported";
  }

  public static string ParseValueToString(object item, bool useBytes) => "";

  public static string ParseValueToString(object item)
  {
    if (item.GetType() == typeof (string))
      return $"string({item.ToString()})";
    if (item.GetType() == typeof (bool))
      return $"bool({((bool) item ? 1 : 0).ToString()})";
    if (item.GetType() == typeof (float))
      return $"float({float.Parse(item.ToString()).ToString()})";
    if (item.GetType() == typeof (int))
      return $"int({int.Parse(item.ToString()).ToString()})";
    if (item.GetType() == typeof (Vector2))
    {
      Vector2 vector2 = (Vector2) item;
      return $"vector2({vector2.x.ToString()},{vector2.y.ToString()})";
    }
    if (item.GetType() == typeof (Vector3))
    {
      Vector3 vector3 = (Vector3) item;
      return $"vector3({vector3.x.ToString()},{vector3.y.ToString()},{vector3.z.ToString()})";
    }
    if (item.GetType() == typeof (Vector4))
    {
      Vector4 vector4 = (Vector4) item;
      return $"vector4({vector4.x.ToString()},{vector4.y.ToString()},{vector4.z.ToString()},{vector4.w.ToString()})";
    }
    if (item.GetType() == typeof (Quaternion))
    {
      Quaternion quaternion = (Quaternion) item;
      return $"quaternion({quaternion.x.ToString()},{quaternion.y.ToString()},{quaternion.z.ToString()},{quaternion.w.ToString()})";
    }
    if (item.GetType() == typeof (Rect))
    {
      Rect rect = (Rect) item;
      return $"rect({rect.x.ToString()},{rect.y.ToString()},{rect.width.ToString()},{rect.height.ToString()})";
    }
    if (item.GetType() == typeof (Color))
    {
      Color color = (Color) item;
      return $"color({color.r.ToString()},{color.g.ToString()},{color.b.ToString()},{color.a.ToString()})";
    }
    if (item.GetType() == typeof (Texture2D))
      return $"texture({Convert.ToBase64String(((Texture2D) item).EncodeToPNG())})";
    if (item.GetType() == typeof (GameObject))
      return $"gameObject({((UnityEngine.Object) item).name})";
    Debug.LogWarning((object) ("ParseValueToString type not supported " + item.GetType()?.ToString()));
    return $"<{item.GetType()?.ToString()}> not supported";
  }

  public static object ParseValueFromString(string source, bool useBytes) => (object) null;

  public static object ParseValueFromString(string source, VariableType type)
  {
    System.Type type1 = typeof (string);
    switch (type)
    {
      case VariableType.Unknown:
        return PlayMakerUtils.ParseValueFromString(source);
      case VariableType.Float:
        type1 = typeof (float);
        break;
      case VariableType.Int:
        type1 = typeof (int);
        break;
      case VariableType.Bool:
        type1 = typeof (bool);
        break;
      case VariableType.GameObject:
        type1 = typeof (GameObject);
        break;
      case VariableType.Vector2:
        type1 = typeof (Vector2);
        break;
      case VariableType.Vector3:
        type1 = typeof (Vector3);
        break;
      case VariableType.Color:
        type1 = typeof (Color);
        break;
      case VariableType.Rect:
        type1 = typeof (Rect);
        break;
      case VariableType.Quaternion:
        type1 = typeof (Quaternion);
        break;
    }
    return PlayMakerUtils.ParseValueFromString(source, type1);
  }

  public static object ParseValueFromString(string source, System.Type type)
  {
    if (source == null)
      return (object) null;
    if (type == typeof (string))
      return (object) source;
    if (type == typeof (bool))
    {
      if (string.Equals(source, "true", StringComparison.OrdinalIgnoreCase))
        return (object) true;
      return string.Equals(source, "false", StringComparison.OrdinalIgnoreCase) ? (object) false : (object) (int.Parse(source) != 0);
    }
    if (type == typeof (int))
      return (object) int.Parse(source);
    if (type == typeof (float))
      return (object) float.Parse(source);
    if (type == typeof (Vector2))
    {
      string str1 = "vector2\\([x],[y]\\)";
      string str2 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str1.Replace("[x]", $"(?<x>{str2})").Replace("[y]", $"(?<y>{str2})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" ? (object) new Vector2(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value)) : (object) Vector2.zero;
    }
    if (type == typeof (Vector3))
    {
      string str3 = "vector3\\([x],[y],[z]\\)";
      string str4 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str3.Replace("[x]", $"(?<x>{str4})").Replace("[y]", $"(?<y>{str4})").Replace("[z]", $"(?<z>{str4})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" ? (object) new Vector3(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value)) : (object) Vector3.zero;
    }
    if (type == typeof (Vector4))
    {
      string str5 = "vector4\\([x],[y],[z],[w]\\)";
      string str6 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str5.Replace("[x]", $"(?<x>{str6})").Replace("[y]", $"(?<y>{str6})").Replace("[z]", $"(?<z>{str6})").Replace("[w]", $"(?<w>{str6})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" && match.Groups["z"].Value != "" ? (object) new Vector4(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value), float.Parse(match.Groups["w"].Value)) : (object) Vector4.zero;
    }
    if (type == typeof (Rect))
    {
      string str7 = "rect\\([x],[y],[w],[h]\\)";
      string str8 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str7.Replace("[x]", $"(?<x>{str8})").Replace("[y]", $"(?<y>{str8})").Replace("[w]", $"(?<w>{str8})").Replace("[h]", $"(?<h>{str8})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["w"].Value != "" && match.Groups["h"].Value != "" ? (object) new Rect(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["w"].Value), float.Parse(match.Groups["h"].Value)) : (object) new Rect(0.0f, 0.0f, 0.0f, 0.0f);
    }
    if (type == typeof (Quaternion))
    {
      string str9 = "quaternion\\([x],[y],[z],[w]\\)";
      string str10 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str9.Replace("[x]", $"(?<x>{str10})").Replace("[y]", $"(?<y>{str10})").Replace("[z]", $"(?<z>{str10})").Replace("[w]", $"(?<w>{str10})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" && match.Groups["z"].Value != "" ? (object) new Quaternion(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value), float.Parse(match.Groups["w"].Value)) : (object) Quaternion.identity;
    }
    if (type == typeof (Color))
    {
      string str11 = "color\\([r],[g],[b],[a]\\)";
      string str12 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str11.Replace("[r]", $"(?<r>{str12})").Replace("[g]", $"(?<g>{str12})").Replace("[b]", $"(?<b>{str12})").Replace("[a]", $"(?<a>{str12})")).Match(source);
      return match.Groups["r"].Value != "" && match.Groups["g"].Value != "" && match.Groups["b"].Value != "" && match.Groups["a"].Value != "" ? (object) new Color(float.Parse(match.Groups["r"].Value), float.Parse(match.Groups["g"].Value), float.Parse(match.Groups["b"].Value), float.Parse(match.Groups["a"].Value)) : (object) Color.black;
    }
    if (type == typeof (GameObject))
    {
      source = source.Substring(11, source.Length - 12);
      return (object) GameObject.Find(source);
    }
    Debug.LogWarning((object) ("ParseValueFromString failed for " + source));
    return (object) null;
  }

  public static object ParseValueFromString(string source)
  {
    if (source == null)
      return (object) null;
    if (source.StartsWith("string("))
    {
      source = source.Substring(7, source.Length - 8);
      return (object) source;
    }
    if (source.StartsWith("bool("))
    {
      source = source.Substring(5, source.Length - 6);
      return (object) (int.Parse(source) == 1);
    }
    if (source.StartsWith("int("))
    {
      source = source.Substring(4, source.Length - 5);
      return (object) int.Parse(source);
    }
    if (source.StartsWith("float("))
    {
      source = source.Substring(6, source.Length - 7);
      return (object) float.Parse(source);
    }
    if (source.StartsWith("vector2("))
    {
      string str1 = "vector2\\([x],[y]\\)";
      string str2 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str1.Replace("[x]", $"(?<x>{str2})").Replace("[y]", $"(?<y>{str2})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" ? (object) new Vector2(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value)) : (object) Vector2.zero;
    }
    if (source.StartsWith("vector3("))
    {
      string str3 = "vector3\\([x],[y],[z]\\)";
      string str4 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str3.Replace("[x]", $"(?<x>{str4})").Replace("[y]", $"(?<y>{str4})").Replace("[z]", $"(?<z>{str4})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" ? (object) new Vector3(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value)) : (object) Vector3.zero;
    }
    if (source.StartsWith("vector4("))
    {
      string str5 = "vector4\\([x],[y],[z],[w]\\)";
      string str6 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str5.Replace("[x]", $"(?<x>{str6})").Replace("[y]", $"(?<y>{str6})").Replace("[z]", $"(?<z>{str6})").Replace("[w]", $"(?<w>{str6})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" && match.Groups["z"].Value != "" ? (object) new Vector4(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value), float.Parse(match.Groups["w"].Value)) : (object) Vector4.zero;
    }
    if (source.StartsWith("rect("))
    {
      string str7 = "rect\\([x],[y],[w],[h]\\)";
      string str8 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str7.Replace("[x]", $"(?<x>{str8})").Replace("[y]", $"(?<y>{str8})").Replace("[w]", $"(?<w>{str8})").Replace("[h]", $"(?<h>{str8})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["w"].Value != "" && match.Groups["h"].Value != "" ? (object) new Rect(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["w"].Value), float.Parse(match.Groups["h"].Value)) : (object) new Rect(0.0f, 0.0f, 0.0f, 0.0f);
    }
    if (source.StartsWith("quaternion("))
    {
      string str9 = "quaternion\\([x],[y],[z],[w]\\)";
      string str10 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str9.Replace("[x]", $"(?<x>{str10})").Replace("[y]", $"(?<y>{str10})").Replace("[z]", $"(?<z>{str10})").Replace("[w]", $"(?<w>{str10})")).Match(source);
      return match.Groups["x"].Value != "" && match.Groups["y"].Value != "" && match.Groups["z"].Value != "" && match.Groups["z"].Value != "" ? (object) new Quaternion(float.Parse(match.Groups["x"].Value), float.Parse(match.Groups["y"].Value), float.Parse(match.Groups["z"].Value), float.Parse(match.Groups["w"].Value)) : (object) Quaternion.identity;
    }
    if (source.StartsWith("color("))
    {
      string str11 = "color\\([r],[g],[b],[a]\\)";
      string str12 = "[-+]?[0-9]*\\.?[0-9]+([eE][-+]?[0-9]+)?";
      Match match = new Regex("^\\s*" + str11.Replace("[r]", $"(?<r>{str12})").Replace("[g]", $"(?<g>{str12})").Replace("[b]", $"(?<b>{str12})").Replace("[a]", $"(?<a>{str12})")).Match(source);
      return match.Groups["r"].Value != "" && match.Groups["g"].Value != "" && match.Groups["b"].Value != "" && match.Groups["a"].Value != "" ? (object) new Color(float.Parse(match.Groups["r"].Value), float.Parse(match.Groups["g"].Value), float.Parse(match.Groups["b"].Value), float.Parse(match.Groups["a"].Value)) : (object) Color.black;
    }
    if (source.StartsWith("texture("))
    {
      source = source.Substring(8, source.Length - 9);
      byte[] data = Convert.FromBase64String(source);
      Texture2D tex = new Texture2D(16 /*0x10*/, 16 /*0x10*/);
      tex.LoadImage(data);
      return (object) tex;
    }
    if (source.StartsWith("gameObject("))
    {
      source = source.Substring(11, source.Length - 12);
      return (object) GameObject.Find(source);
    }
    Debug.LogWarning((object) ("ParseValueFromString failed for " + source));
    return (object) null;
  }
}
