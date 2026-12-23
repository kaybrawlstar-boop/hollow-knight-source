// Decompiled with JetBrains decompiler
// Type: InControl.BindingListenOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace InControl;

public class BindingListenOptions
{
  public bool IncludeControllers = true;
  public bool IncludeUnknownControllers;
  public bool IncludeNonStandardControls = true;
  public bool IncludeMouseButtons;
  public bool IncludeMouseScrollWheel;
  public bool IncludeKeys = true;
  public bool IncludeModifiersAsFirstClassKeys;
  public uint MaxAllowedBindings;
  public uint MaxAllowedBindingsPerType;
  public bool AllowDuplicateBindingsPerSet;
  public bool UnsetDuplicateBindingsOnSet;
  public bool RejectRedundantBindings;
  public BindingSource ReplaceBinding;
  public Func<PlayerAction, BindingSource, bool> OnBindingFound;
  public Action<PlayerAction, BindingSource> OnBindingAdded;
  public Action<PlayerAction, BindingSource, BindingSourceRejectionType> OnBindingRejected;
  public Action<PlayerAction> OnBindingEnded;

  public bool CallOnBindingFound(PlayerAction playerAction, BindingSource bindingSource)
  {
    return this.OnBindingFound == null || this.OnBindingFound(playerAction, bindingSource);
  }

  public void CallOnBindingAdded(PlayerAction playerAction, BindingSource bindingSource)
  {
    if (this.OnBindingAdded == null)
      return;
    this.OnBindingAdded(playerAction, bindingSource);
  }

  public void CallOnBindingRejected(
    PlayerAction playerAction,
    BindingSource bindingSource,
    BindingSourceRejectionType bindingSourceRejectionType)
  {
    if (this.OnBindingRejected == null)
      return;
    this.OnBindingRejected(playerAction, bindingSource, bindingSourceRejectionType);
  }

  public void CallOnBindingEnded(PlayerAction playerAction)
  {
    if (this.OnBindingEnded == null)
      return;
    this.OnBindingEnded(playerAction);
  }
}
