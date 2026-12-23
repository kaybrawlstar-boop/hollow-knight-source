// Decompiled with JetBrains decompiler
// Type: BossStatueLoadManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BossStatueLoadManager : MonoBehaviour
{
  private static BossScene currentBossScene;
  private static BossScene previousBossScene;
  private static int activeCount;

  public static bool ShouldUnload
  {
    get
    {
      return !((Object) BossStatueLoadManager.currentBossScene == (Object) null) && !((Object) BossStatueLoadManager.previousBossScene == (Object) null) && BossStatueLoadManager.activeCount > 0 && (Object) BossStatueLoadManager.currentBossScene != (Object) BossStatueLoadManager.previousBossScene;
    }
  }

  private void OnEnable()
  {
    ++BossStatueLoadManager.activeCount;
    TransitionPoint component = this.GetComponent<TransitionPoint>();
    if (!(bool) (Object) component)
      return;
    component.OnBeforeTransition += new TransitionPoint.BeforeTransitionEvent(BossStatueLoadManager.Clear);
  }

  private void OnDisable()
  {
    TransitionPoint component = this.GetComponent<TransitionPoint>();
    if ((bool) (Object) component)
      component.OnBeforeTransition -= new TransitionPoint.BeforeTransitionEvent(BossStatueLoadManager.Clear);
    --BossStatueLoadManager.activeCount;
  }

  public static void Clear()
  {
    BossStatueLoadManager.currentBossScene = (BossScene) null;
    BossStatueLoadManager.previousBossScene = (BossScene) null;
  }

  public static void RecordBossScene(BossScene bossScene)
  {
    BossStatueLoadManager.previousBossScene = BossStatueLoadManager.currentBossScene;
    BossStatueLoadManager.currentBossScene = bossScene;
    Debug.Log((object) $"Recorded statue boss scene. Current: {((bool) (Object) BossStatueLoadManager.currentBossScene ? (object) BossStatueLoadManager.currentBossScene.name : (object) "null")}, Previous: {((bool) (Object) BossStatueLoadManager.previousBossScene ? (object) BossStatueLoadManager.previousBossScene.name : (object) "null")}");
  }
}
