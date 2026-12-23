// Decompiled with JetBrains decompiler
// Type: MakeSkippable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MakeSkippable : MonoBehaviour
{
  public float unlockAfterSec;
  private CinematicPlayer cinematicPlayer;
  private CutsceneHelper cutsceneHelper;
  private MakeSkippable.SkipType skipType;

  private void Awake()
  {
    this.cinematicPlayer = this.GetComponent<CinematicPlayer>();
    this.cutsceneHelper = this.GetComponent<CutsceneHelper>();
    if ((Object) this.cinematicPlayer != (Object) null)
      this.skipType = MakeSkippable.SkipType.Cinematic;
    else if ((Object) this.cutsceneHelper != (Object) null)
    {
      this.skipType = MakeSkippable.SkipType.Cutscene;
    }
    else
    {
      this.skipType = MakeSkippable.SkipType.Inactive;
      Debug.LogError((object) "MakeSkippable requires a Cinematic Player or Cutscene Helper component.");
    }
  }

  private void Start()
  {
    if (this.skipType == MakeSkippable.SkipType.Inactive)
      return;
    if ((double) this.unlockAfterSec <= 0.0)
      this.UnlockSkip();
    else
      this.Invoke("UnlockSkip", this.unlockAfterSec);
  }

  private void UnlockSkip()
  {
    if (this.skipType == MakeSkippable.SkipType.Cinematic)
    {
      if ((Object) this.cinematicPlayer != (Object) null)
        this.cinematicPlayer.UnlockSkip();
      else
        Debug.LogError((object) "MakeSkippable - Cinematic Player is null");
    }
    else
    {
      if (this.skipType != MakeSkippable.SkipType.Cutscene)
        return;
      if ((Object) this.cutsceneHelper != (Object) null)
        this.cutsceneHelper.UnlockSkip();
      else
        Debug.LogError((object) "MakeSkippable - Cutscene Helper is null");
    }
  }

  private enum SkipType
  {
    Inactive,
    Cinematic,
    Cutscene,
  }
}
