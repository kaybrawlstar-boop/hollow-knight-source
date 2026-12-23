// Decompiled with JetBrains decompiler
// Type: Roof
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class Roof : NonSlider
{
  private const string PlayerTag = "Player";
  private const string CancelSuperDashMethod = "CancelSuperDash";
  private const string CancelHeroJumpMethod = "CancelHeroJump";

  protected void OnCollisionEnter2D(Collision2D collision)
  {
    GameObject gameObject = collision.gameObject;
    if (!gameObject.CompareTag("Player"))
      return;
    gameObject.SendMessage("CancelSuperDash", SendMessageOptions.DontRequireReceiver);
    gameObject.SendMessage("CancelHeroJump", SendMessageOptions.DontRequireReceiver);
  }
}
