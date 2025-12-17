using UnityEngine;

// INHERITANCE
public abstract class Shape : MonoBehaviour
{
    // ENCAPSULATION
    private string shapeName;
    private int clickCount;

    public string ShapeName
    {
        get { return shapeName; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                shapeName = value;
        }
    }

    public int ClickCount
    {
        get { return clickCount; }
        protected set
        {
            if (value >= 0)
                clickCount = value;
        }
    }

    // ABSTRACTION
    protected void OnShapeClicked()
    {
        ClickCount++;
        DisplayText();
    }

    // POLYMORPHISM
    public abstract void DisplayText();

    private void OnMouseDown()
    {
        OnShapeClicked();
    }
}
ssssssssss