using UnityEngine;
using UnityEngine.EventSystems;

public class CursorManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Texture2D hoverCursor;
    public Texture2D clickCursor;
    public Vector2 hotspot = new Vector2(33,0);


    public void OnPointerEnter(PointerEventData eventData) {
        Cursor.SetCursor(hoverCursor, hotspot, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData eventData) {
        Cursor.SetCursor(null, hotspot, CursorMode.Auto);
    }

    public void OnPointerDown(PointerEventData eventData){
        Cursor.SetCursor(clickCursor, hotspot, CursorMode.Auto);
    }

    public void OnPointerUp(PointerEventData eventData) {
        Cursor.SetCursor(hoverCursor, hotspot, CursorMode.Auto);
    }
}
