// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.IFsmCollider2DStateAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public interface IFsmCollider2DStateAction
{
  void DoCollisionEnter2D(Collision2D collisionInfo);

  void DoCollisionExit2D(Collision2D collisionInfo);

  void DoCollisionStay2D(Collision2D collisionInfo);
}
