// Decompiled with JetBrains decompiler
// Type: GameCameraTextureDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class GameCameraTextureDisplay : MonoBehaviour
{
  public static GameCameraTextureDisplay Instance;
  private RenderTexture texture;
  public RawImage image;
  public Image altImage;

  private void Awake() => GameCameraTextureDisplay.Instance = this;

  private void LateUpdate()
  {
    if (!(bool) (Object) this.image)
      return;
    if ((bool) (Object) GameManager.instance && GameManager.instance.sceneName != "Menu_Title")
    {
      this.image.texture = (Texture) this.texture;
      if ((Object) this.image.texture == (Object) null)
        this.image.enabled = false;
      else
        this.image.enabled = true;
    }
    else
      this.image.enabled = false;
    if (!(bool) (Object) this.altImage)
      return;
    this.altImage.enabled = !this.image.enabled;
  }

  public void UpdateDisplay(RenderTexture source, Material material)
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    if ((Object) this.texture == (Object) null)
      this.texture = new RenderTexture(source.width, source.height, source.depth);
    Graphics.Blit((Texture) source, GameCameraTextureDisplay.Instance.texture, material);
  }
}
