// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CallMethodProper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.ScriptControl)]
public class CallMethodProper : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The game object that owns the Behaviour.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.Behaviour)]
  [HutongGames.PlayMaker.Tooltip("The Behaviour that contains the method to start as a coroutine.")]
  public FsmString behaviour;
  [UIHint(UIHint.Method)]
  [HutongGames.PlayMaker.Tooltip("Name of the method to call on the component")]
  public FsmString methodName;
  [HutongGames.PlayMaker.Tooltip("Method paramters. NOTE: these must match the method's signature!")]
  public FsmVar[] parameters;
  [ActionSection("Store Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result of the method call.")]
  public FsmVar storeResult;
  private UnityEngine.Object cachedBehaviour;
  private System.Type cachedType;
  private MethodInfo cachedMethodInfo;
  private ParameterInfo[] cachedParameterInfo;
  private object[] parametersArray;
  private string errorString;
  private MonoBehaviour component;

  public override void OnEnter()
  {
    this.parametersArray = new object[this.parameters.Length];
    this.DoMethodCall();
    this.Finish();
  }

  private void DoMethodCall()
  {
    if (this.behaviour.Value == null)
    {
      this.Finish();
    }
    else
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((UnityEngine.Object) ownerDefaultTarget == (UnityEngine.Object) null)
        return;
      this.component = ownerDefaultTarget.GetComponent(this.behaviour.Value) as MonoBehaviour;
      if ((UnityEngine.Object) this.component == (UnityEngine.Object) null)
      {
        this.LogWarning($"CallMethodProper: {ownerDefaultTarget.name} missing behaviour: {this.behaviour.Value}");
      }
      else
      {
        if (this.cachedMethodInfo == (MethodInfo) null)
        {
          this.errorString = string.Empty;
          if (!this.DoCache())
          {
            Debug.LogError((object) this.errorString);
            this.Finish();
            return;
          }
        }
        object obj = (object) null;
        if (this.cachedParameterInfo.Length == 0)
        {
          obj = this.cachedMethodInfo.Invoke((object) this.cachedBehaviour, (object[]) null);
        }
        else
        {
          for (int index = 0; index < this.parameters.Length; ++index)
          {
            FsmVar parameter = this.parameters[index];
            parameter.UpdateValue();
            this.parametersArray[index] = parameter.GetValue();
          }
          try
          {
            obj = this.cachedMethodInfo.Invoke((object) this.cachedBehaviour, this.parametersArray);
          }
          catch (Exception ex)
          {
            Debug.LogError((object) $"CallMethodProper error on {this.Fsm.OwnerName} -> {ex?.ToString()}");
          }
        }
        if (this.storeResult.Type == VariableType.Unknown)
          return;
        this.storeResult.SetValue(obj);
      }
    }
  }

  private bool DoCache()
  {
    this.cachedBehaviour = (UnityEngine.Object) this.component;
    this.cachedType = ((object) this.component).GetType();
    this.cachedMethodInfo = this.cachedType.GetMethod(this.methodName.Value);
    if (this.cachedMethodInfo == (MethodInfo) null)
    {
      this.errorString = $"{this.errorString}Method Name is invalid: {this.methodName.Value}\n";
      this.Finish();
      return false;
    }
    this.cachedParameterInfo = this.cachedMethodInfo.GetParameters();
    return true;
  }
}
