// Decompiled with JetBrains decompiler
// Type: ContentPackDetailsUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

#nullable disable
public class ContentPackDetailsUI : MonoBehaviour
{
  public static ContentPackDetailsUI Instance;
  public ContentPackDetailsUI.ContentPackDetails[] details;
  [Space]
  public Image posterImage;
  public UnityEngine.UI.Text titleText;
  public UnityEngine.UI.Text descriptionText;
  public SoftMaskScript softMask;
  public ScrollRect scrollRect;
  public string languageSheet = "CP3";
  public int beforeSpaces = 1;
  public int afterSpaces = 3;
  private int oldMenuStyleIndex;
  private int packDetailsIndex;

  private void Awake() => ContentPackDetailsUI.Instance = this;

  public void ShowPackDetails(int index)
  {
    this.packDetailsIndex = index;
    if (!(bool) (UnityEngine.Object) MenuStyles.Instance)
      return;
    this.oldMenuStyleIndex = MenuStyles.Instance.CurrentStyle;
    MenuStyles.Instance.SetStyle(this.details[this.packDetailsIndex].menuStyleIndex, true, false);
  }

  private void OnEnable() => this.StartCoroutine((IEnumerator) this.UpdateDelayed());

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.descriptionText)
      return;
    this.descriptionText.text = "";
  }

  private IEnumerator UpdateDelayed()
  {
    if (this.packDetailsIndex >= 0 && this.packDetailsIndex < this.details.Length)
    {
      ContentPackDetailsUI.ContentPackDetails detail = this.details[this.packDetailsIndex];
      if ((bool) (UnityEngine.Object) this.posterImage)
        this.posterImage.sprite = detail.posterSprite;
      if ((bool) (UnityEngine.Object) this.titleText)
        this.titleText.text = Language.Language.Get(detail.titleText, this.languageSheet);
      if ((bool) (UnityEngine.Object) this.scrollRect)
        this.scrollRect.verticalNormalizedPosition = 1f;
      if ((bool) (UnityEngine.Object) this.descriptionText)
      {
        this.descriptionText.text = Language.Language.Get(detail.descriptionText, this.languageSheet).Replace("<br>", "\n");
        StringBuilder sb = new StringBuilder();
        sb.Append('\n', this.beforeSpaces);
        sb.Append(this.descriptionText.text);
        this.descriptionText.text = sb.ToString();
        while (!this.descriptionText.gameObject.activeInHierarchy)
          yield return (object) null;
        yield return (object) null;
        bool flag = (double) LayoutUtility.GetPreferredHeight(this.descriptionText.rectTransform) > (double) this.scrollRect.viewport.rect.height;
        if (flag)
          sb.Append('\n', this.afterSpaces);
        if ((bool) (UnityEngine.Object) this.softMask)
          this.softMask.HardBlend = !flag;
        this.descriptionText.text = sb.ToString();
        sb = (StringBuilder) null;
      }
    }
    else
      Debug.LogError((object) ("Content Pack Details do not exist for index " + this.packDetailsIndex.ToString()));
  }

  public void UndoMenuStyle()
  {
    if (!(bool) (UnityEngine.Object) MenuStyles.Instance)
      return;
    MenuStyles.Instance.SetStyle(this.oldMenuStyleIndex, true);
  }

  [Serializable]
  public class ContentPackDetails
  {
    public Sprite posterSprite;
    public string titleText;
    [Multiline]
    public string descriptionText;
    public int menuStyleIndex;
  }
}
