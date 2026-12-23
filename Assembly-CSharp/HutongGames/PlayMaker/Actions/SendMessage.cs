// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SendMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.ScriptControl)]
[HutongGames.PlayMaker.Tooltip("Sends a Message to a Game Object. See Unity docs for SendMessage.")]
public class SendMessage : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject that sends the message.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Where to send the message.\nSee Unity docs.")]
  public SendMessage.MessageType delivery;
  [HutongGames.PlayMaker.Tooltip("Send options.\nSee Unity docs.")]
  public SendMessageOptions options;
  [RequiredField]
  public FunctionCall functionCall;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.delivery = SendMessage.MessageType.SendMessage;
    this.options = SendMessageOptions.DontRequireReceiver;
    this.functionCall = (FunctionCall) null;
  }

  public override void OnEnter()
  {
    this.DoSendMessage();
    this.Finish();
  }

  private void DoSendMessage()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    object parameter = (object) null;
    switch (this.functionCall.ParameterType)
    {
      case "Array":
        parameter = (object) this.functionCall.ArrayParameter.Values;
        break;
      case "Color":
        parameter = (object) this.functionCall.ColorParameter.Value;
        break;
      case "Enum":
        parameter = (object) this.functionCall.EnumParameter.Value;
        break;
      case "GameObject":
        parameter = (object) this.functionCall.GameObjectParameter.Value;
        break;
      case "Material":
        parameter = (object) this.functionCall.MaterialParameter.Value;
        break;
      case "Object":
        parameter = (object) this.functionCall.ObjectParameter.Value;
        break;
      case "Quaternion":
        parameter = (object) this.functionCall.QuaternionParameter.Value;
        break;
      case "Rect":
        parameter = (object) this.functionCall.RectParamater.Value;
        break;
      case "Texture":
        parameter = (object) this.functionCall.TextureParameter.Value;
        break;
      case "Vector2":
        parameter = (object) this.functionCall.Vector2Parameter.Value;
        break;
      case "Vector3":
        parameter = (object) this.functionCall.Vector3Parameter.Value;
        break;
      case "bool":
        parameter = (object) this.functionCall.BoolParameter.Value;
        break;
      case "float":
        parameter = (object) this.functionCall.FloatParameter.Value;
        break;
      case "int":
        parameter = (object) this.functionCall.IntParameter.Value;
        break;
      case "string":
        parameter = (object) this.functionCall.StringParameter.Value;
        break;
    }
    switch (this.delivery)
    {
      case SendMessage.MessageType.SendMessage:
        ownerDefaultTarget.SendMessage(this.functionCall.FunctionName, parameter, this.options);
        break;
      case SendMessage.MessageType.SendMessageUpwards:
        ownerDefaultTarget.SendMessageUpwards(this.functionCall.FunctionName, parameter, this.options);
        break;
      case SendMessage.MessageType.BroadcastMessage:
        ownerDefaultTarget.BroadcastMessage(this.functionCall.FunctionName, parameter, this.options);
        break;
    }
  }

  public enum MessageType
  {
    SendMessage,
    SendMessageUpwards,
    BroadcastMessage,
  }
}
