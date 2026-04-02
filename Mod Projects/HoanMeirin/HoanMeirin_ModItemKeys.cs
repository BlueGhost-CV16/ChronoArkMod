using ChronoArkMod;
namespace HoanMeirin
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 虎劲
		/// 使用自身的攻击/治疗技能后解除1层。
		/// </summary>
        public static string Buff_B_HoanMeirin_0_S = "B_HoanMeirin_0_S";
		/// <summary>
		/// 闪避率增加！
		/// </summary>
        public static string Buff_B_HoanMeirin_0_T = "B_HoanMeirin_0_T";
		/// <summary>
		/// 地转
		/// </summary>
        public static string Buff_B_HoanMeirin_10_S = "B_HoanMeirin_10_S";
		/// <summary>
		/// 震星
		/// </summary>
        public static string Buff_B_HoanMeirin_10_T = "B_HoanMeirin_10_T";
		/// <summary>
		/// 蓄势
		/// </summary>
        public static string Buff_B_HoanMeirin_3_S = "B_HoanMeirin_3_S";
		/// <summary>
		/// 震气
		/// </summary>
        public static string Buff_B_HoanMeirin_5_T = "B_HoanMeirin_5_T";
		/// <summary>
		/// 措手不及
		/// 行动后解除。
		/// </summary>
        public static string Buff_B_HoanMeirin_6_0_T = "B_HoanMeirin_6_0_T";
		/// <summary>
		/// 「华想梦葛」
		/// 如果自身处于<color=#D1EEEE>沉睡</color>状态，每当敌人瞄准友军时，<b>抢先在敌人行动前</b>攻击，对其进行该增益层数次数的&a（40%攻击力）点伤害的反击（附带命中率降低）。
		/// 如果这次攻击瞄准的目标不包括自身，转为进行该增益层数次数的&b（70%攻击力）点伤害的反击。
		/// </summary>
        public static string Buff_B_HoanMeirin_6_S = "B_HoanMeirin_6_S";
		/// <summary>
		/// 梦乡
		/// <color=#D1EEEE>沉睡</color>将要解除时，改为解除1层该增益。
		/// </summary>
        public static string Buff_B_HoanMeirin_6_T = "B_HoanMeirin_6_T";
		/// <summary>
		/// 震地
		/// </summary>
        public static string Buff_B_HoanMeirin_7_0_T = "B_HoanMeirin_7_0_T";
		/// <summary>
		/// 幻影步
		/// 闪避下一次攻击。
		/// </summary>
        public static string Buff_B_HoanMeirin_8_S = "B_HoanMeirin_8_S";
		/// <summary>
		/// 飞花落叶
		/// 如果自身不是红美铃，使红美铃被动中的[连环击]失效，并使自身获得被动[连环击]。
		/// </summary>
        public static string Buff_B_HoanMeirin_9_S = "B_HoanMeirin_9_S";
		/// <summary>
		/// 星影圆舞
		/// 自身触发的[连环击]的命中率提升100%，附带致命。
		/// </summary>
        public static string Buff_B_HoanMeirin_9_T = "B_HoanMeirin_9_T";
		/// <summary>
		/// 龙星-治疗！
		/// 下一个自身使用的治疗技能治疗量增加30%。
		/// 触发后解除。
		/// </summary>
        public static string Buff_B_HoanMeirin_DragonStar_0_S = "B_HoanMeirin_DragonStar_0_S";
		/// <summary>
		/// 龙星-攻击！
		/// 下一个自身使用的攻击技能伤害量增加30%。
		/// 触发后解除。
		/// </summary>
        public static string Buff_B_HoanMeirin_DragonStar_1_S = "B_HoanMeirin_DragonStar_1_S";
		/// <summary>
		/// 散星
		/// 叠加到满层时对自身施加[散气]减益。
		/// </summary>
        public static string Buff_B_HoanMeirin_Knife = "B_HoanMeirin_Knife";
		/// <summary>
		/// 散气
		/// 受到暴击概率根据自身所带有的减益的“命中率减少”效果提升。
		/// 受到的暴击伤害根据自身所带有的减益的“回避率减少”效果提升。
		/// </summary>
        public static string Buff_B_HoanMeirin_Knife_0 = "B_HoanMeirin_Knife_0";
		/// <summary>
		/// 偷懒
		/// 自然解除时，恢复体力极限。
		/// 受到伤害后解除。
		/// </summary>
        public static string Buff_B_HoanMeirin_Komachi = "B_HoanMeirin_Komachi";
		/// <summary>
		/// <color=#D1EEEE>沉睡</color>
		/// 无法行动。
		/// 受到伤害后解除。
		/// </summary>
        public static string Buff_B_HoanMeirin_P = "B_HoanMeirin_P";
		/// <summary>
		/// 猛虎内劲
		/// 每回合开始时，获得1层虎劲。
		/// </summary>
        public static string Buff_B_HoanMeirin_R_1_S = "B_HoanMeirin_R_1_S";
		/// <summary>
		/// 霸体
		/// </summary>
        public static string Buff_B_HoanMeirin_R_2_0_S = "B_HoanMeirin_R_2_0_S";
		/// <summary>
		/// 以柔克刚
		/// </summary>
        public static string Buff_B_HoanMeirin_R_2_S = "B_HoanMeirin_R_2_S";
		/// <summary>
		/// 无敌
		/// 受到伤害变为0。
		/// </summary>
        public static string Buff_B_HoanMeirin_R_3_0_S = "B_HoanMeirin_R_3_0_S";
		/// <summary>
		/// 符卡使用中
		/// 无法行动。
		/// </summary>
        public static string Buff_B_HoanMeirin_R_3_S = "B_HoanMeirin_R_3_S";
		/// <summary>
		/// <color=#EE3B3B>蓄势</color>
		/// 按下回合结束时，若该技能位于手中，并且本回合内，自身未使用过攻击技能，则会激活后续的强化（无特殊说明，同一张卡的<color=#EE3B3B>蓄势</color>不会重复触发）。
		/// </summary>
        public static string SkillKeyword_Charged = "Charged";
		/// <summary>
		/// 红美铃
		/// Passive:
		/// <b><color=#D1EEEE>沉睡</color>的门卫</b>-战斗开始时，陷入[<color=#D1EEEE>沉睡</color>]并优先抽取一个自身的技能。
		/// 回合开始时，如果上一个回合内自身使用过手中的攻击技能，陷入[<color=#D1EEEE>沉睡</color>]；如果此时已经处于<color=#D1EEEE>沉睡</color>状态，延长1回合<color=#D1EEEE>沉睡</color>时间。
		/// （<color=#D1EEEE>沉睡</color>：闪避率+15%，持续1回合，无法行动，受到伤害后解除）
		/// <b>连环击</b>-红美铃闪避后或造成暴击伤害时，会进行一次追加攻击（25%攻击力）（基于暴击率和闪避率小幅提升伤害值）（不会重复触发）。
		/// </summary>
        public static string Character_HoanMeirin = "HoanMeirin";
		/// <summary>
		/// <color=#F8F8FF>龙星</color>
		/// 造成暴击伤害后，使自身下一个使用的治疗技能的治疗量增加50%。
		/// 造成暴击治疗后，使自身下一个使用的攻击技能的伤害量增加50%。
		/// <color=#919191>-神秘的银质五角星，仿佛蕴含着龙的力量。</color>
		/// </summary>
        public static string Item_Equip_HoanMeirin_DragonStar = "HoanMeirin_DragonStar";
		/// <summary>
		/// 赝品-<color=#F8F8FF>龙星</color>匕首
		/// 成功闪避后反击攻击者（50%攻击力）。
		/// <color=#919191>-仿照着真品-龙星匕首做出的赝品。虽然是赝品，但也拥有着与真品相媲美的质量。</color>
		/// </summary>
        public static string Item_Equip_HoanMeirin_DragonStarKnife = "HoanMeirin_DragonStarKnife";
		/// <summary>
		/// 真品-<color=#FFD700>龙星</color>匕首
		/// 成功闪避后以60%攻击力反击攻击者并给予敌人命中率降低10%（<sprite=0>150%）的[散星]减益，持续4回合，最多叠加3层。
		/// <color=#919191>-镶嵌着金色五角星的匕首，散发出神秘的色泽，拥有一击必杀的力量。</color>
		/// </summary>
        public static string Item_Equip_HoanMeirin_DragonStarKnife_0 = "HoanMeirin_DragonStarKnife_0";
        public static string ImageDatas_HoanMeirin_Image0 = "HoanMeirin_Image0";
        public static string ImageDatas_HoanMeirin_Image1 = "HoanMeirin_Image1";
		/// <summary>
		/// 使目标陷入<color=#D1EEEE>沉睡</color>，并优先抽取其的一个技能。
		/// <sprite name="비용1"><sprite name="이상">，单体治疗技能
		/// </summary>
        public static string SkillExtended_SE_HoanMeirin_0 = "SE_HoanMeirin_0";
		/// <summary>
		/// <color=#EE3B3B>蓄势</color>：恢复1点法力值，并优先抽取自身的一个技能。
		/// <sprite name="비용1"><sprite name="이상">
		/// </summary>
        public static string SkillExtended_SE_HoanMeirin_1 = "SE_HoanMeirin_1";
		/// <summary>
		/// 龙星-治疗！
		/// </summary>
        public static string SkillExtended_SE_HoanMeirin_DragonStar_0_S = "SE_HoanMeirin_DragonStar_0_S";
		/// <summary>
		/// 龙星-攻击！
		/// </summary>
        public static string SkillExtended_SE_HoanMeirin_DragonStar_1_S = "SE_HoanMeirin_DragonStar_1_S";
        public static string SkillEffect_SE_S_S_HoanMeirin_3 = "SE_S_S_HoanMeirin_3";
        public static string SkillEffect_SE_T_S_HoanMeirin_0 = "SE_T_S_HoanMeirin_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_1 = "SE_T_S_HoanMeirin_1";
        public static string SkillEffect_SE_T_S_HoanMeirin_10 = "SE_T_S_HoanMeirin_10";
        public static string SkillEffect_SE_T_S_HoanMeirin_2 = "SE_T_S_HoanMeirin_2";
        public static string SkillEffect_SE_T_S_HoanMeirin_2_0 = "SE_T_S_HoanMeirin_2_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_4 = "SE_T_S_HoanMeirin_4";
        public static string SkillEffect_SE_T_S_HoanMeirin_4_0 = "SE_T_S_HoanMeirin_4_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_5 = "SE_T_S_HoanMeirin_5";
        public static string SkillEffect_SE_T_S_HoanMeirin_6 = "SE_T_S_HoanMeirin_6";
        public static string SkillEffect_SE_T_S_HoanMeirin_6_0 = "SE_T_S_HoanMeirin_6_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_6_1 = "SE_T_S_HoanMeirin_6_1";
        public static string SkillEffect_SE_T_S_HoanMeirin_7 = "SE_T_S_HoanMeirin_7";
        public static string SkillEffect_SE_T_S_HoanMeirin_8 = "SE_T_S_HoanMeirin_8";
        public static string SkillEffect_SE_T_S_HoanMeirin_9 = "SE_T_S_HoanMeirin_9";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_10 = "SE_T_S_HoanMeirin_Ex_10";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_1_0 = "SE_T_S_HoanMeirin_Ex_1_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_1_1 = "SE_T_S_HoanMeirin_Ex_1_1";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_4 = "SE_T_S_HoanMeirin_Ex_4";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_7 = "SE_T_S_HoanMeirin_Ex_7";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_8 = "SE_T_S_HoanMeirin_Ex_8";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_2 = "SE_T_S_HoanMeirin_Ex_R_2";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_2_0 = "SE_T_S_HoanMeirin_Ex_R_2_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_3_0 = "SE_T_S_HoanMeirin_Ex_R_3_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_3_0_0 = "SE_T_S_HoanMeirin_Ex_R_3_0_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_3_1 = "SE_T_S_HoanMeirin_Ex_R_3_1";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_3_2 = "SE_T_S_HoanMeirin_Ex_R_3_2";
        public static string SkillEffect_SE_T_S_HoanMeirin_Ex_R_3_3 = "SE_T_S_HoanMeirin_Ex_R_3_3";
        public static string SkillEffect_SE_T_S_HoanMeirin_Knife = "SE_T_S_HoanMeirin_Knife";
        public static string SkillEffect_SE_T_S_HoanMeirin_Knife_0 = "SE_T_S_HoanMeirin_Knife_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_LucyD = "SE_T_S_HoanMeirin_LucyD";
        public static string SkillEffect_SE_T_S_HoanMeirin_P = "SE_T_S_HoanMeirin_P";
        public static string SkillEffect_SE_T_S_HoanMeirin_P_0 = "SE_T_S_HoanMeirin_P_0";
        public static string SkillEffect_SE_T_S_HoanMeirin_R_1 = "SE_T_S_HoanMeirin_R_1";
        public static string SkillEffect_SE_T_S_HoanMeirin_R_2 = "SE_T_S_HoanMeirin_R_2";
        public static string SkillEffect_SE_T_S_HoanMeirin_R_3 = "SE_T_S_HoanMeirin_R_3";
		/// <summary>
		/// 虎劲
		/// <color=#EE3B3B>蓄势</color>：优先抽取一个目标的技能，并额外给予1层[虎劲]与[闪避率增加]。
		/// </summary>
        public static string Skill_S_HoanMeirin_0 = "S_HoanMeirin_0";
		/// <summary>
		/// 彩雨
		/// 如果只有一个目标，必定暴击。
		/// <color=#EE3B3B>蓄势</color>：将该技能变为未<color=#EE3B3B>蓄势</color>状态，并升级为彩符「彩光风铃」。
		/// </summary>
        public static string Skill_S_HoanMeirin_1 = "S_HoanMeirin_1";
		/// <summary>
		/// 气符「星脉弹」
		/// 该技能只能在<color=#D1EEEE>沉睡</color>状态下使用。
		/// 如果暴击，额外施加一层[震星]。
		/// 倒计时期间敌人行动倒计时变为0时，向其施放气符「星脉弹」。
		/// <color=#EE3B3B>蓄势</color>：升级为星气「星脉地转弹」。
		/// </summary>
        public static string Skill_S_HoanMeirin_10 = "S_HoanMeirin_10";
		/// <summary>
		/// 红寸劲
		/// 如果暴击，根据造成的伤害的一半进行1次追加攻击。
		/// <color=#EE3B3B>蓄势</color>：获得致命，无视嘲讽与基础暴击率+10%。
		/// </summary>
        public static string Skill_S_HoanMeirin_2 = "S_HoanMeirin_2";
		/// <summary>
		/// 红寸劲
		/// </summary>
        public static string Skill_S_HoanMeirin_2_0 = "S_HoanMeirin_2_0";
		/// <summary>
		/// 螺光步
		/// 该技能可在无法行动下使用。
		/// 无法指向露西技能。
		/// 如果手中没有自己的技能，抽取一个自己的技能（牌库没有则不抽取）。
		/// 使指向的技能费用消耗降低1点，可以在无法行动状态下使用。如果指向的技能可以触发<color=#EE3B3B>蓄势</color>，触发指向技能的<color=#EE3B3B>蓄势</color>。
		/// </summary>
        public static string Skill_S_HoanMeirin_3 = "S_HoanMeirin_3";
		/// <summary>
		/// 烈虹拳
		/// 额外造成两次&a（25%攻击力）点伤害。
		/// 三次伤害中，如果造成了暴击，以倒计时1的形式释放烈虹拳-里拳。
		/// <color=#EE3B3B>蓄势</color>：升级为虹符「烈虹真拳」。
		/// </summary>
        public static string Skill_S_HoanMeirin_4 = "S_HoanMeirin_4";
		/// <summary>
		/// 烈虹拳-里拳
		/// </summary>
        public static string Skill_S_HoanMeirin_4_0 = "S_HoanMeirin_4_0";
		/// <summary>
		/// 芳波
		/// 如果暴击，额外施加1层[震气]。
		/// <color=#EE3B3B>蓄势</color>：使用后增加一张[芳波]到手中，附带放逐与1回合后弃牌。
		/// </summary>
        public static string Skill_S_HoanMeirin_5 = "S_HoanMeirin_5";
		/// <summary>
		/// 幻符「华想梦葛」
		/// 该技能使用后陷入<color=#D1EEEE>沉睡</color>。
		/// <color=#EE3B3B>蓄势</color>：可以在<color=#D1EEEE>沉睡</color>状态下使用，如若此做，延长自身的<color=#D1EEEE>沉睡</color>1回合。额外获得一层[梦乡]。
		/// </summary>
        public static string Skill_S_HoanMeirin_6 = "S_HoanMeirin_6";
		/// <summary>
		/// <color=#D1EEEE>沉睡</color>反击
		/// </summary>
        public static string Skill_S_HoanMeirin_6_0 = "S_HoanMeirin_6_0";
		/// <summary>
		/// 普通反击
		/// </summary>
        public static string Skill_S_HoanMeirin_6_1 = "S_HoanMeirin_6_1";
		/// <summary>
		/// 黄震脚
		/// 如果暴击，延长目标所有弱化减益1回合并额外施加[眩晕]。
		/// <color=#EE3B3B>蓄势</color>：升级为彩华「虹色太极拳」。
		/// </summary>
        public static string Skill_S_HoanMeirin_7 = "S_HoanMeirin_7";
		/// <summary>
		/// 幻影步法
		/// 该技能只能在<color=#D1EEEE>沉睡</color>状态下使用。
		/// 抽取一个自己的技能。（牌库没有则不抽取）
		/// <color=#EE3B3B>蓄势</color>：将该技能变为未<color=#EE3B3B>蓄势</color>状态，并变为幻影连携。
		/// </summary>
        public static string Skill_S_HoanMeirin_8 = "S_HoanMeirin_8";
		/// <summary>
		/// 华符「幻影阵」
		/// 常态只会施加[飞花落叶]。
		/// <color=#EE3B3B>蓄势</color>：额外施加[星影圆舞]并优先抽取目标的一个技能。
		/// </summary>
        public static string Skill_S_HoanMeirin_9 = "S_HoanMeirin_9";
		/// <summary>
		/// 星气「星脉地转弹」
		/// 该技能可以在无法行动状态下使用。
		/// 如果暴击，额外施加一层[震星]。
		/// 倒计时期间敌人行动倒计时变为0时，向其施放星气「星脉地转弹」。
		/// 命中时，敌人身上每有1层[震星]，自身获得1层[地转]。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_10 = "S_HoanMeirin_Ex_10";
		/// <summary>
		/// 彩符「彩光风铃」
		/// 如果只有一个目标，必定暴击。
		/// 如果暴击，重复释放一次。
		/// <color=#EE3B3B>蓄势</color>：升级为极彩「彩光乱舞」。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_1_0 = "S_HoanMeirin_Ex_1_0";
		/// <summary>
		/// 极彩「彩光乱舞」
		/// 如果只有一个目标，必定暴击。
		/// 如果暴击，重复释放两次。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_1_1 = "S_HoanMeirin_Ex_1_1";
		/// <summary>
		/// 虹符「烈虹真拳」
		/// 额外造成四次&a（40%攻击力）点伤害。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_4 = "S_HoanMeirin_Ex_4";
		/// <summary>
		/// 彩华「虹色太极拳」
		/// 如果暴击，延长目标所有弱化减益2回合并额外施加[眩晕]。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_7 = "S_HoanMeirin_Ex_7";
		/// <summary>
		/// 幻影连携
		/// 由自身重复释放最后一个出手的技能（不包括无法战斗的友方技能、露西技能、稀有技能与幻影连携）。
		/// <color=#EE3B3B>蓄势</color>：将该技能变为未<color=#EE3B3B>蓄势</color>状态，并变为幻影步法。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_8 = "S_HoanMeirin_Ex_8";
		/// <summary>
		/// 华符「彩光莲华掌」
		/// 基于暴击率与闪避率以及本场战斗激活的<color=#EE3B3B>蓄势</color>次数，进行一次&a点伤害的追加攻击。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_2 = "S_HoanMeirin_Ex_R_2";
		/// <summary>
		/// 华符「彩光莲华掌」
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_2_0 = "S_HoanMeirin_Ex_R_2_0";
		/// <summary>
		/// 击符「大鹏拳」
		/// 命中时以造成的伤害值追加一次攻击。
		/// <color=#EE3B3B>蓄势</color>：升级为炽击「大鹏坠击拳」。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_3_0 = "S_HoanMeirin_Ex_R_3_0";
		/// <summary>
		/// 击符「大鹏拳」
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_3_0_0 = "S_HoanMeirin_Ex_R_3_0_0";
		/// <summary>
		/// 炽击「大鹏坠击拳」
		/// 使用时立即给自身施加霸体，倒计时期间自身不可行动。
		/// 释放后以倒计时1的形式释放炽击「大鹏坠击拳」-铁山靠。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_3_1 = "S_HoanMeirin_Ex_R_3_1";
		/// <summary>
		/// 炽击「大鹏坠击拳」-铁山靠
		/// 该技能的基础伤害值基于炽击「大鹏坠击拳」。
		/// 倒计时期间不可行动并受到伤害变为0。
		/// 释放后以倒计时1的形式释放炽击「大鹏坠击拳」-冲天炮。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_3_2 = "S_HoanMeirin_Ex_R_3_2";
		/// <summary>
		/// 炽击「大鹏坠击拳」-冲天炮
		/// 该技能的基础伤害值基于炽击「大鹏坠击拳」-铁山靠。
		/// 倒计时期间不可行动并受到伤害变为0。
		/// 如果指向目标的体力值不足20%，将目标体力值变为0。
		/// </summary>
        public static string Skill_S_HoanMeirin_Ex_R_3_3 = "S_HoanMeirin_Ex_R_3_3";
		/// <summary>
		/// 反击
		/// </summary>
        public static string Skill_S_HoanMeirin_Knife = "S_HoanMeirin_Knife";
		/// <summary>
		/// 强力反击
		/// </summary>
        public static string Skill_S_HoanMeirin_Knife_0 = "S_HoanMeirin_Knife_0";
		/// <summary>
		/// 摸 鱼 时 间 到 ！
		/// 选择一个效果触发：
		/// -使指向的目标获得<color=#D1EEEE>沉睡</color>，并优先抽取其的3个技能。
		/// -使指向的目标获得偷懒，并恢复4点法力值。
		/// </summary>
        public static string Skill_S_HoanMeirin_LucyD = "S_HoanMeirin_LucyD";
		/// <summary>
		/// 偷懒
		/// 使红美铃获得<color=#D1EEEE>沉睡</color>，并优先抽取其的3个技能。
		/// 使小町获得偷懒，并恢复4点法力值。
		/// <color=#919191>我们是！偷懒同盟！</color>
		/// </summary>
        public static string Skill_S_HoanMeirin_LucyD_EX = "S_HoanMeirin_LucyD_EX";
		/// <summary>
		/// 小憩
		/// 使指向的目标获得<color=#D1EEEE>沉睡</color>，并优先抽取其的3个技能。
		/// <color=#919191>这么好的天气，真是令人犯困。稍微小睡一下，也是没事的吧~</color>
		/// </summary>
        public static string Skill_S_HoanMeirin_LucyD_H = "S_HoanMeirin_LucyD_H";
		/// <summary>
		/// 偷懒
		/// 使指向的目标获得偷懒，并恢复4点法力值。
		/// <color=#919191>啊~好好吃~果然明天也要继续去光顾那家夜雀的店吧~</color>
		/// </summary>
        public static string Skill_S_HoanMeirin_LucyD_K = "S_HoanMeirin_LucyD_K";
		/// <summary>
		/// 连环击
		/// </summary>
        public static string Skill_S_HoanMeirin_P = "S_HoanMeirin_P";
		/// <summary>
		/// 红魔馆的日常~
		/// <color=#919191>-醒醒！再打瞌睡我要扣你工资了！</COLOR>
		/// </summary>
        public static string Skill_S_HoanMeirin_P_0 = "S_HoanMeirin_P_0";
		/// <summary>
		/// 气符「猛虎内劲」
		/// 优先抽取一个目标的技能。
		/// </summary>
        public static string Skill_S_HoanMeirin_R_1 = "S_HoanMeirin_R_1";
		/// <summary>
		/// 水形太极拳
		/// 该技能可以在无法行动状态下使用。
		/// 倒计时期间，向所有友军施加霸体，并且倒计时期间每次敌人的行动倒计时归0时，使X增加1。
		/// 倒计时结束时，根据X的大小依次实现效果：
		/// 1及以上：向自身施加X层以柔克刚。
		/// 2及以上：对随机敌人进行X次&a点伤害的追加攻击（100%攻击力）。
		/// 3及以上：激活手中从上到下X个不同技能的<color=#EE3B3B>蓄势</color>。
		/// 4及以上：将一张华符「彩光莲华掌」加入手中，附带放逐。
		/// <color=#EE3B3B>蓄势</color>：将该技能变为未<color=#EE3B3B>蓄势</color>状态，并使X增加1。
		/// 当前的X值为：&b
		/// </summary>
        public static string Skill_S_HoanMeirin_R_2 = "S_HoanMeirin_R_2";
		/// <summary>
		/// 红炮
		/// <color=#EE3B3B>蓄势</color>：将该技能变为未<color=#EE3B3B>蓄势</color>状态，并升级为击符「大鹏拳」。
		/// </summary>
        public static string Skill_S_HoanMeirin_R_3 = "S_HoanMeirin_R_3";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// !!!
		/// English:
		/// !!!
		/// Japanese:
		/// !!!
		/// Chinese:
		/// ！！！
		/// Chinese-TW:
		/// ！！！
		/// </summary>
        public static string BattleDiaHoanMeirin_normal => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/HoanMeirin_normal");
		/// <summary>
		/// Korean:
		/// ZZZ...
		/// English:
		/// ZZZ...
		/// Japanese:
		/// ZZZ...
		/// Chinese:
		/// ZZZ……
		/// Chinese-TW:
		/// ZZZ……
		/// </summary>
        public static string BattleDiaHoanMeirin_sleep => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/HoanMeirin_sleep");
		/// <summary>
		/// Korean:
		/// ...
		/// English:
		/// ...
		/// Japanese:
		/// ...
		/// Chinese:
		/// ……
		/// Chinese-TW:
		/// ……
		/// </summary>
        public static string BattleDiaSakuyaDia => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/SakuyaDia");
		/// <summary>
		/// Korean:
		/// 회수 : 덱 맨 밑으로 배치 할 스킬을 선택하세요.
		/// English:
		/// Japanese:
		/// 回収:デッキの一番下に置くスキルを選択する
		/// Chinese:
		/// 回收：请选择置于牌库底的技能。
		/// Chinese-TW:
		/// </summary>
        public static string BattleDiaSunkedSkillDes => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes");
		/// <summary>
		/// Korean:
		/// 무슨!
		/// English:
		/// No way!?
		/// Japanese:
		/// そんな！ 
		/// Chinese:
		/// 怎么会！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_AllyND_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_AllyND_0");
		/// <summary>
		/// Korean:
		/// 이대로는 안되겠어……
		/// English:
		/// This isn't looking good...
		/// Japanese:
		/// このままじゃ駄目ね......。
		/// Chinese:
		/// 这样下去是不行的……
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_AllyND_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_AllyND_1");
		/// <summary>
		/// Korean:
		/// 거기까지다!
		/// English:
		/// Stop right there!
		/// Japanese:
		/// そこまでよ！
		/// Chinese:
		/// 到此为止！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Cri_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Cri_0");
		/// <summary>
		/// Korean:
		/// 이걸로 끝이야!
		/// English:
		/// This is the end!
		/// Japanese:
		/// これで終わりよ！
		/// Chinese:
		/// 这样就结束了！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Cri_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Cri_1");
		/// <summary>
		/// Korean:
		/// 이건 어때?
		/// English:
		/// How about this!
		/// Japanese:
		/// この一撃はどう？
		/// Chinese:
		/// 这一击怎么样呢？
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Cri_2 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Cri_2");
		/// <summary>
		/// Korean:
		/// 반격 개시!
		/// English:
		/// It's time to strike back!
		/// Japanese:
		/// 反撃開始！
		/// Chinese:
		/// 反击开始！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Healed_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Healed_0");
		/// <summary>
		/// Korean:
		/// 흐아암~~~졸려……
		/// English:
		/// Haa~~~ I'm sleepy...
		/// Japanese:
		/// はぁ〜〜〜眠い…。 
		/// Chinese:
		/// 哈~~~好困……
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Idle_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Idle_0");
		/// <summary>
		/// Korean:
		/// 어? 벌써 끝이야?
		/// English:
		/// Huh? Is it over already?
		/// Japanese:
		/// え？ もう終わりか？
		/// Chinese:
		/// 欸？已经结束了吗~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Kill_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Kill_0");
		/// <summary>
		/// Korean:
		/// 뭐, 이 정도지
		/// English:
		/// Well, that's just how it is.
		/// Japanese:
		/// まあ、こんなものね。
		/// Chinese:
		/// 嘛~也就这种程度吗~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Kill_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Kill_1");
		/// <summary>
		/// Korean:
		/// 아팟……배수의 진!
		/// English:
		/// Ouch... I'll fight to the end!
		/// Japanese:
		/// 痛い......背水の陣だ！
		/// Chinese:
		/// 好疼……背水阵！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_ND_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_ND_0");
		/// <summary>
		/// Korean:
		/// 아직아직 끝이 아니라고!
		/// English:
		/// It's not over yet!
		/// Japanese:
		/// まだまだ終わりじゃない！
		/// Chinese:
		/// 远远还没结束！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_ND_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_ND_1");
		/// <summary>
		/// Korean:
		/// 요괴던 인간이던 어떤 상대라도 막아주겠어!
		/// English:
		/// Youkai, Fairy, or whatever, I'll put a stop to anything that comes my way!
		/// Japanese:
		/// 妖怪だろうと妖精だろうと、どんな相手が来ても止めて見せるわ！
		/// Chinese:
		/// 不管是妖怪还是妖精，无论是谁我都会阻止的！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Start_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Start_0");
		/// <summary>
		/// Korean:
		/// 나한테 맡겨~
		/// English:
		/// Leave this to me.
		/// Japanese:
		/// 私に任せなさい。
		/// Chinese:
		/// 交给我吧~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Start_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Start_1");
		/// <summary>
		/// Korean:
		/// 자, 간다!
		/// English:
		/// Here we go!
		/// Japanese:
		/// さあ、行くわよ！ 
		/// Chinese:
		/// 那么——要上了！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Battle_Start_2 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Battle_Start_2");
		/// <summary>
		/// Korean:
		/// 준비가 중요하다고~
		/// English:
		/// It's important to make preparations.
		/// Japanese:
		/// 準備は大切ね。 
		/// Chinese:
		/// 准备是很重要的呢~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Field_GetItem_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Field_GetItem_0");
		/// <summary>
		/// Korean:
		/// 환상향의 새벽은 무척이나 아름다워~
		/// English:
		/// Gensokyo's sunrise is beautiful.
		/// Japanese:
		/// 幻想郷の夜明けは美しい。
		/// Chinese:
		/// 幻想乡的黎明，真美丽啊~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Field_Idle_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Field_Idle_0");
		/// <summary>
		/// Korean:
		/// 환상향은 정말 좋은 곳이야~
		/// English:
		/// Gensokyo's a great place, isn't it?
		/// Japanese:
		/// 幻想郷はいいところでしょう。
		/// Chinese:
		/// 幻想乡真是一个好地方啊~
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Field_Idle_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Field_Idle_1");
		/// <summary>
		/// Korean:
		/// 우웅……따뜻한 날만 되면 졸립네……
		/// English:
		/// Mmm~ Warm days make me sleepy...
		/// Japanese:
		/// いやー暖かい日は眠くなるなあ…。 
		/// Chinese:
		/// 呀……天气暖和的时候就开始困了……
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Field_Idle_2 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Field_Idle_2");
		/// <summary>
		/// Korean:
		/// 으응~그리운 맛이야
		/// English:
		/// Mm. What a nostalgic taste.
		/// Japanese:
		/// うーん、懐かしい味です。
		/// Chinese:
		/// 嗯~令人怀念的味道。
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_Field_Potion_P_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_Field_Potion_P_0");
		/// <summary>
		/// Korean:
		/// 그런 거였어……당신들은 바깥 세계에서 보낸 요괴들이야!
		/// English:
		/// I get it... You're youkai sent from the outside world aren't you!
		/// Japanese:
		/// 知っています......あなたたちは、外の世界から送り込まれた妖怪だと。
		/// Chinese:
		/// 我知道了……你们都是太岁星君派来的妖怪走狗吧！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_PharosLeader_0 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_PharosLeader_0");
		/// <summary>
		/// Korean:
		/// 어라! 여기는 어디지! 분명 요괴랑 싸우고 있었는데!
		/// English:
		/// Huh?! Where am I? Wasn't I fighting a youkai?
		/// Japanese:
		/// あれ！ここはどこ！私は妖怪と戦っていたはず？ 
		/// Chinese:
		/// 哇！这里是哪里！我不是在和太岁星君大战吗！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_PharosLeader_1 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_PharosLeader_1");
		/// <summary>
		/// Korean:
		/// 내가 이겼다, 요괴야! 내가 환상향을 지켰다!
		/// English:
		/// I did it! I've protected Gensokyo!
		/// Japanese:
		/// 勝ったのは私です！ これで幻想郷を守れた！
		/// Chinese:
		/// 是我赢了，太岁星君！这样就能守护好幻想乡了！
		/// Chinese-TW:
		/// </summary>
        public static string CharacterHoanMeirin_Text_PharosLeader_2 => ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("Character/HoanMeirin_Text_PharosLeader_2");

    }
}