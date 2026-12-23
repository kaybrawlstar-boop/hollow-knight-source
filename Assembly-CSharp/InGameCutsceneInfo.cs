// Decompiled with JetBrains decompiler
// Type: InGameCutsceneInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InGameCutsceneInfo : MonoBehaviour
{
  private static InGameCutsceneInfo instance;
  [SerializeField]
  private Vector2 cameraPosition;

  public static bool IsInCutscene => (Object) InGameCutsceneInfo.instance != (Object) null;

  public static Vector2 CameraPosition
  {
    get
    {
      return !((Object) InGameCutsceneInfo.instance != (Object) null) ? Vector2.zero : InGameCutsceneInfo.instance.cameraPosition;
    }
  }

  private void Awake() => InGameCutsceneInfo.instance = this;

  private void OnDestroy()
  {
    if (!((Object) InGameCutsceneInfo.instance == (Object) this))
      return;
    InGameCutsceneInfo.instance = (InGameCutsceneInfo) null;
  }
}
