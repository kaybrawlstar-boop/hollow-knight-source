// Decompiled with JetBrains decompiler
// Type: Microsoft.Xbox.XboxSdk
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;
using XGamingRuntime;

#nullable disable
namespace Microsoft.Xbox;

public class XboxSdk : MonoBehaviour
{
  [Header("You can find the value of the scid in your MicrosoftGame.config")]
  public string scid;
  public Text gamertagLabel;
  public bool signInOnStart = true;
  private static XboxSdk _xboxHelpers;
  private static bool _initialized;
  private XUserHandle _userHandle;
  private XblContextHandle _xblContextHandle;
  private XGameSaveProviderHandle _gameSaveProviderHandle;
  private XGameSaveContainerHandle _gameSaveContainerHandle;
  private const string _GAME_SAVE_CONTAINER_NAME = "x_game_save_default_container";
  private const string _GAME_SAVE_BLOB_NAME = "x_game_save_default_blob";

  public static XboxSdk Helpers
  {
    get
    {
      if ((Object) XboxSdk._xboxHelpers == (Object) null)
      {
        XboxSdk[] objectsOfType = Object.FindObjectsOfType<XboxSdk>();
        if (objectsOfType.Length != 0)
        {
          XboxSdk._xboxHelpers = objectsOfType[0];
          XboxSdk._xboxHelpers._Initialize();
        }
        else
          XboxSdk._LogError("Error: Could not find Xbox prefab. Make sure you have added the Xbox prefab to your scene.");
      }
      return XboxSdk._xboxHelpers;
    }
  }

  public event XboxSdk.OnGameSaveLoadedHandler OnGameSaveLoaded;

  public event XboxSdk.OnErrorHandler OnError;

  private void Start() => this._Initialize();

  private void _Initialize()
  {
    if (XboxSdk._initialized)
      return;
    XboxSdk._initialized = true;
    Object.DontDestroyOnLoad((Object) this.gameObject);
    if (!XboxSdk.Succeeded(SDK.XGameRuntimeInitialize(), "Initialize baming runtime") || !this.signInOnStart)
      return;
    this.SignIn();
  }

  public void SignIn() => this.SignInImpl();

  public void Save(byte[] data) => this.SaveImpl(data);

  public void LoadSaveData() => this.LoadSaveDataImpl();

  public void UnlockAchievement(string achievementId) => this.UnlockAchievementImpl(achievementId);

  private void SignInImpl()
  {
    SDK.XUserAddAsync(XUserAddOptions.AddDefaultUserAllowingUI, new XUserAddCompleted(this.AddUserComplete));
  }

  private void AddUserComplete(int hresult, XUserHandle userHandle)
  {
    if (!XboxSdk.Succeeded(hresult, "Sign in."))
      return;
    this._userHandle = userHandle;
    this.CompletePostSignInInitialization();
  }

  private void CompletePostSignInInitialization()
  {
    string gamertag = string.Empty;
    if ((Object) this.gamertagLabel != (Object) null && XboxSdk.Succeeded(SDK.XUserGetGamertag(this._userHandle, XUserGamertagComponent.UniqueModern, out gamertag), "Get gamertag."))
      this.gamertagLabel.text = gamertag;
    XboxSdk.Succeeded(SDK.XBL.XblInitialize(this.scid), "Initialize Xbox Live");
    XboxSdk.Succeeded(SDK.XBL.XblContextCreateHandle(this._userHandle, out this._xblContextHandle), "Create Xbox Live context");
    this.InitializeGameSaves();
  }

  private void InitializeGameSaves()
  {
    SDK.XGameSaveInitializeProviderAsync(this._userHandle, "", false, new XGameSaveInitializeProviderCompleted(this.XGameSaveInitializeCompleted));
  }

  private void XGameSaveInitializeCompleted(
    int hresult,
    XGameSaveProviderHandle gameSaveProviderHandle)
  {
    if (!XboxSdk.Succeeded(hresult, "Initialize game save provider"))
      return;
    this._gameSaveProviderHandle = gameSaveProviderHandle;
    XboxSdk.Succeeded(SDK.XGameSaveCreateContainer(this._gameSaveProviderHandle, "x_game_save_default_container", out this._gameSaveContainerHandle), "Create container");
  }

  private void SaveImpl(byte[] data)
  {
    XGameSaveUpdateHandle updateHandle;
    if (!XboxSdk.Succeeded(SDK.XGameSaveCreateUpdate(this._gameSaveContainerHandle, "x_game_save_default_container", out updateHandle), "Update container") || !XboxSdk.Succeeded(SDK.XGameSaveSubmitBlobWrite(updateHandle, "x_game_save_default_blob", data), "Submit blob write"))
      return;
    SDK.XGameSaveSubmitUpdateAsync(updateHandle, new XGameSaveSubmitUpdateCompleted(this.GameSaveSubmitUpdateCompleted));
  }

  private void GameSaveSubmitUpdateCompleted(int hresult)
  {
    XboxSdk.Succeeded(hresult, "Game save submit update complete");
  }

  private void LoadSaveDataImpl()
  {
    SDK.XGameSaveReadBlobDataAsync(this._gameSaveContainerHandle, new string[1]
    {
      "x_game_save_default_blob"
    }, new XGameSaveReadBlobDataCompleted(this.GameSaveReadBlobDataCompleted));
  }

  private void GameSaveReadBlobDataCompleted(int hresult, XGameSaveBlob[] blobs)
  {
    if (!XboxSdk.Succeeded(hresult, "Read Blob"))
      return;
    byte[] data = (byte[]) null;
    XGameSaveBlob[] xgameSaveBlobArray = blobs;
    int index = 0;
    if (index < xgameSaveBlobArray.Length)
      data = xgameSaveBlobArray[index].Data;
    if (XboxSdk.Helpers.OnGameSaveLoaded == null)
      return;
    XboxSdk.Helpers.OnGameSaveLoaded((object) XboxSdk.Helpers, new GameSaveLoadedArgs(data));
  }

  private void UnlockAchievementImpl(string achievementId)
  {
    ulong userId;
    if (!XboxSdk.Succeeded(SDK.XUserGetId(this._userHandle, out userId), "Get Xbox user ID"))
      return;
    SDK.XBL.XblAchievementsUpdateAchievementAsync(this._xblContextHandle, userId, achievementId, 100U, new SDK.XBL.XblAchievementsUpdateAchievementResult(this.UnlockAchievementComplete));
  }

  private void UnlockAchievementComplete(int hresult)
  {
    XboxSdk.Succeeded(hresult, "Unlock achievement");
  }

  private void Update() => SDK.XTaskQueueDispatch();

  protected static bool Succeeded(int hresult, string operationFriendlyName)
  {
    bool flag = false;
    if (hresult >= 0)
    {
      flag = true;
    }
    else
    {
      string errorCode = hresult.ToString("X8");
      string errorMessage = operationFriendlyName + " failed.";
      XboxSdk._LogError($"{errorMessage} Error code: hr=0x{errorCode}");
      if (XboxSdk.Helpers.OnError != null)
        XboxSdk.Helpers.OnError((object) XboxSdk.Helpers, new ErrorEventArgs(errorCode, errorMessage));
    }
    return flag;
  }

  private static void _LogError(string message) => Debug.Log((object) message);

  public delegate void OnGameSaveLoadedHandler(object sender, GameSaveLoadedArgs e);

  public delegate void OnErrorHandler(object sender, ErrorEventArgs e);

  private class GameSaves
  {
  }
}
