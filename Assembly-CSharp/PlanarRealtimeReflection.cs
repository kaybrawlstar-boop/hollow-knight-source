// Decompiled with JetBrains decompiler
// Type: PlanarRealtimeReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class PlanarRealtimeReflection : MonoBehaviour
{
  public bool m_DisablePixelLights = true;
  public int m_TextureResolution = 1024 /*0x0400*/;
  public float m_clipPlaneOffset = 0.07f;
  private float m_finalClipPlaneOffset;
  public bool m_NormalsFromMesh;
  public bool m_BaseClipOffsetFromMesh;
  public bool m_BaseClipOffsetFromMeshInverted;
  private Vector3 m_calculatedNormal = Vector3.zero;
  public LayerMask m_ReflectLayers = (LayerMask) -1;
  private Hashtable m_ReflectionCameras = new Hashtable();
  private RenderTexture m_ReflectionTexture;
  private int m_OldReflectionTextureSize;
  private static bool s_InsideRendering;

  public void OnWillRenderObject()
  {
    if (!this.enabled || !(bool) (UnityEngine.Object) this.GetComponent<Renderer>() || !(bool) (UnityEngine.Object) this.GetComponent<Renderer>().sharedMaterial || !this.GetComponent<Renderer>().enabled)
      return;
    Camera current = Camera.current;
    if (!(bool) (UnityEngine.Object) current)
      return;
    if (this.m_NormalsFromMesh && (UnityEngine.Object) this.GetComponent<MeshFilter>() != (UnityEngine.Object) null)
      this.m_calculatedNormal = this.transform.TransformDirection(this.GetComponent<MeshFilter>().sharedMesh.normals[0]);
    this.m_finalClipPlaneOffset = !this.m_BaseClipOffsetFromMesh || !((UnityEngine.Object) this.GetComponent<MeshFilter>() != (UnityEngine.Object) null) ? (!this.m_BaseClipOffsetFromMeshInverted || !((UnityEngine.Object) this.GetComponent<MeshFilter>() != (UnityEngine.Object) null) ? this.m_clipPlaneOffset : -(this.transform.position - this.transform.TransformPoint(this.GetComponent<MeshFilter>().sharedMesh.vertices[0])).magnitude + this.m_clipPlaneOffset) : (this.transform.position - this.transform.TransformPoint(this.GetComponent<MeshFilter>().sharedMesh.vertices[0])).magnitude + this.m_clipPlaneOffset;
    if (PlanarRealtimeReflection.s_InsideRendering)
      return;
    PlanarRealtimeReflection.s_InsideRendering = true;
    Camera reflectionCamera;
    this.CreateSurfaceObjects(current, out reflectionCamera);
    Vector3 position1 = this.transform.position;
    Vector3 vector3_1 = !this.m_NormalsFromMesh || !((UnityEngine.Object) this.GetComponent<MeshFilter>() != (UnityEngine.Object) null) ? this.transform.up : this.m_calculatedNormal;
    int pixelLightCount = QualitySettings.pixelLightCount;
    if (this.m_DisablePixelLights)
      QualitySettings.pixelLightCount = 0;
    this.UpdateCameraModes(current, reflectionCamera);
    float w = -Vector3.Dot(vector3_1, position1) - this.m_finalClipPlaneOffset;
    Vector4 plane = new Vector4(vector3_1.x, vector3_1.y, vector3_1.z, w);
    Matrix4x4 zero = Matrix4x4.zero;
    PlanarRealtimeReflection.CalculateReflectionMatrix(ref zero, plane);
    Vector3 position2 = current.transform.position;
    Vector3 vector3_2 = zero.MultiplyPoint(position2);
    reflectionCamera.worldToCameraMatrix = current.worldToCameraMatrix * zero;
    Vector4 clipPlane = this.CameraSpacePlane(reflectionCamera, position1, vector3_1, 1f);
    Matrix4x4 projectionMatrix1 = current.projectionMatrix;
    PlanarRealtimeReflection.CalculateObliqueMatrix(ref projectionMatrix1, clipPlane);
    reflectionCamera.projectionMatrix = projectionMatrix1;
    reflectionCamera.cullingMask = -17 & this.m_ReflectLayers.value;
    reflectionCamera.targetTexture = this.m_ReflectionTexture;
    GL.SetRevertBackfacing(true);
    reflectionCamera.transform.position = vector3_2;
    Vector3 eulerAngles = current.transform.eulerAngles;
    reflectionCamera.transform.eulerAngles = new Vector3(0.0f, eulerAngles.y, eulerAngles.z);
    reflectionCamera.Render();
    reflectionCamera.transform.position = position2;
    GL.SetRevertBackfacing(false);
    Material[] sharedMaterials = this.GetComponent<Renderer>().sharedMaterials;
    foreach (Material material in sharedMaterials)
    {
      if (material.HasProperty("_ReflectionTex"))
        material.SetTexture("_ReflectionTex", (Texture) this.m_ReflectionTexture);
    }
    Matrix4x4 matrix4x4_1 = Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity, new Vector3(0.5f, 0.5f, 0.5f));
    Vector3 lossyScale = this.transform.lossyScale;
    Matrix4x4 matrix4x4_2 = this.transform.localToWorldMatrix * Matrix4x4.Scale(new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z));
    Matrix4x4 projectionMatrix2 = current.projectionMatrix;
    Matrix4x4 matrix4x4_3 = matrix4x4_1 * projectionMatrix2 * current.worldToCameraMatrix * matrix4x4_2;
    foreach (Material material in sharedMaterials)
      material.SetMatrix("_ProjMatrix", matrix4x4_3);
    if (this.m_DisablePixelLights)
      QualitySettings.pixelLightCount = pixelLightCount;
    PlanarRealtimeReflection.s_InsideRendering = false;
  }

  private void OnDisable()
  {
    if ((bool) (UnityEngine.Object) this.m_ReflectionTexture)
    {
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_ReflectionTexture);
      this.m_ReflectionTexture = (RenderTexture) null;
    }
    foreach (DictionaryEntry reflectionCamera in this.m_ReflectionCameras)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) ((Component) reflectionCamera.Value).gameObject);
    this.m_ReflectionCameras.Clear();
  }

  private void UpdateCameraModes(Camera src, Camera dest)
  {
    if ((UnityEngine.Object) dest == (UnityEngine.Object) null)
      return;
    dest.clearFlags = src.clearFlags;
    dest.backgroundColor = src.backgroundColor;
    if (src.clearFlags == CameraClearFlags.Skybox)
    {
      Skybox component1 = src.GetComponent((System.Type) typeof (Skybox)) as Skybox;
      Skybox component2 = dest.GetComponent((System.Type) typeof (Skybox)) as Skybox;
      if (!(bool) (UnityEngine.Object) component1 || !(bool) (UnityEngine.Object) component1.material)
      {
        component2.enabled = false;
      }
      else
      {
        component2.enabled = true;
        component2.material = component1.material;
      }
    }
    dest.farClipPlane = src.farClipPlane;
    dest.nearClipPlane = src.nearClipPlane;
    dest.orthographic = src.orthographic;
    dest.fieldOfView = src.fieldOfView;
    dest.aspect = src.aspect;
    dest.orthographicSize = src.orthographicSize;
  }

  private void CreateSurfaceObjects(Camera currentCamera, out Camera reflectionCamera)
  {
    reflectionCamera = (Camera) null;
    if (!(bool) (UnityEngine.Object) this.m_ReflectionTexture || this.m_OldReflectionTextureSize != this.m_TextureResolution)
    {
      if ((bool) (UnityEngine.Object) this.m_ReflectionTexture)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_ReflectionTexture);
      this.m_ReflectionTexture = new RenderTexture(this.m_TextureResolution, this.m_TextureResolution, 16 /*0x10*/);
      this.m_ReflectionTexture.name = "__SurfaceReflection" + this.GetInstanceID().ToString();
      this.m_ReflectionTexture.isPowerOfTwo = true;
      this.m_ReflectionTexture.hideFlags = HideFlags.DontSave;
      this.m_OldReflectionTextureSize = this.m_TextureResolution;
    }
    reflectionCamera = this.m_ReflectionCameras[(object) currentCamera] as Camera;
    if ((bool) (UnityEngine.Object) reflectionCamera)
      return;
    GameObject gameObject = new GameObject($"Surface Refl Camera id{this.GetInstanceID().ToString()} for {currentCamera.GetInstanceID().ToString()}", (System.Type[]) new System.Type[2]
    {
      typeof (Camera),
      typeof (Skybox)
    });
    reflectionCamera = gameObject.GetComponent<Camera>();
    reflectionCamera.enabled = false;
    reflectionCamera.transform.position = this.transform.position;
    reflectionCamera.transform.rotation = this.transform.rotation;
    reflectionCamera.gameObject.AddComponent<FlareLayer>();
    gameObject.hideFlags = HideFlags.HideAndDontSave;
    this.m_ReflectionCameras[(object) currentCamera] = (object) reflectionCamera;
  }

  private static float sgn(float a)
  {
    if ((double) a > 0.0)
      return 1f;
    return (double) a < 0.0 ? -1f : 0.0f;
  }

  private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
  {
    Vector3 point = pos + normal * this.m_finalClipPlaneOffset;
    Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
    Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
    Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
    return new Vector4(rhs.x, rhs.y, rhs.z, -Vector3.Dot(lhs, rhs));
  }

  private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
  {
    Vector4 b = projection.inverse * new Vector4(PlanarRealtimeReflection.sgn(clipPlane.x), PlanarRealtimeReflection.sgn(clipPlane.y), 1f, 1f);
    Vector4 vector4 = clipPlane * (2f / Vector4.Dot(clipPlane, b));
    projection[2] = vector4.x - projection[3];
    projection[6] = vector4.y - projection[7];
    projection[10] = vector4.z - projection[11];
    projection[14] = vector4.w - projection[15];
  }

  private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
  {
    reflectionMat.m00 = (float) (1.0 - 2.0 * (double) plane[0] * (double) plane[0]);
    reflectionMat.m01 = -2f * plane[0] * plane[1];
    reflectionMat.m02 = -2f * plane[0] * plane[2];
    reflectionMat.m03 = -2f * plane[3] * plane[0];
    reflectionMat.m10 = -2f * plane[1] * plane[0];
    reflectionMat.m11 = (float) (1.0 - 2.0 * (double) plane[1] * (double) plane[1]);
    reflectionMat.m12 = -2f * plane[1] * plane[2];
    reflectionMat.m13 = -2f * plane[3] * plane[1];
    reflectionMat.m20 = -2f * plane[2] * plane[0];
    reflectionMat.m21 = -2f * plane[2] * plane[1];
    reflectionMat.m22 = (float) (1.0 - 2.0 * (double) plane[2] * (double) plane[2]);
    reflectionMat.m23 = -2f * plane[3] * plane[2];
    reflectionMat.m30 = 0.0f;
    reflectionMat.m31 = 0.0f;
    reflectionMat.m32 = 0.0f;
    reflectionMat.m33 = 1f;
  }
}
