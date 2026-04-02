using ChronoArkMod;
namespace Komachi
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 缴械
		/// 行动后解除。
		/// </summary>
        public static string Buff_B_Komachi_1 = "B_Komachi_1";
		/// <summary>
		/// 入木三分
		/// 造成的伤害增加&a%。
		/// 每次有角色解除减益或受到超过层数上限的减益时，额外增加5%。
		/// </summary>
        public static string Buff_B_Komachi_3 = "B_Komachi_3";
		/// <summary>
		/// 无间
		/// &stun
		/// 回合结束时解除。
		/// 该角色行动后，该减益获得无法行动效果。（如果该减益导致该敌人跳过了行动，解除后获得6层干扰抗性）
		/// </summary>
        public static string Buff_B_Komachi_4 = "B_Komachi_4";
		/// <summary>
		/// 流离飞散的魂灵
		/// 受击后，治疗攻击者&a点体力值（30%攻击力）并解除1层。
		/// 解除时，每层受到&a点痛苦伤害（30%攻击力）。
		/// </summary>
        public static string Buff_B_Komachi_6 = "B_Komachi_6";
		/// <summary>
		/// 死神之眼
		/// 攻击敌人时，根据敌人的已损失血量的百分比，增加造成的伤害（最多100%）。
		/// </summary>
        public static string Buff_B_Komachi_7 = "B_Komachi_7";
		/// <summary>
		/// 距离
		/// 当前距离：&a
		/// 当前不计入距离的技能有：&b
		/// </summary>
        public static string Buff_B_Komachi_P = "B_Komachi_P";
		/// <summary>
		/// 被命中
		/// </summary>
        public static string Buff_B_Komachi_P_0 = "B_Komachi_P_0";
		/// <summary>
		/// 无惑而生的人灵
		/// （基于攻击力的100%）
		/// 受击后解除。
		/// 解除时，在手中生成1张灵符「无惑而生的人灵」。
		/// </summary>
        public static string Buff_B_Komachi_P_T_0 = "B_Komachi_P_T_0";
		/// <summary>
		/// 上天无路的地缚灵
		/// （基于攻击力的100%）
		/// 受击后解除。
		/// 解除时，在手中生成1张灵符「上天无路的地缚灵」。
		/// </summary>
        public static string Buff_B_Komachi_P_T_1 = "B_Komachi_P_T_1";
		/// <summary>
		/// 懒惰而生的浮游灵
		/// （基于攻击力的100%）
		/// 受击后解除。
		/// 解除时，在手中生成1张灵符「懒惰而生的浮游灵」。
		/// </summary>
        public static string Buff_B_Komachi_P_T_2 = "B_Komachi_P_T_2";
		/// <summary>
		/// 寂寞之人的紧缚灵
		/// （基于攻击力的100%）
		/// 受击后解除。
		/// 解除时，在手中生成1张灵符「寂寞之人的紧缚灵」。
		/// </summary>
        public static string Buff_B_Komachi_P_T_3 = "B_Komachi_P_T_3";
		/// <summary>
		/// 教父
		/// 所有目标每次解除减益或受到超过层数上限的减益时：
		/// 如果是友军，受到相当于施加者30%攻击力的治疗；
		/// 如果是敌人，受到相当于施加者30%攻击力的痛苦伤害。
		/// “浓烈的北方威士忌和杏仁利口酒混合，非常古典的调酒。口感也相当硬汉，普通的妖怪应付不来。”
		/// </summary>
        public static string Item_Passive_Equip_Komachi_Whisky = "Equip_Komachi_Whisky";
		/// <summary>
		/// 小野塚小町
		/// Passive:
		/// 操纵距离程度的能力——根据手中的技能数赋予自身<color=#FF1493>距离</color>。
		/// 自身的技能在特定的<color=#FF1493>距离</color>使用时，会产生更加强大的效果。
		/// 滥用职权的死神——使用技能命中敌人后，如果是本回合第1次命中，向其施加1种随机怨灵减益。
		/// </summary>
        public static string Character_Komachi = "Komachi";
		/// <summary>
		/// 距离X~Y
		/// 当自身的距离位于X与Y之间时（包括X和Y），触发后续的额外效果。
		/// </summary>
        public static string SkillKeyword_Komachi_Distance = "Komachi_Distance";
		/// <summary>
		/// 本回合内，在计算距离时，额外视为处于该技能消耗的费用的2倍的距离。
		/// </summary>
        public static string SkillExtended_SE_Komachi_0 = "SE_Komachi_0";
		/// <summary>
		/// <color=#FF1493>距离0~5</color>：抽取1个技能；<color=#FF1493>距离6~10</color>：恢复1点法力值。
		/// </summary>
        public static string SkillExtended_SE_Komachi_1 = "SE_Komachi_1";
        public static string SkillEffect_SE_S_S_Komachi_3 = "SE_S_S_Komachi_3";
        public static string SkillEffect_SE_S_S_Komachi_7 = "SE_S_S_Komachi_7";
        public static string SkillEffect_SE_T_S_Komachi_0 = "SE_T_S_Komachi_0";
        public static string SkillEffect_SE_T_S_Komachi_1 = "SE_T_S_Komachi_1";
        public static string SkillEffect_SE_T_S_Komachi_2 = "SE_T_S_Komachi_2";
        public static string SkillEffect_SE_T_S_Komachi_3 = "SE_T_S_Komachi_3";
        public static string SkillEffect_SE_T_S_Komachi_4 = "SE_T_S_Komachi_4";
        public static string SkillEffect_SE_T_S_Komachi_5 = "SE_T_S_Komachi_5";
        public static string SkillEffect_SE_T_S_Komachi_6 = "SE_T_S_Komachi_6";
        public static string SkillEffect_SE_T_S_Komachi_6_0 = "SE_T_S_Komachi_6_0";
        public static string SkillEffect_SE_T_S_Komachi_P_0 = "SE_T_S_Komachi_P_0";
        public static string SkillEffect_SE_T_S_Komachi_P_1 = "SE_T_S_Komachi_P_1";
        public static string SkillEffect_SE_T_S_Komachi_P_2 = "SE_T_S_Komachi_P_2";
        public static string SkillEffect_SE_T_S_Komachi_P_3 = "SE_T_S_Komachi_P_3";
        public static string SkillEffect_SE_T_S_Komachi_R_1 = "SE_T_S_Komachi_R_1";
		/// <summary>
		/// 镰刃斩击
		/// <color=#FF1493>距离4~6</color>：拥有倒计时1。使用时，向指向的目标施加随机怨灵减益；释放后，将1张镰刃斩击加入手牌，附带1回合后弃牌与放逐。
		/// </summary>
        public static string Skill_S_Komachi_0 = "S_Komachi_0";
		/// <summary>
		/// 镰符「死神的大镰」
		/// </summary>
        public static string Skill_S_Komachi_0_Ex = "S_Komachi_0_Ex";
		/// <summary>
		/// 反击架势
		/// 同时攻击所有行动倒计时为0或1的敌人。
		/// <color=#FF1493>距离0~3</color>：该技能在手中，敌人进行攻击时，可以选择支付相当于该技能消耗的法力值（不计入过载），对其释放该技能（不产生过载）。
		/// </summary>
        public static string Skill_S_Komachi_1 = "S_Komachi_1";
		/// <summary>
		/// 镰符反击
		/// 支付法力值，释放镰符「死出之风」。
		/// </summary>
        public static string Skill_S_Komachi_1_0 = "S_Komachi_1_0";
		/// <summary>
		/// 按兵不动
		/// </summary>
        public static string Skill_S_Komachi_1_1 = "S_Komachi_1_1";
		/// <summary>
		/// 镰符「死出之风」
		/// </summary>
        public static string Skill_S_Komachi_1_Ex = "S_Komachi_1_Ex";
		/// <summary>
		/// 镰符「催命体验版」
		/// 将该技能的倒计时调整至当前最远的距离。
		/// 此技能倒计时期间，额外视为处于该技能倒计时的距离，并且自身使用技能命中敌人后，使该技能的倒计时减少1点并额外对其追加释放1次镰符「催命体验版」。
		/// </summary>
        public static string Skill_S_Komachi_2 = "S_Komachi_2";
		/// <summary>
		/// 斩断留念之镰
		/// 指向没有行动倒计时的敌人时，自身最大的距离每有1点，额外造成攻击力20%的伤害。
		/// <color=#FF1493>距离8~10</color>：当此技能的暴击率超过100%时，技能伤害按照超出的暴击率百分比增加。
		/// </summary>
        public static string Skill_S_Komachi_3 = "S_Komachi_3";
		/// <summary>
		/// 死符「区别死者的镰刀」
		/// </summary>
        public static string Skill_S_Komachi_3_Ex = "S_Komachi_3_Ex";
		/// <summary>
		/// 无间之道
		/// <color=#FF1493>距离3~5</color>：指向所有敌人。
		/// </summary>
        public static string Skill_S_Komachi_4 = "S_Komachi_4";
		/// <summary>
		/// 地狱「无间之狭间」
		/// </summary>
        public static string Skill_S_Komachi_4_Ex = "S_Komachi_4_Ex";
		/// <summary>
		/// 舟符「宛若河流般」
		/// 如果仅有1个目标，额外造成&a点伤害（攻击力的50%）。
		/// <color=#FF1493>距离5~8</color>：向命中的所有敌人施加随机怨灵减益。
		/// </summary>
        public static string Skill_S_Komachi_5 = "S_Komachi_5";
		/// <summary>
		/// 死歌「八重雾中渡」
		/// </summary>
        public static string Skill_S_Komachi_5_Ex = "S_Komachi_5_Ex";
		/// <summary>
		/// 离魂之镰
		/// 进行X次追加攻击，每次造成&b点伤害（攻击力的30%）。
		/// 这个技能握在手中时，每次有角色解除减益或受到超过层数上限的减益时，使X的值增加1点。
		/// 当前X的值为：&a。
		/// <color=#FF1493>距离1~3</color>：每次追击都会向敌人施加1层减益[流离飞散的魂灵]。
		/// </summary>
        public static string Skill_S_Komachi_6 = "S_Komachi_6";
		/// <summary>
		/// 怨灵追击
		/// </summary>
        public static string Skill_S_Komachi_6_0 = "S_Komachi_6_0";
		/// <summary>
		/// 魂符「生魂流离的镰刀」
		/// </summary>
        public static string Skill_S_Komachi_6_Ex = "S_Komachi_6_Ex";
		/// <summary>
		/// 死价「Price of Life」
		/// 造成等于目标当前生命值的痛苦伤害，并获得造成伤害量10倍的金币。
		/// </summary>
        public static string Skill_S_Komachi_7 = "S_Komachi_7";
		/// <summary>
		/// 灵符「到处都是的浮游灵」
		/// 向手中置入2张灵符「懒惰而生的浮游灵」。
		/// <color=#FF1493>距离0~4</color>：额外向手中置入1张灵符「懒惰而生的浮游灵」。
		/// </summary>
        public static string Skill_S_Komachi_8 = "S_Komachi_8";
		/// <summary>
		/// 恨符「充满留恋的紧缚灵」
		/// </summary>
        public static string Skill_S_Komachi_8_Ex = "S_Komachi_8_Ex";
		/// <summary>
		/// 魂符「魂之游戏」
		/// 抽取2个技能。
		/// 如果小町存活，往手中置入1张随机怨灵技能。
		/// </summary>
        public static string Skill_S_Komachi_Lucy_0 = "S_Komachi_Lucy_0";
		/// <summary>
		/// 投钱「隔夜钱」
		/// 抽取2个技能。
		/// 消耗200金币，对指向的敌人造成20点伤害并获得20金币。（消耗的金币将于战斗结束时返还）
		/// </summary>
        public static string Skill_S_Komachi_Lucy_1 = "S_Komachi_Lucy_1";
		/// <summary>
		/// 灵符「无惑而生的人灵」
		/// </summary>
        public static string Skill_S_Komachi_P_0 = "S_Komachi_P_0";
		/// <summary>
		/// 灵符「上天无路的地缚灵」
		/// </summary>
        public static string Skill_S_Komachi_P_1 = "S_Komachi_P_1";
		/// <summary>
		/// 灵符「懒惰而生的浮游灵」
		/// </summary>
        public static string Skill_S_Komachi_P_2 = "S_Komachi_P_2";
		/// <summary>
		/// 灵符「寂寞之人的紧缚灵」
		/// </summary>
        public static string Skill_S_Komachi_P_3 = "S_Komachi_P_3";
		/// <summary>
		/// 换命「不惜身命，可惜身命」
		/// 无法使用。
		/// <color=#FF1493>距离0~4</color>：可以使用。
		/// 将自身的体力极限恢复至最大体力值，交换自身与敌人的生命值百分比。
		/// </summary>
        public static string Skill_S_Komachi_R_0 = "S_Komachi_R_0";
		/// <summary>
		/// 断魂之镰
		/// <color=#FF1493>距离0~5</color>：额外造成相当于目标已损失生命值20%的伤害（最大不超过自身攻击力的800%）。
		/// <color=#FF1493>距离6~10</color>：额外造成相当于目标当前生命值20%的伤害（最大不超过自身攻击力的800%）。
		/// </summary>
        public static string Skill_S_Komachi_R_1 = "S_Komachi_R_1";
		/// <summary>
		/// 薄命「余命无几许」
		/// </summary>
        public static string Skill_S_Komachi_R_1_0 = "S_Komachi_R_1_0";
		/// <summary>
		/// 脱魂的仪式
		/// 抽取1个技能。
		/// 本场战斗中，在计算距离时，被选择的技能及其同名的技能，可以不计入距离。
		/// </summary>
        public static string Skill_S_Komachi_R_2 = "S_Komachi_R_2";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// 행동할 수 없습니다.
		/// English:
		/// Cannot take action.
		/// Japanese:
		/// 行動できない。
		/// Chinese:
		/// 无法行动。
		/// Chinese-TW:
		/// 無法行動。
		/// </summary>
        public static string Stun => ModManager.getModInfo("Komachi").localizationInfo.SystemLocalizationUpdate("Stun");

    }
}