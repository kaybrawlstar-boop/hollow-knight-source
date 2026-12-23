// Decompiled with JetBrains decompiler
// Type: DesktopOnlineSubsystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public abstract class DesktopOnlineSubsystem : IDisposable
{
  public virtual void Dispose()
  {
  }

  public virtual void Update()
  {
  }

  public abstract bool? IsAchievementUnlocked(string achievementId);

  public abstract void PushAchievementUnlock(string achievementId);

  public abstract void ResetAchievements();

  public abstract bool AreAchievementsFetched { get; }

  public virtual bool HasNativeAchievementsDialog => false;

  public virtual bool HandlesGameSaves => false;

  public virtual bool WillPreloadSaveFiles => true;

  public virtual void IsSaveSlotInUse(int slotIndex, Action<bool> callback)
  {
  }

  public virtual void ReadSaveSlot(int slotIndex, Action<byte[]> callback)
  {
  }

  public virtual void WriteSaveSlot(int slotIndex, byte[] bytes, Action<bool> callback)
  {
  }

  public virtual void ClearSaveSlot(int slotIndex, Action<bool> callback)
  {
  }

  public virtual Platform.EngagementRequirements EngagementRequirement
  {
    get => Platform.EngagementRequirements.Invisible;
  }

  public virtual Platform.EngagementStates EngagementState => Platform.EngagementStates.Engaged;

  public virtual string EngagedDisplayName => (string) null;

  public virtual Texture2D EngagedDisplayImage => (Texture2D) null;
}
