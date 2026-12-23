// Decompiled with JetBrains decompiler
// Type: CheatManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using InControl;
using System.Collections;
using UnityEngine;

#nullable disable
public class CheatManager : MonoBehaviour
{
  private static CheatManager instance;
  private bool wasEverOpened;
  private bool isOpen;
  private int selectedButtonIndex;
  private int lastSelectDelta;
  private float selectCooldown;
  private const float KeyRepeatInterval = 0.2f;
  private bool isQuickHealEnabled;
  private bool isRegenerating;
  private bool isInstaDeathEnabled;
  private bool isInstaKillEnabled;
  private int safetyCounter;
  private const int SafetyAmount = 10;
  private string transitionRobotStartScene;
  private float slowOpenLeftStickTimer;
  private float slowOpenRightStickTimer;

  public static bool IsCheatsEnabled
  {
    get
    {
      if (Application.platform != RuntimePlatform.Switch && Application.platform != RuntimePlatform.PS4 && Application.platform != RuntimePlatform.XboxOne && Application.platform != RuntimePlatform.WindowsEditor)
        return false;
      return Debug.isDebugBuild || CommandLineArguments.EnableDeveloperCheats;
    }
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  private static void Init()
  {
    if (!CheatManager.IsCheatsEnabled)
      return;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) new GameObject(nameof (CheatManager), (System.Type[]) new System.Type[1]
    {
      typeof (CheatManager)
    }));
    PerformanceHUD.Init();
  }

  public static bool IsInstaKillEnabled
  {
    get => (bool) (UnityEngine.Object) CheatManager.instance && CheatManager.instance.isInstaKillEnabled;
  }

  protected IEnumerator Start()
  {
    CheatManager.instance = this;
    while (true)
    {
      GameManager unsafeInstance;
      HeroController heroCtrl;
      do
      {
        do
        {
          do
          {
            yield return (object) new WaitForSeconds(4f);
          }
          while (!this.isRegenerating);
          unsafeInstance = GameManager.UnsafeInstance;
        }
        while (!((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null));
        heroCtrl = unsafeInstance.hero_ctrl;
      }
      while (!((UnityEngine.Object) heroCtrl != (UnityEngine.Object) null));
      heroCtrl.AddHealth(Mathf.Clamp(unsafeInstance.playerData.GetInt("maxHealth") - unsafeInstance.playerData.GetInt("health"), 0, 1));
      heroCtrl.AddMPCharge(Mathf.Clamp(unsafeInstance.playerData.GetInt("maxMP") - unsafeInstance.playerData.GetInt("MPCharge"), 0, 20));
    }
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) CheatManager.instance == (UnityEngine.Object) this))
      return;
    CheatManager.instance = (CheatManager) null;
  }

  protected void Update()
  {
    if (InputManager.ActiveDevice.LeftStickButton.IsPressed || Input.GetKey(KeyCode.Home))
      this.slowOpenLeftStickTimer += Time.unscaledDeltaTime;
    else
      this.slowOpenLeftStickTimer = 0.0f;
    if (InputManager.ActiveDevice.RightStickButton.IsPressed || Input.GetKey(KeyCode.End))
      this.slowOpenRightStickTimer += Time.unscaledDeltaTime;
    else
      this.slowOpenRightStickTimer = 0.0f;
    bool flag = (double) this.slowOpenLeftStickTimer > 5.0 && (double) this.slowOpenRightStickTimer > 5.0;
    if (this.wasEverOpened & (InputManager.ActiveDevice.LeftStickButton.WasPressed || Input.GetKeyDown(KeyCode.Home)) || !this.wasEverOpened & flag)
    {
      this.ToggleCheatMenu();
      if ((UnityEngine.Object) PerformanceHUD.Shared != (UnityEngine.Object) null)
        PerformanceHUD.Shared.enabled = true;
    }
    if (this.isQuickHealEnabled && (InputManager.ActiveDevice.RightStickButton.WasPressed || Input.GetKeyDown(KeyCode.End)))
      this.Restore();
    if (this.isInstaDeathEnabled && InputManager.ActiveDevice.RightStickButton.WasPressed)
      this.Kill();
    this.selectCooldown -= Time.unscaledDeltaTime;
    if (string.IsNullOrEmpty(this.transitionRobotStartScene))
      return;
    HeroController instance = HeroController.instance;
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((UnityEngine.Object) instance != (UnityEngine.Object) null) || !((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null) || instance.transitionState != HeroTransitionState.WAITING_TO_TRANSITION || (double) Time.timeScale <= (double) Mathf.Epsilon)
      return;
    if (unsafeInstance.sceneName == this.transitionRobotStartScene)
    {
      if (instance.cState.recoilingLeft)
        return;
      instance.RecoilLeft();
    }
    else
    {
      if (instance.cState.recoilingRight)
        return;
      instance.RecoilRight();
    }
  }

  private void ToggleCheatMenu()
  {
    this.isOpen = !this.isOpen;
    this.safetyCounter = 0;
    if (!this.isOpen)
      return;
    this.wasEverOpened = true;
  }

  protected void OnGUI()
  {
    if (!this.isOpen)
      return;
    int buttonIndex = 0;
    if (this.CheatButton(ref buttonIndex, "Resume"))
      this.isOpen = false;
    if (this.CheatButton(ref buttonIndex, "Restore HP/MP"))
    {
      this.Restore();
      this.isOpen = false;
    }
    if (this.CheatButton(ref buttonIndex, (this.isRegenerating ? "Disable" : "Enable") + " Regen"))
    {
      this.isRegenerating = !this.isRegenerating;
      this.isOpen = false;
    }
    if (this.CheatButton(ref buttonIndex, "Get Geo"))
      this.GetGeo(100);
    if ((UnityEngine.Object) PerformanceHUD.Shared != (UnityEngine.Object) null && this.CheatButton(ref buttonIndex, "Hide Performance HUD"))
    {
      PerformanceHUD.Shared.enabled = false;
      this.isOpen = false;
    }
    if (this.SafetyCheatButton(ref buttonIndex, "All Stags"))
      CheatManager.OpenStagStations();
    if (this.CheatButton(ref buttonIndex, (CheatManager.IsInstaKillEnabled ? "Disable" : "Enable") + " Insta Kill"))
      this.isInstaKillEnabled = !this.isInstaKillEnabled;
    PlayerData instance = PlayerData.instance;
    if (instance != null)
    {
      if (this.CheatButton(ref buttonIndex, (instance.GetBool("isInvincible") ? "Disable" : "Enable") + " Invincibility"))
        instance.SetBoolSwappedArgs(!instance.GetBool("isInvincible"), "isInvincible");
      if (this.CheatButton(ref buttonIndex, (instance.GetBool("invinciTest") ? "Disable" : "Enable") + " Test Invincibility"))
        instance.SetBoolSwappedArgs(!instance.GetBool("invinciTest"), "invinciTest");
      if (this.SafetyCheatButton(ref buttonIndex, "Fireball"))
      {
        if (!instance.GetBool("hasSpell"))
          instance.SetBoolSwappedArgs(true, "hasSpell");
        instance.SetIntSwappedArgs(Mathf.Min(instance.GetInt("fireballLevel") + 1, 2), "fireballLevel");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Quake"))
      {
        if (!instance.GetBool("hasSpell"))
          instance.SetBoolSwappedArgs(true, "hasSpell");
        instance.SetIntSwappedArgs(Mathf.Min(instance.GetInt("quakeLevel") + 1, 2), "quakeLevel");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Scream"))
      {
        if (!instance.GetBool("hasSpell"))
          instance.SetBoolSwappedArgs(true, "hasSpell");
        instance.SetIntSwappedArgs(Mathf.Min(instance.GetInt("screamLevel") + 1, 2), "screamLevel");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Double Jump"))
        instance.SetBoolSwappedArgs(true, "hasDoubleJump");
      if (this.SafetyCheatButton(ref buttonIndex, "All Charms"))
      {
        instance.SetBoolSwappedArgs(true, "hasCharm");
        instance.SetBoolSwappedArgs(true, "gotCharm_1");
        instance.SetBoolSwappedArgs(true, "gotCharm_2");
        instance.SetBoolSwappedArgs(true, "gotCharm_3");
        instance.SetBoolSwappedArgs(true, "gotCharm_4");
        instance.SetBoolSwappedArgs(true, "gotCharm_5");
        instance.SetBoolSwappedArgs(true, "gotCharm_6");
        instance.SetBoolSwappedArgs(true, "gotCharm_7");
        instance.SetBoolSwappedArgs(true, "gotCharm_8");
        instance.SetBoolSwappedArgs(true, "gotCharm_9");
        instance.SetBoolSwappedArgs(true, "gotCharm_10");
        instance.SetBoolSwappedArgs(true, "gotCharm_11");
        instance.SetBoolSwappedArgs(true, "gotCharm_12");
        instance.SetBoolSwappedArgs(true, "gotCharm_13");
        instance.SetBoolSwappedArgs(true, "gotCharm_14");
        instance.SetBoolSwappedArgs(true, "gotCharm_15");
        instance.SetBoolSwappedArgs(true, "gotCharm_16");
        instance.SetBoolSwappedArgs(true, "gotCharm_17");
        instance.SetBoolSwappedArgs(true, "gotCharm_18");
        instance.SetBoolSwappedArgs(true, "gotCharm_19");
        instance.SetBoolSwappedArgs(true, "gotCharm_20");
        instance.SetBoolSwappedArgs(true, "gotCharm_21");
        instance.SetBoolSwappedArgs(true, "gotCharm_22");
        instance.SetBoolSwappedArgs(true, "gotCharm_23");
        instance.SetBoolSwappedArgs(true, "gotCharm_24");
        instance.SetBoolSwappedArgs(true, "gotCharm_25");
        instance.SetBoolSwappedArgs(true, "gotCharm_26");
        instance.SetBoolSwappedArgs(true, "gotCharm_27");
        instance.SetBoolSwappedArgs(true, "gotCharm_28");
        instance.SetBoolSwappedArgs(true, "gotCharm_29");
        instance.SetBoolSwappedArgs(true, "gotCharm_30");
        instance.SetBoolSwappedArgs(true, "gotCharm_31");
        instance.SetBoolSwappedArgs(true, "gotCharm_32");
        instance.SetBoolSwappedArgs(true, "gotCharm_33");
        instance.SetBoolSwappedArgs(true, "gotCharm_34");
        instance.SetBoolSwappedArgs(true, "gotCharm_35");
        instance.SetBoolSwappedArgs(true, "gotCharm_36");
        instance.SetBoolSwappedArgs(true, "gotCharm_37");
        instance.SetBoolSwappedArgs(true, "gotCharm_38");
        instance.SetBoolSwappedArgs(true, "gotCharm_39");
        instance.SetBoolSwappedArgs(true, "gotCharm_40");
        instance.SetIntSwappedArgs(3, "royalCharmState");
        instance.SetIntSwappedArgs(10, "charmSlots");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Dream Orbs"))
      {
        PlayerData playerData = instance;
        playerData.SetIntSwappedArgs(playerData.GetInt("dreamOrbs") + 1000, "dreamOrbs");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Dreamnail"))
      {
        if (!instance.GetBool("hasDreamNail"))
          instance.SetBoolSwappedArgs(true, "hasDreamNail");
        else
          instance.SetBoolSwappedArgs(true, "dreamNailUpgraded");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "All Map"))
      {
        instance.SetBoolSwappedArgs(true, "hasMap");
        instance.SetBoolSwappedArgs(true, "mapDirtmouth");
        instance.SetBoolSwappedArgs(true, "mapCrossroads");
        instance.SetBoolSwappedArgs(true, "mapGreenpath");
        instance.SetBoolSwappedArgs(false, "mapFogCanyon");
        instance.SetBoolSwappedArgs(true, "mapRoyalGardens");
        instance.SetBoolSwappedArgs(false, "mapFungalWastes");
        instance.SetBoolSwappedArgs(true, "mapCity");
        instance.SetBoolSwappedArgs(false, "mapWaterways");
        instance.SetBoolSwappedArgs(true, "mapMines");
        instance.SetBoolSwappedArgs(true, "mapDeepnest");
        instance.SetBoolSwappedArgs(true, "mapCliffs");
        instance.SetBoolSwappedArgs(true, "mapOutskirts");
        instance.SetBoolSwappedArgs(true, "mapRestingGrounds");
        instance.SetBoolSwappedArgs(true, "mapAbyss");
        instance.SetBoolSwappedArgs(true, "openedMapperShop");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "All Key Items"))
      {
        if (instance.GetBool("hasDash"))
        {
          instance.SetBoolSwappedArgs(true, "hasShadowDash");
          instance.SetBoolSwappedArgs(true, "canShadowDash");
        }
        instance.SetBoolSwappedArgs(true, "hasDash");
        instance.SetBoolSwappedArgs(true, "canDash");
        instance.SetBoolSwappedArgs(true, "hasWalljump");
        instance.SetBoolSwappedArgs(true, "canWallJump");
        instance.SetBoolSwappedArgs(true, "hasSuperDash");
        instance.SetBoolSwappedArgs(true, "hasDreamNail");
        instance.SetBoolSwappedArgs(true, "dreamNailUpgraded");
        instance.SetBoolSwappedArgs(true, "hasLantern");
        instance.SetBoolSwappedArgs(true, "hasAcidArmour");
        instance.SetBoolSwappedArgs(true, "hasTramPass");
        instance.SetBoolSwappedArgs(true, "hasLoveKey");
        instance.SetBoolSwappedArgs(true, "hasWhiteKey");
        instance.SetBoolSwappedArgs(true, "hasSlykey");
        instance.SetBoolSwappedArgs(true, "hasKingsBrand");
        instance.SetIntSwappedArgs(5, "simpleKeys");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "All Nail Arts"))
      {
        instance.SetBoolSwappedArgs(true, "hasNailArt");
        instance.SetBoolSwappedArgs(true, "hasDashSlash");
        instance.SetBoolSwappedArgs(true, "hasCyclone");
        instance.SetBoolSwappedArgs(true, "hasUpwardSlash");
        instance.SetBoolSwappedArgs(true, "hasAllNailArts");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Get Pale Ores"))
      {
        PlayerData playerData = instance;
        playerData.SetIntSwappedArgs(playerData.GetInt("ore") + 1, "ore");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Unlock Colosseums"))
      {
        instance.SetBoolSwappedArgs(true, "colosseumBronzeOpened");
        instance.SetBoolSwappedArgs(true, "colosseumSilverOpened");
        instance.SetBoolSwappedArgs(true, "colosseumGoldOpened");
      }
      if (this.SafetyCheatButton(ref buttonIndex, "Unlock Steel Soul"))
      {
        Platform.Current.EncryptedSharedData.SetInt("PermaDeath_Unlock", 1);
        Platform.Current.EncryptedSharedData.Save();
      }
      if (this.SafetyCheatButton(ref buttonIndex, instance.GetInt("permadeathMode") == 0 ? "Enable Steel Soul" : "Disable Steel Soul"))
        instance.SetIntSwappedArgs(instance.GetInt("permadeathMode") == 0 ? 1 : 0, "permadeathMode");
    }
    if (this.CheatButton(ref buttonIndex, (PerformanceHUD.ShowVibrations ? "Hide" : "Show") + " Vibrations"))
      PerformanceHUD.ShowVibrations = !PerformanceHUD.ShowVibrations;
    if (this.CheatButton(ref buttonIndex, "Revert Global Pool"))
      ObjectPool.instance.RevertToStartState();
    if (this.CheatButton(ref buttonIndex, (this.isQuickHealEnabled ? "Disable" : "Enable") + " Quick Heal"))
      this.isQuickHealEnabled = !this.isQuickHealEnabled;
    if (this.CheatButton(ref buttonIndex, (this.isInstaDeathEnabled ? "Disable" : "Enable") + " Death Button"))
      this.isInstaDeathEnabled = !this.isInstaDeathEnabled;
    int num = 0;
    if ((bool) (OneAxisInputControl) InputManager.ActiveDevice.DPadUp || Input.GetKeyDown(KeyCode.UpArrow))
      --num;
    if ((bool) (OneAxisInputControl) InputManager.ActiveDevice.DPadDown || Input.GetKeyDown(KeyCode.DownArrow))
      ++num;
    if (num != 0 && (num != this.lastSelectDelta || (double) this.selectCooldown < (double) Mathf.Epsilon))
    {
      this.selectedButtonIndex = Mathf.Clamp((this.selectedButtonIndex + num + buttonIndex) % buttonIndex, 0, buttonIndex - 1);
      this.selectCooldown = 0.2f;
      this.lastSelectDelta = num;
      this.safetyCounter = 0;
    }
    if (Event.current.type != EventType.Repaint || !InputManager.ActiveDevice.Action2.WasPressed && !InputManager.ActiveDevice.Action3.WasPressed && !InputManager.ActiveDevice.Action4.WasPressed && (Event.current.type != EventType.KeyDown || Event.current.keyCode != KeyCode.Z))
      return;
    this.isOpen = false;
    this.safetyCounter = 0;
  }

  private static void OpenStagStations()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null))
      return;
    PlayerData playerData = unsafeInstance.playerData;
    playerData.SetBoolSwappedArgs(true, "openedTown");
    playerData.SetBoolSwappedArgs(true, "openedTownBuilding");
    playerData.SetBoolSwappedArgs(true, "openedCrossroads");
    playerData.SetBoolSwappedArgs(true, "openedGreenpath");
    playerData.SetBoolSwappedArgs(true, "openedRuins1");
    playerData.SetBoolSwappedArgs(true, "openedRuins2");
    playerData.SetBoolSwappedArgs(true, "openedFungalWastes");
    playerData.SetBoolSwappedArgs(true, "openedRoyalGardens");
    playerData.SetBoolSwappedArgs(true, "openedRestingGrounds");
    playerData.SetBoolSwappedArgs(true, "openedDeepnest");
    playerData.SetBoolSwappedArgs(true, "openedStagNest");
    playerData.SetBoolSwappedArgs(true, "openedHiddenStation");
    playerData.SetBoolSwappedArgs(true, "gladeDoorOpened");
    playerData.SetBoolSwappedArgs(true, "troupeInTown");
  }

  protected bool CheatButton(ref int buttonIndex, string content)
  {
    bool flag = this.selectedButtonIndex == buttonIndex;
    Rect position = new Rect(25f, (float) (25 + 22 * buttonIndex), 200f, 20f);
    GUI.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
    GUI.DrawTexture(position, (Texture) Texture2D.whiteTexture);
    GUI.color = flag ? Color.white : Color.grey;
    GUI.Label(position, (flag ? "> " : "") + content);
    ++buttonIndex;
    if (!flag)
      return false;
    if (Event.current.type == EventType.Repaint && InputManager.ActiveDevice.Action1.WasPressed)
      return true;
    return Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Z;
  }

  protected bool SafetyCheatButton(ref int buttonIndex, string content)
  {
    int safetyCounter = this.selectedButtonIndex == buttonIndex ? this.safetyCounter : 0;
    if (!this.CheatButton(ref buttonIndex, $"{content} [{safetyCounter.ToString()}/{10.ToString()}]"))
      return false;
    if (this.safetyCounter < 10)
      ++this.safetyCounter;
    return this.safetyCounter >= 10;
  }

  private void Restore()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null))
      return;
    HeroController heroCtrl = unsafeInstance.hero_ctrl;
    if (!((UnityEngine.Object) heroCtrl != (UnityEngine.Object) null))
      return;
    heroCtrl.AddHealth(unsafeInstance.playerData.GetInt("maxHealth") - unsafeInstance.playerData.GetInt("health"));
    heroCtrl.AddMPCharge(unsafeInstance.playerData.GetInt("maxMP") - unsafeInstance.playerData.GetInt("MPCharge"));
  }

  private void Kill()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null))
      return;
    HeroController heroCtrl = unsafeInstance.hero_ctrl;
    if (!((UnityEngine.Object) heroCtrl != (UnityEngine.Object) null))
      return;
    PlayerData.instance.SetBoolSwappedArgs(false, "isInvincible");
    heroCtrl.TakeDamage((GameObject) null, CollisionSide.other, 9999, 0);
  }

  private void GetGeo(int amount)
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if (!((UnityEngine.Object) unsafeInstance != (UnityEngine.Object) null))
      return;
    unsafeInstance.playerData.AddGeo(amount);
  }
}
