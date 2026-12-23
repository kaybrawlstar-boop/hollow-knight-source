// Decompiled with JetBrains decompiler
// Type: PlayMakerUGuiComponentProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class PlayMakerUGuiComponentProxy : MonoBehaviour
{
  public bool debug;
  private string error;
  public OwnerDefaultOption UiTargetOption;
  public GameObject UiTarget;
  public PlayMakerUGuiComponentProxy.ActionType action;
  public PlayMakerUGuiComponentProxy.FsmVariableSetup fsmVariableSetup;
  private FsmFloat fsmFloatTarget;
  private FsmBool fsmBoolTarget;
  private FsmVector2 fsmVector2Target;
  private FsmString fsmStringTarget;
  public PlayMakerUGuiComponentProxy.FsmEventSetup fsmEventSetup;
  private FsmEventTarget fsmEventTarget;
  private bool WatchInputField;
  private InputField inputField;
  private string lastInputFieldValue;

  private void Start()
  {
    if (this.action == PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
      this.SetupVariableTarget();
    else
      this.SetupEventTarget();
    this.SetupUiListeners();
  }

  private void Update()
  {
    if (!this.WatchInputField || !((UnityEngine.Object) this.inputField != (UnityEngine.Object) null) || this.inputField.text.Equals(this.lastInputFieldValue))
      return;
    this.lastInputFieldValue = this.inputField.text;
    this.SetFsmVariable(this.lastInputFieldValue);
  }

  private void SetupEventTarget()
  {
    if (this.fsmEventTarget == null)
      this.fsmEventTarget = new FsmEventTarget();
    if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.BroadCastAll)
    {
      this.fsmEventTarget.target = FsmEventTarget.EventTarget.BroadcastAll;
      this.fsmEventTarget.excludeSelf = (FsmBool) false;
    }
    else if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.FsmComponent)
    {
      this.fsmEventTarget.target = FsmEventTarget.EventTarget.FSMComponent;
      this.fsmEventTarget.fsmComponent = this.fsmEventSetup.fsmComponent;
    }
    else if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.GameObject)
    {
      this.fsmEventTarget.target = FsmEventTarget.EventTarget.GameObject;
      this.fsmEventTarget.gameObject = new FsmOwnerDefault();
      this.fsmEventTarget.gameObject.OwnerOption = OwnerDefaultOption.SpecifyGameObject;
      this.fsmEventTarget.gameObject.GameObject.Value = this.fsmEventSetup.gameObject;
    }
    else
    {
      if (this.fsmEventSetup.target != PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.Owner)
        return;
      this.fsmEventTarget.ResetParameters();
      this.fsmEventTarget.target = FsmEventTarget.EventTarget.GameObject;
      this.fsmEventTarget.gameObject = new FsmOwnerDefault();
      this.fsmEventTarget.gameObject.OwnerOption = OwnerDefaultOption.SpecifyGameObject;
      this.fsmEventTarget.gameObject.GameObject.Value = this.gameObject;
    }
  }

  private void SetupVariableTarget()
  {
    if (this.fsmVariableSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyVariableTarget.GlobalVariable)
    {
      if (this.fsmVariableSetup.variableType == VariableType.Bool)
        this.fsmBoolTarget = FsmVariables.GlobalVariables.FindFsmBool(this.fsmVariableSetup.variableName);
      else if (this.fsmVariableSetup.variableType == VariableType.Float)
        this.fsmFloatTarget = FsmVariables.GlobalVariables.FindFsmFloat(this.fsmVariableSetup.variableName);
      else if (this.fsmVariableSetup.variableType == VariableType.Vector2)
      {
        this.fsmVector2Target = FsmVariables.GlobalVariables.FindFsmVector2(this.fsmVariableSetup.variableName);
      }
      else
      {
        if (this.fsmVariableSetup.variableType != VariableType.String)
          return;
        this.fsmStringTarget = FsmVariables.GlobalVariables.FindFsmString(this.fsmVariableSetup.variableName);
      }
    }
    else if (this.fsmVariableSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyVariableTarget.FsmComponent)
    {
      if ((UnityEngine.Object) this.fsmVariableSetup.fsmComponent != (UnityEngine.Object) null)
      {
        if (this.fsmVariableSetup.variableType == VariableType.Bool)
          this.fsmBoolTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmBool(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Float)
          this.fsmFloatTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmFloat(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Vector2)
        {
          this.fsmVector2Target = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmVector2(this.fsmVariableSetup.variableName);
        }
        else
        {
          if (this.fsmVariableSetup.variableType != VariableType.String)
            return;
          this.fsmStringTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmString(this.fsmVariableSetup.variableName);
        }
      }
      else
        Debug.LogError((object) "set to target a FsmComponent but fsmEventTarget.target is null");
    }
    else if (this.fsmVariableSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyVariableTarget.Owner)
    {
      if ((UnityEngine.Object) this.fsmVariableSetup.gameObject != (UnityEngine.Object) null)
      {
        if (!((UnityEngine.Object) this.fsmVariableSetup.fsmComponent != (UnityEngine.Object) null))
          return;
        if (this.fsmVariableSetup.variableType == VariableType.Bool)
          this.fsmBoolTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmBool(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Float)
          this.fsmFloatTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmFloat(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Vector2)
        {
          this.fsmVector2Target = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmVector2(this.fsmVariableSetup.variableName);
        }
        else
        {
          if (this.fsmVariableSetup.variableType != VariableType.String)
            return;
          this.fsmStringTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmString(this.fsmVariableSetup.variableName);
        }
      }
      else
        Debug.LogError((object) "set to target Owbner but fsmEventTarget.target is null");
    }
    else
    {
      if (this.fsmVariableSetup.target != PlayMakerUGuiComponentProxy.PlayMakerProxyVariableTarget.GameObject)
        return;
      if ((UnityEngine.Object) this.fsmVariableSetup.gameObject != (UnityEngine.Object) null)
      {
        if (!((UnityEngine.Object) this.fsmVariableSetup.fsmComponent != (UnityEngine.Object) null))
          return;
        if (this.fsmVariableSetup.variableType == VariableType.Bool)
          this.fsmBoolTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmBool(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Float)
          this.fsmFloatTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmFloat(this.fsmVariableSetup.variableName);
        else if (this.fsmVariableSetup.variableType == VariableType.Vector2)
        {
          this.fsmVector2Target = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmVector2(this.fsmVariableSetup.variableName);
        }
        else
        {
          if (this.fsmVariableSetup.variableType != VariableType.String)
            return;
          this.fsmStringTarget = this.fsmVariableSetup.fsmComponent.FsmVariables.FindFsmString(this.fsmVariableSetup.variableName);
        }
      }
      else
        Debug.LogError((object) "set to target a Gameobject but fsmEventTarget.target is null");
    }
  }

  private void SetupUiListeners()
  {
    if ((UnityEngine.Object) this.UiTarget.GetComponent<Button>() != (UnityEngine.Object) null)
      this.UiTarget.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
    if ((UnityEngine.Object) this.UiTarget.GetComponent<Toggle>() != (UnityEngine.Object) null)
    {
      this.UiTarget.GetComponent<Toggle>().onValueChanged.AddListener(new UnityAction<bool>(this.OnValueChanged));
      if (this.action == PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
        this.SetFsmVariable(this.UiTarget.GetComponent<Toggle>().isOn);
    }
    if ((UnityEngine.Object) this.UiTarget.GetComponent<Slider>() != (UnityEngine.Object) null)
    {
      this.UiTarget.GetComponent<Slider>().onValueChanged.AddListener(new UnityAction<float>(this.OnValueChanged));
      if (this.action == PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
        this.SetFsmVariable(this.UiTarget.GetComponent<Slider>().value);
    }
    if ((UnityEngine.Object) this.UiTarget.GetComponent<Scrollbar>() != (UnityEngine.Object) null)
    {
      this.UiTarget.GetComponent<Scrollbar>().onValueChanged.AddListener(new UnityAction<float>(this.OnValueChanged));
      if (this.action == PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
        this.SetFsmVariable(this.UiTarget.GetComponent<Scrollbar>().value);
    }
    if ((UnityEngine.Object) this.UiTarget.GetComponent<ScrollRect>() != (UnityEngine.Object) null)
    {
      this.UiTarget.GetComponent<ScrollRect>().onValueChanged.AddListener(new UnityAction<Vector2>(this.OnValueChanged));
      if (this.action == PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
        this.SetFsmVariable(this.UiTarget.GetComponent<ScrollRect>().normalizedPosition);
    }
    if (!((UnityEngine.Object) this.UiTarget.GetComponent<InputField>() != (UnityEngine.Object) null))
      return;
    this.UiTarget.GetComponent<InputField>().onEndEdit.AddListener(new UnityAction<string>(this.onEndEdit));
    if (this.action != PlayMakerUGuiComponentProxy.ActionType.SetFsmVariable)
      return;
    this.WatchInputField = true;
    this.inputField = this.UiTarget.GetComponent<InputField>();
    this.lastInputFieldValue = "";
  }

  protected void OnClick()
  {
    if (this.debug)
      Debug.Log((object) nameof (OnClick));
    this.FirePlayMakerEvent(new FsmEventData());
  }

  protected void OnValueChanged(bool value)
  {
    if (this.debug)
      Debug.Log((object) ("OnValueChanged(bool): " + value.ToString()));
    if (this.action == PlayMakerUGuiComponentProxy.ActionType.SendFsmEvent)
      this.FirePlayMakerEvent(new FsmEventData()
      {
        BoolData = value
      });
    else
      this.SetFsmVariable(value);
  }

  protected void OnValueChanged(float value)
  {
    if (this.debug)
      Debug.Log((object) ("OnValueChanged(float): " + value.ToString()));
    if (this.action == PlayMakerUGuiComponentProxy.ActionType.SendFsmEvent)
      this.FirePlayMakerEvent(new FsmEventData()
      {
        FloatData = value
      });
    else
      this.SetFsmVariable(value);
  }

  protected void OnValueChanged(Vector2 value)
  {
    if (this.debug)
      Debug.Log((object) ("OnValueChanged(vector2): " + value.ToString()));
    if (this.action == PlayMakerUGuiComponentProxy.ActionType.SendFsmEvent)
      this.FirePlayMakerEvent(new FsmEventData()
      {
        Vector2Data = value
      });
    else
      this.SetFsmVariable(value);
  }

  protected void onEndEdit(string value)
  {
    if (this.debug)
      Debug.Log((object) ("onEndEdit(string): " + value));
    if (this.action == PlayMakerUGuiComponentProxy.ActionType.SendFsmEvent)
      this.FirePlayMakerEvent(new FsmEventData()
      {
        StringData = value
      });
    else
      this.SetFsmVariable(value);
  }

  private void SetFsmVariable(Vector2 value)
  {
    if (this.fsmVector2Target != null)
    {
      if (this.debug)
        Debug.Log((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Vector2 set to {value.ToString()}");
      this.fsmVector2Target.Value = value;
    }
    else
      Debug.LogError((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Vector2 MISSING !!", (UnityEngine.Object) this.gameObject);
  }

  private void SetFsmVariable(bool value)
  {
    if (this.fsmBoolTarget != null)
    {
      if (this.debug)
        Debug.Log((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Bool set to {value.ToString()}");
      this.fsmBoolTarget.Value = value;
    }
    else
      Debug.LogError((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Bool MISSING !!", (UnityEngine.Object) this.gameObject);
  }

  private void SetFsmVariable(float value)
  {
    if (this.fsmFloatTarget != null)
    {
      if (this.debug)
        Debug.Log((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Float set to {value.ToString()}");
      this.fsmFloatTarget.Value = value;
    }
    else
      Debug.LogError((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm Float MISSING !!", (UnityEngine.Object) this.gameObject);
  }

  private void SetFsmVariable(string value)
  {
    if (this.fsmStringTarget != null)
    {
      if (this.debug)
        Debug.Log((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm String set to {value}");
      this.fsmStringTarget.Value = value;
    }
    else
      Debug.LogError((object) $"PlayMakerUGuiComponentProxy on {this.name}: Fsm String MISSING !!", (UnityEngine.Object) this.gameObject);
  }

  private void FirePlayMakerEvent(FsmEventData eventData)
  {
    if (eventData != null)
      Fsm.EventData = eventData;
    this.fsmEventTarget.excludeSelf = (FsmBool) false;
    if ((UnityEngine.Object) PlayMakerUGuiSceneProxy.fsm == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Missing 'PlayMaker UGui' prefab in scene");
    }
    else
    {
      Fsm fsm = PlayMakerUGuiSceneProxy.fsm.Fsm;
      if (this.debug)
        Debug.Log((object) ("Fire event: " + this.GetEventString()));
      FsmEventTarget fsmEventTarget = this.fsmEventTarget;
      string eventString = this.GetEventString();
      fsm.Event(fsmEventTarget, eventString);
    }
  }

  public bool DoesTargetImplementsEvent()
  {
    string eventString = this.GetEventString();
    if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.BroadCastAll)
      return FsmEvent.IsEventGlobal(eventString);
    if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.FsmComponent)
      return PlayMakerUtils.DoesFsmImplementsEvent(this.fsmEventSetup.fsmComponent, eventString);
    if (this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.GameObject)
      return PlayMakerUtils.DoesGameObjectImplementsEvent(this.fsmEventSetup.gameObject, eventString);
    return this.fsmEventSetup.target == PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget.Owner && PlayMakerUtils.DoesGameObjectImplementsEvent(this.gameObject, eventString);
  }

  private string GetEventString()
  {
    return !string.IsNullOrEmpty(this.fsmEventSetup.customEventName) ? this.fsmEventSetup.customEventName : this.fsmEventSetup.builtInEventName;
  }

  public enum ActionType
  {
    SendFsmEvent,
    SetFsmVariable,
  }

  public enum PlayMakerProxyEventTarget
  {
    Owner,
    GameObject,
    BroadCastAll,
    FsmComponent,
  }

  public enum PlayMakerProxyVariableTarget
  {
    Owner,
    GameObject,
    GlobalVariable,
    FsmComponent,
  }

  [Serializable]
  public struct FsmVariableSetup
  {
    public PlayMakerUGuiComponentProxy.PlayMakerProxyVariableTarget target;
    public GameObject gameObject;
    public PlayMakerFSM fsmComponent;
    public int fsmIndex;
    public int variableIndex;
    public VariableType variableType;
    public string variableName;
  }

  [Serializable]
  public struct FsmEventSetup
  {
    public PlayMakerUGuiComponentProxy.PlayMakerProxyEventTarget target;
    public GameObject gameObject;
    public PlayMakerFSM fsmComponent;
    public string customEventName;
    public string builtInEventName;
  }
}
