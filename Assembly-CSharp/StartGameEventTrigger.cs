// Decompiled with JetBrains decompiler
// Type: StartGameEventTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine.EventSystems;

#nullable disable
public class StartGameEventTrigger : 
  MenuButtonListCondition,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerClickHandler
{
  public bool permaDeath;
  public bool bossRush;

  public void OnSubmit(BaseEventData eventData)
  {
    UIManager.instance.StartNewGame(this.permaDeath, this.bossRush);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public override bool IsFulfilled()
  {
    bool flag = true;
    if (this.permaDeath && GameManager.instance.GetStatusRecordInt("RecPermadeathMode") == 0)
      flag = false;
    if (this.bossRush && GameManager.instance.GetStatusRecordInt("RecBossRushMode") == 0)
      flag = false;
    return flag;
  }
}
