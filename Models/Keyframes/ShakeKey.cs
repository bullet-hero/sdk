using System;
using BH.SDK.Models.Attributes;
using BH.SDK.Models.Enums;
using BH.SDK.Models.Interfaces;
using BH.SDK.Rules;
using BH.SDK.Rules.Attributes;
using Newtonsoft.Json;

namespace BH.SDK.Models.Keyframes
{
    /// <summary>
    /// Camera shake key - a procedural offset layered on top of the camera's own position track, so
    /// shaking never destroys the authored movement underneath it. Camera-only, no object equivalent.
    /// </summary>
    [RuleContainer]
    [GenerateModel]
    public sealed partial class ShakeKey : Keyframe, IModel<ShakeKey>
    {
        /// <summary> Overall strength; zero disables the shake without removing the key. </summary>
        [RuleInRange(ValueRules.MinShake, ValueRules.MaxShake)]
        [JsonProperty(Names.Intensity)]
        public float Intensity { get; set; }

        /// <summary> How fast the offset changes - the difference between a rumble and a jitter. </summary>
        [RuleInRange(ValueRules.MinShake, ValueRules.MaxShake)]
        [JsonProperty(Names.Speed)]
        public float Speed { get; set; }

        /// <summary> Horizontal weight, multiplied by Intensity - lets a shake be purely sideways. </summary>
        [RuleInRange(ValueRules.MinShake, ValueRules.MaxShake)]
        [JsonProperty(Names.CoordX)]
        public float IntensityX { get; set; }

        /// <summary> Vertical weight, multiplied by Intensity. </summary>
        [RuleInRange(ValueRules.MinShake, ValueRules.MaxShake)]
        [JsonProperty(Names.CoordY)]
        public float IntensityY { get; set; }

        // A fresh shake does nothing and snaps (zero intensity, Constant ease): easing into a procedural
        // offset would ramp the screen before a key meant to hit ON a beat. Models/Keyframes/AGENTS.md

        /// <summary> How a shake is blended into when nothing says otherwise - see the note above. </summary>
        public const EaseType DefaultShakeEase = EaseType.Constant;

        /// <summary> A fresh instance, every member at the value <c>Reset</c> restores. </summary>
        public ShakeKey()
        {
            Intensity = 0f;
            Speed = 1f;
            IntensityX = 1f;
            IntensityY = 1f;
            Ease = DefaultShakeEase;
        }

        /// <summary> Every member at once, in declaration order. </summary>
        public ShakeKey(float intensity, float speed,
            int frame, EaseType ease = DefaultShakeEase) : base(frame, ease)
        {
            Intensity = intensity;
            Speed = speed;
            IntensityX = 1f;
            IntensityY = 1f;
        }

        /// <summary> Every member at once, in declaration order. </summary>
        public ShakeKey(float intensity, float speed, float intensityX, float intensityY,
            int frame, EaseType ease = DefaultShakeEase) : base(frame, ease)
        {
            Intensity = intensity;
            Speed = speed;
            IntensityX = intensityX;
            IntensityY = intensityY;
        }
    }
}
