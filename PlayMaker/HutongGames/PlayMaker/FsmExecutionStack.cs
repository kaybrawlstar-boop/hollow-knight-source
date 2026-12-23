// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.FsmExecutionStack
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker;

public static class FsmExecutionStack
{
  private static readonly Stack<Fsm> fsmExecutionStack = new Stack<Fsm>(256 /*0x0100*/);

  public static Fsm ExecutingFsm
  {
    get
    {
      return FsmExecutionStack.fsmExecutionStack.Count <= 0 ? (Fsm) null : FsmExecutionStack.fsmExecutionStack.Peek();
    }
  }

  public static FsmState ExecutingState
  {
    get
    {
      return FsmExecutionStack.ExecutingFsm == null ? (FsmState) null : FsmExecutionStack.ExecutingFsm.ActiveState;
    }
  }

  public static string ExecutingStateName
  {
    get
    {
      return FsmExecutionStack.ExecutingFsm == null ? "[none]" : FsmExecutionStack.ExecutingFsm.ActiveStateName;
    }
  }

  public static FsmStateAction ExecutingAction
  {
    get
    {
      return FsmExecutionStack.ExecutingState == null ? (FsmStateAction) null : FsmExecutionStack.ExecutingState.ActiveAction;
    }
  }

  public static int StackCount => FsmExecutionStack.fsmExecutionStack.Count;

  public static int MaxStackCount { get; private set; }

  public static void PushFsm(Fsm executingFsm)
  {
    FsmExecutionStack.fsmExecutionStack.Push(executingFsm);
    if (FsmExecutionStack.fsmExecutionStack.Count <= FsmExecutionStack.MaxStackCount)
      return;
    FsmExecutionStack.MaxStackCount = FsmExecutionStack.fsmExecutionStack.Count;
  }

  public static void PopFsm() => FsmExecutionStack.fsmExecutionStack.Pop();

  public static string GetDebugString()
  {
    return $"{$"\nExecutingFsm: {(object) FsmExecutionStack.ExecutingFsm}"}\nExecutingState: {FsmExecutionStack.ExecutingStateName}";
  }
}
