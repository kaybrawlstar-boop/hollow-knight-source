// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.IFsmStateAction
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker;

public interface IFsmStateAction
{
  bool Enabled { get; set; }

  void Init(FsmState state);

  void Reset();

  void OnEnter();

  void OnUpdate();

  void OnGUI();

  void OnFixedUpdate();

  void OnLateUpdate();

  void OnExit();

  bool Event(FsmEvent fsmEvent);

  void DoControllerColliderHit(ControllerColliderHit collider);

  void DoCollisionEnter(Collision collisionInfo);

  void DoCollisionStay(Collision collisionInfo);

  void DoCollisionExit(Collision collisionInfo);

  void DoTriggerEnter(Collider other);

  void DoTriggerStay(Collider other);

  void DoTriggerExit(Collider other);

  void Log(string text);

  void LogWarning(string text);

  void LogError(string text);

  string ErrorCheck();
}
