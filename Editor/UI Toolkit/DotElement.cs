using UnityEngine;
using UnityEngine.UIElements;

namespace dkstlzu.Utility
{
    [UxmlElement]
    public partial class DotElement : DraggableVisualElement
    {
        public const int DEFAULT_RADIUS = 10;
        public const string DRAGANDDROP_DATA_KEY = "DotElement";

        private float _radius;

        [UxmlAttribute("Radius")]
        public float Radius
        {
            get => _radius;
            set
            {
                _radius = value;
                style.borderTopLeftRadius = value;
                style.borderTopRightRadius = value;
                style.borderBottomLeftRadius = value;
                style.borderBottomRightRadius = value;
                style.width = value;
                style.height = value;
            }
        }

        public DotElement() : this(DEFAULT_RADIUS)
        {
            
        }

        public DotElement(float radius) : base()
        {
            _dragAndDropDataKey = DRAGANDDROP_DATA_KEY;

            Radius = radius;
        }
    }
}