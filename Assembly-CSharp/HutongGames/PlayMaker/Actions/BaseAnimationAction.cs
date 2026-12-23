// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BaseAnimationAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class BaseAnimationAction : ComponentAction<Animation>
{
  public override void OnActionTargetInvoked(object targetObject)
  {
    AnimationClip clip = targetObject as AnimationClip;
    if ((Object) clip == (Object) null)
      return;
    Animation component = this.Owner.GetComponent<Animation>();
    if (!((Object) component != (Object) null))
      return;
    component.AddClip(clip, clip.name);
  }
}
