// Unity API taklidi: yalnizca imzalar. Govdeler bos; amac Unity olmadan tip/yazim denetimi. Oyuna dahil DEGILDIR.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public enum FindObjectsInactive { Exclude, Include } public enum FindObjectsSortMode { None, InstanceID }
    public class Object
    { public static T Instantiate<T>(T o) where T : Object { return o; }
        public static T[] FindObjectsByType<T>(FindObjectsInactive a, FindObjectsSortMode b) where T : Object { return new T[0]; }
        public static T FindFirstObjectByType<T>() where T : Object { return null; }
        public string name { get; set; }
        public static void Destroy(Object o) { }
        public static void DontDestroyOnLoad(Object o) { }
        public static void DestroyImmediate(Object o) { }
        public static bool operator ==(Object a, Object b) { return ReferenceEquals(a, b); }
        public static bool operator !=(Object a, Object b) { return !ReferenceEquals(a, b); }
        public static implicit operator bool(Object o) { return !ReferenceEquals(o, null); }
        public override bool Equals(object o) { return ReferenceEquals(this, o); }
        public override int GetHashCode() { return 0; }
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>() where T : ScriptableObject, new() { return new T(); }
        public static ScriptableObject CreateInstance(Type t) { return (ScriptableObject)Activator.CreateInstance(t); }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class CreateAssetMenuAttribute : Attribute { public string menuName, fileName; public int order; }

    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public enum Space { World, Self }
    public enum SendMessageOptions { RequireReceiver, DontRequireReceiver }

    public sealed class GameObject : Object
    {
        public GameObject() { }
        public GameObject(string name) { }
        public GameObject(string name, params Type[] components) { }
        public Transform transform { get; }
        public int layer { get; set; }
        public string tag { get; set; }
        public bool activeSelf { get; }
        public bool activeInHierarchy { get; }
        public void SetActive(bool v) { }
        public T AddComponent<T>() where T : Component { return default(T); }
        public T GetComponent<T>() { return default(T); }
        public T GetComponentInChildren<T>() { return default(T); }
        public T[] GetComponentsInChildren<T>(bool includeInactive) { return new T[0]; }
        public static GameObject CreatePrimitive(PrimitiveType t) { return null; }
        public void SendMessage(string method, object value) { }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; }
        public Transform transform { get; }
        public string tag { get; set; }
        public T GetComponent<T>() { return default(T); }
        public T GetComponentInChildren<T>() { return default(T); }
        public T GetComponentInParent<T>() { return default(T); }
        public T[] GetComponentsInChildren<T>(bool includeInactive) { return new T[0]; }
        public void SendMessage(string method, object value) { }
    }

    public class Behaviour : Component { public bool enabled { get; set; } }
    public class MonoBehaviour : Behaviour { public object StartCoroutine(System.Collections.IEnumerator r) { return null; } }

    public class Transform : Component
    { public bool IsChildOf(Transform t) { return false; } public Transform Find(string n) { return null; } public void SetAsLastSibling() { } public void SetSiblingIndex(int i) { }
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
        public Vector3 localPosition { get; set; }
        public Quaternion localRotation { get; set; } public void SetAsFirstSibling() { }
        public Vector3 localScale { get; set; }
        public Vector3 eulerAngles { get; set; }
        public Vector3 forward { get; set; }
        public Vector3 right { get; set; }
        public Vector3 up { get; set; }
        public Transform parent { get; set; }
        public int childCount { get; }
        public Matrix4x4 localToWorldMatrix { get; }
        public Transform GetChild(int i) { return null; }
        public void SetParent(Transform p) { }
        public void SetParent(Transform p, bool worldPositionStays) { }
        public void SetPositionAndRotation(Vector3 p, Quaternion r) { }
        public Vector3 TransformPoint(Vector3 p) { return p; }
        public Vector3 InverseTransformPoint(Vector3 p) { return p; }
        public Vector3 InverseTransformDirection(Vector3 p) { return p; }
        public void Rotate(float x, float y, float z, Space s) { }
    }

    public sealed class RectTransform : Transform
    {
        public Vector2 anchorMin { get; set; }
        public Vector2 anchorMax { get; set; }
        public Vector2 pivot { get; set; }
        public Vector2 anchoredPosition { get; set; }
        public Vector2 sizeDelta { get; set; }
        public Vector2 offsetMin { get; set; }
        public Vector2 offsetMax { get; set; }
        public Rect rect { get; }
        public void GetWorldCorners(Vector3[] corners) { }
    }

    public static class RectTransformUtility
    {
        public static bool RectangleContainsScreenPoint(RectTransform r, Vector2 p, Camera cam) { return false; }
    }

    public class Collider : Component
    {
        public bool enabled { get; set; }
        public PhysicsMaterial sharedMaterial { get; set; }
        public bool isTrigger { get; set; }
    }
    public class BoxCollider : Collider { public Vector3 center { get; set; } public Vector3 size { get; set; } }
    public class SphereCollider : Collider { public float radius { get; set; } }
    public class CapsuleCollider : Collider { public Vector3 center { get; set; } public float height { get; set; } public float radius { get; set; } }
    public class CharacterController : Collider
    {
        public float height { get; set; } public float radius { get; set; } public Vector3 center { get; set; }
        public float stepOffset { get; set; } public float slopeLimit { get; set; }
        public bool isGrounded { get; }
        public CollisionFlags Move(Vector3 motion) { return 0; }
    }
    public enum CollisionFlags { None = 0 }

    public class PhysicsMaterial : Object
    {
        public PhysicsMaterial() { }
        public PhysicsMaterial(string name) { }
        public float dynamicFriction { get; set; } public float staticFriction { get; set; } public float bounciness { get; set; }
        public PhysicsMaterialCombine frictionCombine { get; set; }
    }
    public enum PhysicsMaterialCombine { Average, Minimum, Multiply, Maximum }

    public enum RigidbodyConstraints { None = 0, FreezeRotation = 112, FreezeAll = 126 }
    public enum RigidbodyInterpolation { None, Interpolate, Extrapolate }
    public enum CollisionDetectionMode { Discrete, Continuous, ContinuousDynamic }
    public enum ForceMode { Force, Acceleration, Impulse, VelocityChange }

    public class Rigidbody : Component
    { public Vector3 position { get; set; }
        public float mass { get; set; } public bool isKinematic { get; set; } public bool useGravity { get; set; }
        public RigidbodyConstraints constraints { get; set; } public RigidbodyInterpolation interpolation { get; set; }
        public float linearDamping { get; set; } public float angularDamping { get; set; }
        public Vector3 linearVelocity { get; set; } public Vector3 angularVelocity { get; set; }
        public void WakeUp() { } public CollisionDetectionMode collisionDetectionMode { get; set; }
        public void AddForce(Vector3 f, ForceMode m) { }
        public void AddTorque(Vector3 t, ForceMode m) { }
    }

    public class Collision { public Collider collider { get; } public Vector3 relativeVelocity { get; } public int contactCount { get; } public ContactPoint GetContact(int i) { return default(ContactPoint); } } public struct Vector2Int { public int x, y; public Vector2Int(int a, int b) { x = a; y = b; } } public struct ContactPoint { public Vector3 normal, point; }

    public struct RaycastHit { public Vector3 point { get; set; } public Vector3 normal { get; set; } public float distance { get; set; } public Collider collider { get; } }

    public static class Physics
    {
        public static Vector3 gravity { get; set; }
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit hit, float max, int mask) { hit = default(RaycastHit); return false; }
        public static void IgnoreLayerCollision(int a, int b, bool ignore) { }
        public static void IgnoreCollision(Collider a, Collider b) { } public static int RaycastNonAlloc(Vector3 o, Vector3 d, RaycastHit[] h, float m, int k) { return 0; } public static int SphereCastNonAlloc(Vector3 o, float r, Vector3 d, RaycastHit[] h, float m, int k) { return 0; } public static bool SphereCast(Vector3 o, float r, Vector3 d, out RaycastHit h, float m, int k) { h = default(RaycastHit); return false; }
        public static bool Raycast(Vector3 o, Vector3 d, float m, int mask) { return false; }
        public static bool CheckBox(Vector3 c, Vector3 half, Quaternion q, int mask) { return false; }
        public static bool Linecast(Vector3 a, Vector3 b, int mask) { return false; }
        public static bool Linecast(Vector3 a, Vector3 b, out RaycastHit h, int mask) { h = new RaycastHit(); return false; }
    }

    public class Renderer : Component
    {
        public Material sharedMaterial { get; set; }
        public Rendering.ShadowCastingMode shadowCastingMode { get; set; }
        public bool receiveShadows { get; set; }
        public bool enabled { get; set; } public Rendering.LightProbeUsage lightProbeUsage { get; set; } public Rendering.ReflectionProbeUsage reflectionProbeUsage { get; set; }
    }
    public enum SkinQuality { Auto = 0, Bone1 = 1, Bone2 = 2, Bone4 = 4 }
    public struct BoneWeight { public int boneIndex0 { get; set; } public int boneIndex1 { get; set; } public int boneIndex2 { get; set; } public int boneIndex3 { get; set; } public float weight0 { get; set; } public float weight1 { get; set; } public float weight2 { get; set; } public float weight3 { get; set; } }
    public class SkinnedMeshRenderer : Renderer { public Material[] sharedMaterials { get; set; } public Mesh sharedMesh { get; set; } public Transform[] bones { get; set; } public Transform rootBone { get; set; } public Bounds localBounds { get; set; } public SkinQuality quality { get; set; } }
    public class MeshRenderer : Renderer { public void SetPropertyBlock(MaterialPropertyBlock b) { } }
    public class MeshFilter : Component { public Mesh sharedMesh { get; set; } public Mesh mesh { get; set; } }

    public sealed class Mesh : Object
    {
        public Vector3[] vertices { get; set; } public Vector2[] uv { get; set; } public Color[] colors { get; set; } public BoneWeight[] boneWeights { get; set; } public Matrix4x4[] bindposes { get; set; } public Rendering.IndexFormat indexFormat { get; set; } public int vertexCount { get { return 0; } }
        public int[] triangles { get; set; }
        public Vector3[] normals { get; set; }
        public void MarkDynamic() { } public int subMeshCount { get; set; } public int[] GetTriangles(int i) { return new int[0]; } public void SetTriangles(System.Collections.Generic.List<int> t, int i) { }
        public Bounds bounds { get; set; }
        public void RecalculateBounds() { }
    }

    public class Shader : Object { public static void EnableKeyword(string k) { } public static void DisableKeyword(string k) { } public static Shader Find(string name) { return null; } public static int PropertyToID(string n) { return 0; } public static void SetGlobalTexture(string n, Texture t) { } public static void SetGlobalVector(int n, Vector4 v) { } public static void SetGlobalVector(string n, Vector4 v) { } public static Vector4 GetGlobalVector(string n) { return Vector4.zero; } public static void SetGlobalVectorArray(string n, Vector4[] v) { } }

    public class Material : Object
    {
        public Material(Shader s) { }
        public Material(Material m) { }
        public Color color { get; set; }
        public Color GetColor(string n) { return default(Color); } public bool HasProperty(string n) { return false; }
        public void SetColor(string n, Color c) { }
        public void SetFloat(string n, float v) { } public void SetTexture(string n, Texture t) { } public void SetVector(string n, Vector4 v) { }
    }

    public class Font : Object
    {
        public static Font CreateDynamicFontFromOSFont(string name, int size) { return null; }
    }

    public static class Resources
    {
        public static T Load<T>(string path) where T : Object { return null; }
        public static void UnloadAsset(Object o) { }
        public static T[] FindObjectsOfTypeAll<T>() where T : Object { return new T[0]; }
        public static T GetBuiltinResource<T>(string path) where T : Object { return null; }
    }

    public enum LightType { Spot, Directional, Point }
    public enum LightShadows { None, Hard, Soft }
    public class Light : Behaviour
    {
        public LightType type { get; set; } public Color color { get; set; } public float intensity { get; set; } public LightShadows shadows { get; set; } public float shadowStrength { get; set; }
    }

    public enum FogMode { Linear = 1, Exponential = 2, ExponentialSquared = 3 }
    public static class RenderSettings
    {
        public static bool fog { get; set; } public static FogMode fogMode { get; set; } public static Color fogColor { get; set; }
        public static float fogDensity { get; set; } public static Rendering.AmbientMode ambientMode { get; set; } public static Color ambientLight { get; set; }
    }

    public enum CameraClearFlags { Skybox = 1, SolidColor = 2, Depth = 3, Nothing = 4 }
    public enum TextureFormat { RGB24 = 3, RGBA32 = 4 }
    public class RenderTexture : Texture { public RenderTexture(int w, int h, int d) { } public static RenderTexture active { get; set; } }
    public enum TextureWrapMode { Repeat, Clamp } public enum FilterMode { Point, Bilinear, Trilinear }
    public class Texture : Object { public TextureWrapMode wrapMode { get; set; } }
    public class TextAsset : Object { public byte[] bytes { get { return null; } } public string text { get { return null; } } }
    public enum SpriteMeshType { FullRect }
    public class Sprite : Object { public Texture2D texture { get { return null; } } public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu, uint e, SpriteMeshType m) { return null; } public static Sprite Create(Texture2D t, Rect r, Vector2 p, float ppu, uint e, SpriteMeshType m, Vector4 b) { return null; } }
    public class Texture2D : Texture { public int width { get { return 0; } } public int height { get { return 0; } } public static Texture2D whiteTexture { get { return null; } } public Texture2D(int w, int h, TextureFormat f, bool mip) { } public void ReadPixels(Rect r, int x, int y) { } public void Apply() { } public void Apply(bool a, bool b) { } public void SetPixels32(Color32[] c) { } public Color32[] GetPixels32() { return null; } }
    public static class ImageConversion { public static byte[] EncodeToPNG(this Texture2D t) { return null; } }
    public class Camera : Behaviour
    { public Vector3 WorldToViewportPoint(Vector3 p) { return p; } public Vector3 WorldToScreenPoint(Vector3 p) { return p; }
        public int cullingMask { get; set; } public bool allowMSAA { get; set; } public RenderTexture targetTexture { get; set; } public void Render() { }
        public CameraClearFlags clearFlags { get; set; } public Color backgroundColor { get; set; }
        public float fieldOfView { get; set; } public float nearClipPlane { get; set; } public float farClipPlane { get; set; }
    }

    public class AudioListener : Behaviour { public static float volume { get; set; } }
    public class AudioClip : Object
    {
        public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { return null; }
        public bool SetData(float[] data, int offsetSamples) { return true; }
    }
    public class AudioSource : Behaviour
    {
        public bool playOnAwake { get; set; } public float spatialBlend { get; set; } public bool loop { get; set; }
        public AudioClip clip { get; set; } public float pitch { get; set; } public float volume { get; set; } public bool isPlaying { get; }
        public void Play() { } public void Stop() { } public void PlayOneShot(AudioClip c, float volumeScale) { }
    }

    public static class Time
    { public static int captureFramerate;
        public static float deltaTime { get; } public static float unscaledTime { get { return 0f; } } public static float unscaledDeltaTime { get; }
        public static float timeScale { get; set; } public static float fixedDeltaTime { get; set; }
        public static float time { get; } public static float realtimeSinceStartup { get; }
    }

    public static class Random
    {
        public static float Range(float a, float b) { return a; }
        public static int Range(int a, int b) { return a; }
        public static Vector3 insideUnitSphere { get { return Vector3.zero; } }
        public static Quaternion rotation { get { return Quaternion.identity; } }
        public static float value { get { return 0f; } }
    }

    public enum TouchPhase { Began, Moved, Stationary, Ended, Canceled }
    public struct Touch { public int fingerId { get; set; } public Vector2 position { get; set; } public TouchPhase phase { get; set; } }
    public enum KeyCode { R, G, E, V, C, LeftControl, F, None, Space, Q, LeftArrow, RightArrow, UpArrow, DownArrow, Escape }

    public static class Input
    {
        public static Vector3 acceleration { get; } public static int touchCount { get; } public static Vector3 mousePosition { get; }
        public static Touch GetTouch(int i) { return default(Touch); }
        public static bool GetMouseButtonDown(int b) { return false; } public static bool GetMouseButton(int b) { return false; } public static bool GetMouseButtonUp(int b) { return false; }
        public static bool GetKey(KeyCode k) { return false; } public static bool GetKeyDown(KeyCode k) { return false; }
        public static float GetAxisRaw(string axis) { return 0f; }
    }

    public static class SleepTimeout { public const int NeverSleep = -1, SystemSetting = -2; }
    public static class Screen
    {
        public static void SetResolution(int w, int h, bool f) { }
        public static int width { get; } public static int height { get; } public static Rect safeArea { get; } public static int sleepTimeout { get; set; }
    }
    public static class SystemInfo { public static string graphicsDeviceName { get; } public static int systemMemorySize { get; } public static bool supportsAccelerometer { get; } public static bool supportsGyroscope { get; } }
    public enum RuntimePlatform { IPhonePlayer, Android, LinuxPlayer } public enum TouchScreenKeyboardType { Default } public class TouchScreenKeyboard { public enum Status { Visible, Done, Canceled, LostFocus } public static bool isSupported { get; } public string text { get; set; } public Status status { get; } public static TouchScreenKeyboard Open(string t, TouchScreenKeyboardType k, bool a, bool b, bool c, bool d, string p, int n = 0) { return null; } public static bool hideInput { get; set; } public bool active { get; set; } }
    public enum SystemLanguage { Turkish, English }
    public enum LogType { Error, Assert, Warning, Log, Exception }
    public enum RuntimeInitializeLoadType { AfterSceneLoad, BeforeSceneLoad }
    [AttributeUsage(AttributeTargets.Method)] public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public static class Application
    {
        public static bool runInBackground;
        public delegate void LogCallback(string condition, string stackTrace, LogType type);
        public static event LogCallback logMessageReceived; public static bool isMobilePlatform { get; } public static void Quit(int code) { }
        public static SystemLanguage systemLanguage { get; } public static string version { get { return "0.9.11"; } } public static RuntimePlatform platform { get; } public static void OpenURL(string u) { } public static int targetFrameRate { get; set; } public static bool isEditor { get; } public static bool isBatchMode { get; }
    }
    public enum AnisotropicFiltering { Disable, Enable, ForceEnable }
    public static class QualitySettings
    {
        public static AnisotropicFiltering anisotropicFiltering { get; set; }
        public static int vSyncCount { get; set; } public static string[] names { get; }
        public static Rendering.RenderPipelineAsset renderPipeline { get; set; }
        public static int GetQualityLevel() { return 0; } public static void SetQualityLevel(int i, bool applyExpensive) { }
    }
    public static class PlayerPrefs
    {
        public static int GetInt(string k, int d) { return d; } public static void SetInt(string k, int v) { }
        public static string GetString(string k, string def) { return def; } public static void SetString(string k, string v) { } public static void Save() { }
    }
    public static class Debug { public static bool isDebugBuild { get; } public static void Log(object o) { } public static void LogWarning(object o) { } public static void LogError(object o) { } }
    public static class ScreenCapture { public static void CaptureScreenshot(string file) { } }
    public static class Handheld { public static void Vibrate() { } }

    [AttributeUsage(AttributeTargets.Class)] public class RequireComponent : Attribute { public RequireComponent(Type t) { } } public class CanvasRenderer : Component { }
    [Flags] public enum AdditionalCanvasShaderChannels { None = 0, TexCoord1 = 1, TexCoord2 = 2, TexCoord3 = 4 }
    public struct UIVertex { public Vector3 position; public Color color; public Vector4 uv0, uv1, uv2, uv3; public static UIVertex simpleVert; }
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }
    public class MaterialPropertyBlock { public void SetFloat(int n, float v) { } }
    public static class Graphics { public static void Blit(Texture a, RenderTexture b) { } }
    public class CanvasGroup : Behaviour { public float alpha; public bool interactable, blocksRaycasts; }
    public class Canvas : Behaviour
    {
        public Camera worldCamera { get; set; } public float planeDistance { get; set; }
        public RenderMode renderMode { get; set; } public float scaleFactor { get; set; }
        public static void ForceUpdateCanvases() { } public AdditionalCanvasShaderChannels additionalShaderChannels { get; set; }
    }
    public enum TextAnchor { UpperLeft, UpperCenter, UpperRight, MiddleLeft, MiddleCenter, MiddleRight, LowerLeft, LowerCenter, LowerRight }
    public enum HorizontalWrapMode { Wrap, Overflow }
    public enum VerticalWrapMode { Truncate, Overflow }
}

namespace UnityEngine.Rendering
{
    public enum ShadowCastingMode { Off, On, TwoSided, ShadowsOnly }
    public enum IndexFormat { UInt16, UInt32 }
    public enum LightProbeUsage { Off }
    public enum ReflectionProbeUsage { Off }
    public enum AmbientMode { Skybox = 0, Trilight = 1, Flat = 3, Custom = 4 }
    public class RenderPipelineAsset : ScriptableObject { }
    public static class GraphicsSettings { public static RenderPipelineAsset defaultRenderPipeline { get; set; } }
}

namespace UnityEngine.Events
{
    public delegate void UnityAction();
    public delegate void UnityAction<T0>(T0 arg0);
    public class UnityEvent { public void AddListener(UnityAction call) { } public void Invoke() { } }
    public class UnityEvent<T0> { public void AddListener(UnityAction<T0> call) { } public void Invoke(T0 a) { } }
}

namespace UnityEngine.AI
{
    public struct NavMeshHit { public Vector3 position { get; set; } public bool hit { get; set; } }
    public struct NavMeshBuildSettings { public float agentRadius { get; set; } public float agentHeight { get; set; } public float agentClimb { get; set; } public float agentSlope { get; set; } }
    public enum NavMeshBuildSourceShape { Mesh, Terrain, Box, Sphere, Capsule, ModifierBox }
    public struct NavMeshBuildSource
    {
        public NavMeshBuildSourceShape shape { get; set; } public Vector3 size { get; set; } public Matrix4x4 transform { get; set; } public int area { get; set; }
    }
    public sealed class NavMeshData : Object { }
    public struct NavMeshDataInstance { public bool valid { get; } public void Remove() { } }
    public static class NavMesh
    {
        public const int AllAreas = -1;
        public static NavMeshBuildSettings GetSettingsByID(int id) { return default(NavMeshBuildSettings); }
        public static NavMeshDataInstance AddNavMeshData(NavMeshData d) { return default(NavMeshDataInstance); }
        public static bool SamplePosition(Vector3 p, out NavMeshHit hit, float maxDistance, int areaMask) { hit = default(NavMeshHit); return false; }
    }
    public static class NavMeshBuilder
    {
        public static NavMeshData BuildNavMeshData(NavMeshBuildSettings s, List<NavMeshBuildSource> sources, Bounds localBounds, Vector3 position, Quaternion rotation) { return null; }
    }
    public enum NavMeshObstacleShape { Capsule, Box }
    public sealed class NavMeshObstacle : Behaviour { public NavMeshObstacleShape shape { get; set; } public Vector3 center { get; set; } public Vector3 size { get; set; } public bool carving { get; set; } }
    public sealed class NavMeshAgent : Behaviour
    {
        public float speed { get; set; } public float acceleration { get; set; } public float angularSpeed { get; set; }
        public float radius { get; set; } public float height { get; set; } public float stoppingDistance { get; set; }
        public bool autoBraking { get; set; } public bool isOnNavMesh { get; } public bool isStopped { get; set; }
        public bool Warp(Vector3 p) { return true; } public bool SetDestination(Vector3 p) { return true; }
    }
}

namespace UnityEngine.EventSystems
{
    public class EventSystem : MonoBehaviour { public static EventSystem current { get; set; } }
    public class StandaloneInputModule : MonoBehaviour { }
    public class PointerEventData { public Vector2 delta { get; set; } public Vector2 position { get; set; } } public interface IDragHandler { void OnDrag(PointerEventData e); }
    public interface IPointerDownHandler { void OnPointerDown(PointerEventData e); } public interface IPointerUpHandler { void OnPointerUp(PointerEventData e); } public interface IPointerExitHandler { void OnPointerExit(PointerEventData e); }
}

namespace UnityEngine.UI
{
    using UnityEngine.Events;

    public class Graphic : MonoBehaviour
    {
        public virtual Color color { get; set; } public virtual bool raycastTarget { get; set; }
        public RectTransform rectTransform { get; } public virtual Material material { get; set; } public virtual Texture mainTexture { get { return null; } }
        public virtual void SetVerticesDirty() { } public virtual void SetMaterialDirty() { } protected virtual void OnPopulateMesh(VertexHelper vh) { } protected virtual void OnDisable() { }
    }
    public class MaskableGraphic : Graphic { }
    public class VertexHelper { public void Clear() { } public void AddVert(UIVertex v) { } public void AddTriangle(int a, int b, int c) { } }
    public class Shadow : MonoBehaviour { public Color effectColor { get; set; } public Vector2 effectDistance { get; set; } }
    public class Image : Graphic { public enum Type { Simple, Sliced, Tiled, Filled } public Sprite sprite { get; set; } public Type type { get; set; } public float pixelsPerUnitMultiplier { get; set; } public bool preserveAspect { get; set; } }
    public class RawImage : Graphic { public Texture texture { get; set; } public Rect uvRect { get; set; } }
    public class Text : Graphic
    { public float preferredWidth { get { return 100f; } }
        public Font font { get; set; } public virtual string text { get; set; } public int fontSize { get; set; } public TextAnchor alignment { get; set; }
        public bool supportRichText { get; set; } public HorizontalWrapMode horizontalOverflow { get; set; } public VerticalWrapMode verticalOverflow { get; set; }
        public bool resizeTextForBestFit { get; set; } public int resizeTextMinSize { get; set; } public int resizeTextMaxSize { get; set; }
    }
    public class Selectable : MonoBehaviour { public enum Transition { None } public Transition transition { get; set; } public Graphic targetGraphic { get; set; } public bool interactable { get; set; } }
    public struct ColorBlock { public Color disabledColor, pressedColor; }
    public class Button : Selectable
    {
        public ColorBlock colors { get; set; }
        public class ButtonClickedEvent : UnityEvent { }
        public ButtonClickedEvent onClick { get; set; }
    }
    public class Slider : Selectable
    {
        public class SliderEvent : UnityEvent<float> { }
        public float minValue { get; set; } public float maxValue { get; set; } public bool wholeNumbers { get; set; } public virtual float value { get; set; }
        public SliderEvent onValueChanged { get; set; }
        public virtual void SetValueWithoutNotify(float v) { }
    }
    public class CanvasScaler : MonoBehaviour
    {
        public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize }
        public enum ScreenMatchMode { MatchWidthOrHeight, Expand, Shrink }
        public ScaleMode uiScaleMode { get; set; } public Vector2 referenceResolution { get; set; }
        public ScreenMatchMode screenMatchMode { get; set; } public float matchWidthOrHeight { get; set; }
    }
    public class GraphicRaycaster : MonoBehaviour { }
    public static class DefaultControls
    {
        public struct Resources { }
        public static GameObject CreateSlider(Resources r) { return null; }
    }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene { public string name { get; } }
}

namespace UnityEngine.TestTools
{
    [AttributeUsage(AttributeTargets.Method)] public class UnityTestAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public class UnityTearDownAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public class UnitySetUpAttribute : Attribute { }
}
namespace UnityEngine.Profiling { public static class Profiler { public static long GetRuntimeMemorySizeLong(UnityEngine.Object o) { return 0; } } }
