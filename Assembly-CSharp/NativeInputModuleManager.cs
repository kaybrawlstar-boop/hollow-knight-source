// Decompiled with JetBrains decompiler
// Type: NativeInputModuleManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
public class NativeInputModuleManager : MonoBehaviour
{
  private static NativeInputModuleManager _instance;
  private static bool _isUsedAtStart;
  private static bool _isUsed;

  public static bool IsUsed
  {
    get => NativeInputModuleManager._isUsed;
    set => NativeInputModuleManager.ChangeIsUsed(value);
  }

  public static bool IsRestartRequired
  {
    get => NativeInputModuleManager._isUsedAtStart != NativeInputModuleManager._isUsed;
  }

  private void Awake()
  {
    if ((Object) NativeInputModuleManager._instance != (Object) null)
      Object.Destroy((Object) this);
    else
      NativeInputModuleManager._instance = this;
  }

  private void OnDestroy()
  {
    if (!((Object) NativeInputModuleManager._instance == (Object) this))
      return;
    NativeInputModuleManager._instance = (NativeInputModuleManager) null;
  }

  protected void OnEnable()
  {
    if ((Object) NativeInputModuleManager._instance != (Object) this)
      return;
    NativeInputModuleManager._isUsedAtStart = Platform.Current.SharedData.GetInt("NativeInput", 1) > 0;
    InControlManager component = this.GetComponent<InControlManager>();
    if ((Object) component == (Object) null)
      Debug.LogError((object) "Unable to find input manager.");
    else if (InputManager.IsSetup)
    {
      Debug.LogError((object) "Too late to enable native input module.");
    }
    else
    {
      component.enableXInput = NativeInputModuleManager._isUsedAtStart;
      component.enableNativeInput = NativeInputModuleManager._isUsedAtStart;
      component.nativeInputEnableXInput = NativeInputModuleManager._isUsedAtStart;
      NativeInputModuleManager._isUsed = NativeInputModuleManager._isUsedAtStart;
    }
  }

  private static void ChangeIsUsed(bool willUse)
  {
    if (NativeInputModuleManager._isUsed == willUse)
      return;
    NativeInputModuleManager._isUsed = willUse;
    Platform.Current.SharedData.SetInt("NativeInput", NativeInputModuleManager._isUsed ? 1 : 0);
  }
}
