using EntityControl;
using SkillSystem;

namespace SystemSkills
{
    public class SkillObjectHealth : EntityHealthController
    {
        protected override void DoDeathSequence()
        {
            SkillObjectTimeEcho timeEcho = GetComponent<SkillObjectTimeEcho>();
            timeEcho.HandleEchoDeath();
        }
    }
}