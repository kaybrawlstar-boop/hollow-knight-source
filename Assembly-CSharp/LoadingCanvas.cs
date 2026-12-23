// Decompiled with JetBrains decompiler
// Type: LoadingCanvas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class LoadingCanvas : MonoBehaviour
{
  [SerializeField]
  [ArrayForEnum(typeof (GameManager.SceneLoadVisualizations))]
  private GameObject[] visualizationContainers;
  private bool isLoading;
  private GameManager.SceneLoadVisualizations loadingVisualization;
  [SerializeField]
  private LoadingSpinner defaultLoadingSpinner;
  [SerializeField]
  private float continueFromSaveDelayAdjustment;

  protected void Start()
  {
    for (int index = 0; index < this.visualizationContainers.Length; ++index)
    {
      GameObject visualizationContainer = this.visualizationContainers[index];
      if (!((Object) visualizationContainer == (Object) null))
        visualizationContainer.SetActive(false);
    }
  }

  protected void Update()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((Object) unsafeInstance != (Object) null) || this.isLoading == unsafeInstance.IsLoadingSceneTransition)
      return;
    this.isLoading = unsafeInstance.IsLoadingSceneTransition;
    if (!this.isLoading)
      return;
    this.defaultLoadingSpinner.DisplayDelayAdjustment = unsafeInstance.LoadVisualization == GameManager.SceneLoadVisualizations.ContinueFromSave ? this.continueFromSaveDelayAdjustment : 0.0f;
    GameObject gameObject = (GameObject) null;
    if (unsafeInstance.LoadVisualization >= GameManager.SceneLoadVisualizations.Default && unsafeInstance.LoadVisualization < (GameManager.SceneLoadVisualizations) this.visualizationContainers.Length)
      gameObject = this.visualizationContainers[(int) unsafeInstance.LoadVisualization];
    for (int index = 0; index < this.visualizationContainers.Length; ++index)
    {
      GameObject visualizationContainer = this.visualizationContainers[index];
      if (!((Object) visualizationContainer == (Object) null))
        visualizationContainer.SetActive((Object) visualizationContainer == (Object) gameObject);
    }
  }
}
