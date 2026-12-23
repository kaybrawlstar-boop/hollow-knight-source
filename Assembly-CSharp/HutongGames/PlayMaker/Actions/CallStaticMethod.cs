// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CallStaticMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.ScriptControl)]
[HutongGames.PlayMaker.Tooltip("Call a static method in a class.")]
public class CallStaticMethod : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Full path to the class that contains the static method.")]
  public FsmString className;
  [HutongGames.PlayMaker.Tooltip("The static method to call.")]
  public FsmString methodName;
  [HutongGames.PlayMaker.Tooltip("Method paramters. NOTE: these must match the method's signature!")]
  public FsmVar[] parameters;
  [ActionSection("Store Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result of the method call.")]
  public FsmVar storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;
  private System.Type cachedType;
  private string cachedClassName;
  private string cachedMethodName;
  private MethodInfo cachedMethodInfo;
  private ParameterInfo[] cachedParameterInfo;
  private object[] parametersArray;
  private string errorString;

  public override void OnEnter()
  {
    this.parametersArray = new object[this.parameters.Length];
    this.DoMethodCall();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoMethodCall();

  private void DoMethodCall()
  {
    if (this.className == null || string.IsNullOrEmpty(this.className.Value))
    {
      this.Finish();
    }
    else
    {
      if (this.cachedClassName != this.className.Value || this.cachedMethodName != this.methodName.Value)
      {
        this.errorString = string.Empty;
        if (!this.DoCache())
        {
          Debug.LogError((object) this.errorString);
          this.Finish();
          return;
        }
      }
      object obj;
      if (this.cachedParameterInfo.Length == 0)
      {
        obj = this.cachedMethodInfo.Invoke((object) null, (object[]) null);
      }
      else
      {
        for (int index = 0; index < this.parameters.Length; ++index)
        {
          FsmVar parameter = this.parameters[index];
          parameter.UpdateValue();
          this.parametersArray[index] = parameter.GetValue();
        }
        obj = this.cachedMethodInfo.Invoke((object) null, this.parametersArray);
      }
      this.storeResult.SetValue(obj);
    }
  }

  private bool DoCache()
  {
    this.cachedType = (System.Type) ReflectionUtils.GetGlobalType(this.className.Value);
    if (this.cachedType == (System.Type) null)
    {
      this.errorString = $"{this.errorString}Class is invalid: {this.className.Value}\n";
      this.Finish();
      return false;
    }
    this.cachedClassName = this.className.Value;
    List<System.Type> typeList = new List<System.Type>(this.parameters.Length);
    foreach (FsmVar parameter in this.parameters)
      typeList.Add((System.Type) parameter.RealType);
    this.cachedMethodInfo = this.cachedType.GetMethod(this.methodName.Value, typeList.ToArray());
    if (this.cachedMethodInfo == (MethodInfo) null)
    {
      this.errorString = $"{this.errorString}Invalid Method Name or Parameters: {this.methodName.Value}\n";
      this.Finish();
      return false;
    }
    this.cachedMethodName = this.methodName.Value;
    this.cachedParameterInfo = this.cachedMethodInfo.GetParameters();
    return true;
  }

  public override string ErrorCheck()
  {
    this.errorString = string.Empty;
    this.DoCache();
    if (!string.IsNullOrEmpty(this.errorString))
      return this.errorString;
    if (this.parameters.Length != this.cachedParameterInfo.Length)
      return $"Parameter count does not match method.\nMethod has {this.cachedParameterInfo.Length.ToString()} parameters.\nYou specified {this.parameters.Length.ToString()} paramaters.";
    for (int index = 0; index < this.parameters.Length; ++index)
    {
      System.Type realType = (System.Type) this.parameters[index].RealType;
      System.Type parameterType = this.cachedParameterInfo[index].ParameterType;
      if ((object) realType != (object) parameterType)
        return $"Parameters do not match method signature.\nParameter {(index + 1).ToString()} ({realType?.ToString()}) should be of type: {parameterType?.ToString()}";
    }
    if ((object) this.cachedMethodInfo.ReturnType == (object) typeof (void))
    {
      if (!string.IsNullOrEmpty(this.storeResult.variableName))
        return "Method does not have return.\nSpecify 'none' in Store Result.";
    }
    else if ((object) this.cachedMethodInfo.ReturnType != (object) this.storeResult.RealType)
      return "Store Result is of the wrong type.\nIt should be of type: " + this.cachedMethodInfo.ReturnType?.ToString();
    return string.Empty;
  }
}
