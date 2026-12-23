// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ControllerProfileButtons
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace UnityEngine.UI;

public class ControllerProfileButtons : MonoBehaviour
{
  public Image profileHighlight1;
  public Image profileHighlight2;
  public Image profileHighlight3;
  public Image profileHighlight4;

  public void SelectItem(int num)
  {
    switch (num)
    {
      case 1:
        this.profileHighlight1.gameObject.SetActive(true);
        this.profileHighlight2.gameObject.SetActive(false);
        this.profileHighlight3.gameObject.SetActive(false);
        this.profileHighlight4.gameObject.SetActive(false);
        break;
      case 2:
        this.profileHighlight1.gameObject.SetActive(false);
        this.profileHighlight2.gameObject.SetActive(true);
        this.profileHighlight3.gameObject.SetActive(false);
        this.profileHighlight4.gameObject.SetActive(false);
        break;
      case 3:
        this.profileHighlight1.gameObject.SetActive(false);
        this.profileHighlight2.gameObject.SetActive(false);
        this.profileHighlight3.gameObject.SetActive(true);
        this.profileHighlight4.gameObject.SetActive(false);
        break;
      case 4:
        this.profileHighlight1.gameObject.SetActive(false);
        this.profileHighlight2.gameObject.SetActive(false);
        this.profileHighlight3.gameObject.SetActive(false);
        this.profileHighlight4.gameObject.SetActive(true);
        break;
      default:
        Debug.LogError((object) "Invalid profile button ID");
        break;
    }
  }
}
