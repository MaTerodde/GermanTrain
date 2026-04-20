using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SwitchVisual : MonoBehaviour
{
    public enum orientation { leftUp, leftDown, rightUp, rightDown}
    public enum switchState { UpOpen, DownOpen}

    public enum height { up, middle, down}
    Dictionary<height, int> heights = new Dictionary<height, int>()
    {
        { height.up, 1 },
        { height.middle, 0 },
        { height.down, -1 }
    };

    public orientation switchOrientation;
    public switchState state;

    public Sprite weiche_links;
    public Sprite weiche_rechts;
    public Sprite weiche_oben_links;
    public Sprite weiche_oben_rechts;
    public Sprite weiche_unten_links;
    public Sprite weiche_unten_rechts;

    public void LateUpdate()
    {
        if (switchOrientation == orientation.leftUp)
        {
            gameObject.transform.Find("Node0").transform.localPosition = new Vector3(0, 0, 0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().startPoint = new Vector2(0,0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().endPoint = new Vector2(1, 1);
        }
        else if (switchOrientation == orientation.leftDown)
        {
            gameObject.transform.Find("Node0").transform.localPosition = new Vector3(0, 0, 0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().startPoint = new Vector2(0, 0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().endPoint = new Vector2(1, -1);
        }
        else if (switchOrientation == orientation.rightUp)
        {
            gameObject.transform.Find("Node0").transform.localPosition = new Vector3(1, 0, 0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().endPoint = new Vector2(0, 1);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().startPoint = new Vector2(1, 0);
        }
        else if (switchOrientation == orientation.rightDown)
        {
            gameObject.transform.Find("Node0").transform.localPosition = new Vector3(1, 0, 0);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().endPoint = new Vector2(0, -1);
            gameObject.transform.Find("Line1").GetComponent<RenderLine>().startPoint = new Vector2(1, 0);
        }

        PlaceWeicheSprite();
    }

    public void PlaceWeicheSprite()
    {
        var sr = gameObject.transform.Find("Triangle").GetComponent<SpriteRenderer>();
        gameObject.transform.Find("Square").gameObject.SetActive(false);

        RenderLine line1 = gameObject.transform.Find("Line1").GetComponent<RenderLine>();
        bool isDown = switchOrientation == orientation.leftDown || switchOrientation == orientation.rightDown;
        bool isRight = switchOrientation == orientation.rightUp || switchOrientation == orientation.rightDown;
        bool diagonalOpen = (!isDown && state == switchState.UpOpen) || (isDown && state == switchState.DownOpen);

        Vector2 lineStart, lineEnd;

        if (diagonalOpen)
        {
            lineStart = line1.startPoint;
            lineEnd = line1.endPoint;
            if (!isDown)
                sr.sprite = isRight ? weiche_oben_links : weiche_oben_rechts;
            else
                sr.sprite = isRight ? weiche_unten_links : weiche_unten_rechts;
        }
        else
        {
            lineStart = isRight ? new Vector2(1, 0) : new Vector2(0, 0);
            lineEnd   = isRight ? new Vector2(0, 0) : new Vector2(1, 0);
            sr.sprite = isRight ? weiche_links : weiche_rechts;
        }

        Vector2 mid = (lineStart + lineEnd) * 0.5f;
        sr.transform.localPosition = new Vector3(mid.x, mid.y, 0);

        bool rightUpOpen = switchOrientation == orientation.rightUp && state == switchState.UpOpen;
        sr.flipX = rightUpOpen;
        sr.flipY = false;
        sr.transform.localEulerAngles = rightUpOpen ? new Vector3(0, 0, 90) : Vector3.zero;

        float spriteWidth = sr.sprite.bounds.size.x;
        float scale = 1.0f / spriteWidth;
        sr.transform.localScale = new Vector3(scale, scale, 1);
    }
}
