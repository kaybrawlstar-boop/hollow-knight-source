// Decompiled with JetBrains decompiler
// Type: TriggerEnterSendMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class TriggerEnterSendMessage : MonoBehaviour
{
  public string message = "Acid";
  public SendMessageOptions options = SendMessageOptions.DontRequireReceiver;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    Debug.Log((object) "Acid trigger entered");
    collision.gameObject.SendMessage(this.message, this.options);
  }
}
