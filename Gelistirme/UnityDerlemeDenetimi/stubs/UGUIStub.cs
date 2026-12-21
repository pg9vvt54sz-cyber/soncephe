// DERLEME KONTROLU ICIN STUB
namespace UnityEngine.EventSystems {
    public class UIBehaviour : MonoBehaviour { }
    public class EventSystem : UIBehaviour { public static EventSystem current { get; set; } public bool IsPointerOverGameObject() => false; public bool IsPointerOverGameObject(int id) => false; }
    public class BaseInputModule : UIBehaviour { }
    public class StandaloneInputModule : BaseInputModule { }
}
namespace UnityEngine.InputSystem.UI { public class InputSystemUIInputModule : UnityEngine.EventSystems.BaseInputModule { } }
