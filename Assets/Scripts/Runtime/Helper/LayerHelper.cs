using Game.Data;

namespace Game.Runtime.Helper
{
    public static class LayerHelper
    {
        public static int Mask(params LayerEnum[] layers)
        {
            var mask = 0;
            foreach (var layer in layers)
            {
                mask |= 1 << (int)layer;
            }
            return mask;
        }
    }
}
