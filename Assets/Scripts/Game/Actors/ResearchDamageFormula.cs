namespace Monialab.Game
{
    /// <summary>
    /// 개체(생물)를 조사할 때 일꾼이 받는 데미지 계산.
    /// 일꾼의 능력치가 개체보다 모자란 만큼 데미지가 되고, 차이가 클수록 데미지도 커진다(차이 1당 1).
    ///   체력 데미지: 인지 + 교감이 모자란 만큼
    ///   정신 데미지: 인지 + 지식이 모자란 만큼
    /// 일꾼 쪽이 같거나 높은 능력치는 데미지에 들어가지 않는다(다른 능력치의 부족분을 메우지 않는다).
    /// </summary>
    public static class ResearchDamageFormula
    {
        public static int HealthDamage(ResearchStats actor, ResearchStats subject)
        {
            return Shortfall(actor.Cognition, subject.Cognition) + Shortfall(actor.Empathy, subject.Empathy);
        }

        public static int MentalDamage(ResearchStats actor, ResearchStats subject)
        {
            return Shortfall(actor.Cognition, subject.Cognition) + Shortfall(actor.Knowledge, subject.Knowledge);
        }

        private static int Shortfall(int actorValue, int subjectValue)
        {
            return subjectValue > actorValue ? subjectValue - actorValue : 0;
        }
    }
}
