using Town.Characters;
using UnityEngine;
using UnityEngine.UI;

namespace Town
{
    [RequireComponent(typeof(Text))]
    public sealed class CharacterActivityDisplay : MonoBehaviour
    {
        [SerializeField] private Character person;
        private Text label;
        private PersonActivity? displayedActivity;

        private void Awake()
        {
            label = GetComponent<Text>();
            if (!label.font || !label.font.HasCharacter('垦'))
                label.font = Font.CreateDynamicFontFromOSFont(new[] {
                    "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "Droid Sans Fallback", "Arial"
                }, label.fontSize);
        }

        private void LateUpdate()
        {
            var activity = person ? person.Activity : PersonActivity.Idle;
            if (displayedActivity == activity) return;
            displayedActivity = activity;
            var work = activity switch {
                PersonActivity.Reclaiming => "开垦",
                PersonActivity.Sowing => "播种",
                PersonActivity.Harvesting => "收割",
                PersonActivity.Sleeping => "睡觉",
                _ => "空闲"
            };
            label.text = work;
        }
    }
}
