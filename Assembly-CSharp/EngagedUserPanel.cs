// Decompiled with JetBrains decompiler
// Type: EngagedUserPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class EngagedUserPanel : MonoBehaviour
{
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Text displayNameText;
  [SerializeField]
  private RawImage displayImageImage;

  protected void Awake()
  {
    Platform.Current.EngagedDisplayInfoChanged += new Platform.OnEngagedDisplayInfoChanged(this.UpdateContent);
  }

  protected void OnDestroy()
  {
    Platform.Current.EngagedDisplayInfoChanged -= new Platform.OnEngagedDisplayInfoChanged(this.UpdateContent);
  }

  protected void Start()
  {
    this.UpdateContent();
    this.enabled = false;
  }

  private void UpdateContent()
  {
    if (Platform.Current.EngagementRequirement == Platform.EngagementRequirements.Invisible)
    {
      this.canvasGroup.alpha = 0.0f;
      this.displayNameText.enabled = false;
      this.displayImageImage.enabled = false;
    }
    else
    {
      this.canvasGroup.alpha = 1f;
      this.displayNameText.enabled = true;
      this.displayNameText.text = Platform.Current.EngagedDisplayName ?? "";
      Texture2D engagedDisplayImage = Platform.Current.EngagedDisplayImage;
      this.displayImageImage.enabled = (Object) engagedDisplayImage != (Object) null;
      this.displayImageImage.texture = (Texture) engagedDisplayImage;
    }
  }
}
