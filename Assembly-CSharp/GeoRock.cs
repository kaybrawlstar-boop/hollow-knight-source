// Decompiled with JetBrains decompiler
// Type: GeoRock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
public class GeoRock : MonoBehaviour
{
  [SerializeField]
  public GeoRockData geoRockData;
  private GameManager gm;

  private void OnEnable()
  {
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(this.LevelActivated);
    this.gm = GameManager.instance;
    this.gm.SavePersistentObjects += new GameManager.SavePersistentState(this.SaveState);
  }

  private void OnDisable()
  {
    UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= new UnityAction<Scene, Scene>(this.LevelActivated);
    if (!((Object) this.gm != (Object) null))
      return;
    this.gm.SavePersistentObjects -= new GameManager.SavePersistentState(this.SaveState);
  }

  private void Start() => this.SetMyID();

  private void LevelActivated(Scene sceneFrom, Scene sceneTo)
  {
    this.SetMyID();
    GeoRockData myState = SceneData.instance.FindMyState(this.geoRockData);
    if (myState != null)
    {
      this.geoRockData.hitsLeft = myState.hitsLeft;
      this.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmInt("Hits").Value = myState.hitsLeft;
    }
    else
      this.UpdateHitsLeftFromFSM();
  }

  private void SaveState()
  {
    this.SetMyID();
    this.UpdateHitsLeftFromFSM();
    SceneData.instance.SaveMyState(this.geoRockData);
  }

  private void SetMyID()
  {
    if (string.IsNullOrEmpty(this.geoRockData.id))
      this.geoRockData.id = this.name;
    if (!string.IsNullOrEmpty(this.geoRockData.sceneName))
      return;
    this.geoRockData.sceneName = GameManager.GetBaseSceneName(this.gameObject.scene.name);
  }

  private void UpdateHitsLeftFromFSM()
  {
    this.geoRockData.hitsLeft = this.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmInt("Hits").Value;
  }
}
