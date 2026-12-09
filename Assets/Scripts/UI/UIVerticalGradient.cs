using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    [AddComponentMenu("UI/Effects/Vertical Gradient")]
    public class UIVerticalGradient : BaseMeshEffect
    {
        [SerializeField] Color _topColor = Color.white;
        [SerializeField] Color _bottomColor = Color.gray;

        public void SetColors(Color top, Color bottom)
        {
            _topColor = top;
            _bottomColor = bottom;
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0)
                return;

            var minY = float.MaxValue;
            var maxY = float.MinValue;
            var count = vh.currentVertCount;

            UIVertex vertex = new();
            for (var i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                minY = Mathf.Min(minY, vertex.position.y);
                maxY = Mathf.Max(maxY, vertex.position.y);
            }

            var height = Mathf.Max(maxY - minY, 0.0001f);
            for (var i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                var t = (vertex.position.y - minY) / height;
                vertex.color = Color.Lerp(_bottomColor, _topColor, t);
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}
