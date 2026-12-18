using UnityEngine;

namespace MenuKit
{
    /// <summary>Button icons for the hint bar: one per action (in PromptAction order) for each gamepad family.</summary>
    [CreateAssetMenu(menuName = "Menu Kit/Input Glyph Set")]
    public class InputGlyphSet : ScriptableObject
    {
        public Sprite[] xbox = new Sprite[5];
        public Sprite[] playStation = new Sprite[5];
        public Sprite[] nintendo = new Sprite[5];

        public Sprite Get(PromptAction action, InputScheme scheme)
        {
            Sprite[] set = scheme switch
            {
                InputScheme.Xbox => xbox,
                InputScheme.PlayStation => playStation,
                InputScheme.Nintendo => nintendo,
                _ => null,
            };
            int i = (int)action;
            return set != null && i < set.Length ? set[i] : null;
        }
    }
}
