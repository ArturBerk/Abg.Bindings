using UnityEngine.UIElements;

namespace Abg.Bindings
{
    [UxmlElement]
    internal partial class PathElement : Label
    {
        private string value;
        private int index;
        private readonly Label label;

        public string Value => value;
        public int Index => index;

        public void SetValue(string value, int index = 0)
        {
            this.value = value;
            this.index = index;
            text = value;
        }
    }
}