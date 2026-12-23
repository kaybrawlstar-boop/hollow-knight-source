// Decompiled with JetBrains decompiler
// Type: QuitToMenu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
public class QuitToMenu : MonoBehaviour
{
  protected IEnumerator Start()
  {
    yield return (object) null;
    UIManager instance1 = UIManager.instance;
    if ((UnityEngine.Object) instance1 != (UnityEngine.Object) null)
    {
      UIManager.instance.AudioGoToGameplay(0.0f);
      UnityEngine.Object.Destroy((UnityEngine.Object) instance1.gameObject);
    }
    HeroController instance2 = HeroController.instance;
    if ((UnityEngine.Object) instance2 != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) instance2.gameObject);
    GameCameras instance3 = GameCameras.instance;
    if ((UnityEngine.Object) instance3 != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) instance3.gameObject);
    GameManager instance4 = GameManager.instance;
    if ((UnityEngine.Object) instance4 != (UnityEngine.Object) null)
    {
      try
      {
        ObjectPool.RecycleAll();
      }
      catch (Exception ex)
      {
        Debug.LogErrorFormat("Error while recycling all as part of quit, attempting to continue regardless.");
        Debug.LogException((Exception) ex);
      }
      instance4.playerData.Reset();
      instance4.sceneData.Reset();
      UnityEngine.Object.Destroy((UnityEngine.Object) instance4.gameObject);
    }
    TimeController.GenericTimeScale = 1f;
    BossSequenceController.Reset();
    BossStatueLoadManager.Clear();
    yield return (object) null;
    GCManager.Collect();
    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Menu_Title", LoadSceneMode.Single);
  }
}
