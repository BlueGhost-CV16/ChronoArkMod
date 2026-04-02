using ChronoArkMod;
namespace Youmu
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 屏息凝神
		/// 叠到2层时，解除该增益。并且如果手中没有拔刀术，将一张拔刀术加入手牌。
		/// </summary>
        public static string Buff_B_Youmu_0 = "B_Youmu_0";
		/// <summary>
		/// 凭依之缚
		/// 成为半灵优先攻击的目标。
		/// </summary>
        public static string Buff_B_Youmu_1 = "B_Youmu_1";
		/// <summary>
		/// 反射下界斩
		/// 每当敌人瞄准友军时，<b>抢先在敌人行动前</b>攻击，对其进行该增益层数次数的&a（55%攻击力）点伤害的反击。
		/// </summary>
        public static string Buff_B_Youmu_10 = "B_Youmu_10";
		/// <summary>
		/// 协同攻击
		/// 使用自身的固定能力时，追加释放1次“半灵冲撞”（不会积攒符卡能量）。
		/// </summary>
        public static string Buff_B_Youmu_1_S = "B_Youmu_1_S";
		/// <summary>
		/// 聚精会神
		/// 生成拔刀斩时，解除1层该增益，并使生成的拔刀斩获得费用-1。
		/// </summary>
        public static string Buff_B_Youmu_2_S = "B_Youmu_2_S";
		/// <summary>
		/// 弦月就绪
		/// 连续释放弦月斩。
		/// </summary>
        public static string Buff_B_Youmu_4 = "B_Youmu_4";
		/// <summary>
		/// 「待宵反射卫星斩」
		/// 每当敌人瞄准友军时，<b>抢先在敌人行动前</b>攻击，对其进行该增益层数次数的&a（80%攻击力）点伤害的反击。
		/// 回合结束时，如果符卡层数为&b（该增益的层数）层及以上，消耗&b（该增益的层数）层符卡并延长1回合持续时间。
		/// </summary>
        public static string Buff_B_Youmu_Ex_10 = "B_Youmu_Ex_10";
		/// <summary>
		/// 恶魂
		/// 本回合内，每次发动“拔刀术”时，获得一次交换机会。
		/// </summary>
        public static string Buff_B_Youmu_Ex_LucyD_1 = "B_Youmu_Ex_LucyD_1";
		/// <summary>
		/// 魂魄「幽明求闻持聪明之法」
		/// 持续时间内，妖梦使用的所有非符卡技能都会以倒计时1的方式重复释放一次。
		/// 回合结束时解除。
		/// </summary>
        public static string Buff_B_Youmu_Ex_R_1 = "B_Youmu_Ex_R_1";
		/// <summary>
		/// 空观剑「六根清净斩」
		/// </summary>
        public static string Buff_B_Youmu_Ex_R_2_S = "B_Youmu_Ex_R_2_S";
		/// <summary>
		/// 破甲
		/// 受到的痛苦伤害根据自身所带有的减益的“防御力降低”效果提升。
		/// </summary>
        public static string Buff_B_Youmu_Hakurouken = "B_Youmu_Hakurouken";
		/// <summary>
		/// 白楼剑
		/// </summary>
        public static string Buff_B_Youmu_Hakurouken_T = "B_Youmu_Hakurouken_T";
		/// <summary>
		/// 保护结界
		/// 获得该减益时，如果该角色不是BOSS单位，并且有下一次行动，则取消下一次行动。
		/// 如果该单位是BOSS单位，改为获得持续1回合的冻结。
		/// 回合开始时解除。
		/// </summary>
        public static string Buff_B_Youmu_Limit = "B_Youmu_Limit";
		/// <summary>
		/// BOSS-防护结界
		/// 回合开始时解除。
		/// </summary>
        public static string Buff_B_Youmu_Limit_Boss = "B_Youmu_Limit_Boss";
		/// <summary>
		/// 符卡
		/// 符卡层数：&a
		/// 符卡能量：&b
		/// 部分卡牌可以消耗符卡层数进行强化。
		/// </summary>
        public static string Buff_B_Youmu_P = "B_Youmu_P";
		/// <summary>
		/// 符卡能量
		/// 叠加到4层时，解除该增益并获得1层符卡层数。
		/// </summary>
        public static string Buff_B_Youmu_P_0 = "B_Youmu_P_0";
		/// <summary>
		/// 受伤统计
		/// 统计是否受到妖梦的伤害。
		/// </summary>
        public static string Buff_B_Youmu_P_T = "B_Youmu_P_T";
		/// <summary>
		/// 楼观剑
		/// </summary>
        public static string Buff_B_Youmu_Roukanken_T = "B_Youmu_Roukanken_T";
		/// <summary>
		/// 魂符「幽明的苦轮」
		/// 接下来一次倒计时内，妖梦使用的所有非符卡技能都会以倒计时1的方式重复释放一次。
		/// 剩余倒计时：&a
		/// </summary>
        public static string Buff_B_Youmu_R_1 = "B_Youmu_R_1";
		/// <summary>
		/// 格挡成功
		/// 下回合开始时，将炯眼剑加入手中并解除该增益。
		/// </summary>
        public static string Buff_B_Youmu_R_2_Achieve = "B_Youmu_R_2_Achieve";
		/// <summary>
		/// 持刀格挡
		/// 无法行动。
		/// </summary>
        public static string Buff_B_Youmu_R_2_S = "B_Youmu_R_2_S";
		/// <summary>
		/// 格挡架势
		/// </summary>
        public static string Buff_B_Youmu_R_2_T = "B_Youmu_R_2_T";
		/// <summary>
		/// <color=red>「流 刃 似 火」</color>
		/// 每次对敌人造成非痛苦伤害时，额外施加一层<color=purple><sprite name="Youmu_B_Mokou_T_1">烧伤</color>并立刻结算一次<color=purple><sprite name="Youmu_B_Mokou_T_1">烧伤</color>。这次<color=purple><sprite name="Youmu_B_Mokou_T_1">烧伤</color>只会造成三分之一的伤害。
		/// </summary>
        public static string Buff_B_Youmu_R_EX = "B_Youmu_R_EX";
		/// <summary>
		/// 你使用了符卡！
		/// 造成的伤害将不会计入符卡获得。
		/// </summary>
        public static string Buff_B_Youmu_SC = "B_Youmu_SC";
		/// <summary>
		/// 引导攻击
		/// 受到来自妖梦的伤害时，伤害增加&a。
		/// </summary>
        public static string Buff_B_Youmu_Soul = "B_Youmu_Soul";
		/// <summary>
		/// 死亡的边界
		/// </summary>
        public static string Buff_B_Yuyuko_Fan = "B_Yuyuko_Fan";
		/// <summary>
		/// 幽灵
		/// 攻击时给予目标一层[死亡的边界]。
		/// 攻击后失去&a（自身34%最大体力值）点体力值。
		/// 被击杀后优先抽取1个击杀者的技能。
		/// </summary>
        public static string Buff_B_Yuyuko_Ghost = "B_Yuyuko_Ghost";
		/// <summary>
		/// Lunatic难度
		/// 部分符卡受到强化。
		/// </summary>
        public static string Buff_B_Yuyuko_Lunatic = "B_Yuyuko_Lunatic";
		/// <summary>
		/// 还没完！
		/// </summary>
        public static string Buff_B_Yuyuko_NoEnd = "B_Yuyuko_NoEnd";
		/// <summary>
		/// 亡灵公主
		/// 自身体力值第一次低于10时，恢复至最大体力值，释放幽蝶「Ghost Spot　- 樱花 -」并切换形态。
		/// 自身体力值第二次低于10时，恢复至15%最大体力值并释放樱符「完全墨染的樱花 -开花-」。
		/// 当前形态：&a
		/// </summary>
        public static string Buff_B_Yuyuko_P = "B_Yuyuko_P";
		/// <summary>
		/// 引诱死亡
		/// 每回合结束时，对所有角色施加1层[死亡的边界]。
		/// 如果那个角色有剩余的体力极限，多施加1层[死亡的边界]。
		/// 每有4只幽灵死亡，释放一次樱符「西行樱吹雪」。
		/// Lunatic：每有3只幽灵死亡，释放一次樱符「西行樱吹雪」。
		/// 死亡的幽灵数量：&a
		/// </summary>
        public static string Buff_B_Yuyuko_P_0 = "B_Yuyuko_P_0";
		/// <summary>
		/// -彷徨的灵魂-
		/// 本回合内生命值不会低于20。
		/// 回合结束时解除。
		/// </summary>
        public static string Buff_B_Yuyuko_S_0 = "B_Yuyuko_S_0";
		/// <summary>
		/// 华灵「Butterfly Delusion」
		/// 每个玩家回合开始时，恢复15%最大体力值并召唤一个幽灵。
		/// 剩余回合：&a
		/// </summary>
        public static string Buff_B_Yuyuko_S_1 = "B_Yuyuko_S_1";
		/// <summary>
		/// 伤害统计
		/// </summary>
        public static string Buff_B_Yuyuko_S_10 = "B_Yuyuko_S_10";
		/// <summary>
		/// 蝴蝶梦之舞
		/// 当樱符「Sense of Cherry Blossom」结算完成后，解除该增益。
		/// </summary>
        public static string Buff_B_Yuyuko_S_2 = "B_Yuyuko_S_2";
		/// <summary>
		/// 无寿之梦
		/// 每当使用手中自己的技能时受到&a点痛苦伤害。
		/// &b受到&c点伤害后，解除该减益（当前已经受到&d点伤害）。
		/// </summary>
        public static string Buff_B_Yuyuko_S_3 = "B_Yuyuko_S_3";
		/// <summary>
		/// 幽蝶「Ghost Spot　- 樱花 -」
		/// 每经过3回合，额外释放一次“寿命「通向无寿国的期票」”。
		/// <Hard>释放“寿命「通向无寿国的期票」”的回合，攻击力增加25%。
		/// </summary>
        public static string Buff_B_Yuyuko_S_6 = "B_Yuyuko_S_6";
		/// <summary>
		/// 生者必灭之理 -魔境-
		/// 每个玩家回合开始时，召唤一个幽灵并对除自己以外的不处于濒死状态的所有目标造成相当于各个目标最大生命值10%的痛苦伤害（最低3点）。
		/// 剩余回合：&a
		/// </summary>
        public static string Buff_B_Yuyuko_S_7 = "B_Yuyuko_S_7";
		/// <summary>
		/// 满开
		/// 回合结束时，获得一层该增益。
		/// 该增益达到6层后，下一回合释放<i><color=#EfC0CB>「西行寺无余涅槃」</i></color>并于回合结束时死亡。
		/// Lunatic难度：受到的伤害降低，降低量随着回合数的增加而减少。
		/// </summary>
        public static string Buff_B_Yuyuko_S_R = "B_Yuyuko_S_R";
		/// <summary>
		/// 死亡的边界
		/// 直接击杀拥有超过25层该减益的角色。
		/// </summary>
        public static string Buff_B_Yuyuko_T = "B_Yuyuko_T";
		/// <summary>
		/// 无寿之梦-伤害统计
		/// </summary>
        public static string Buff_B_Yuyuko_T_3 = "B_Yuyuko_T_3";
		/// <summary>
		/// 符卡升级
		/// 拥有标识层数的符卡层数时，如果这张卡不是固定能力并且不会在使用后放逐，将这张卡升级成标识的卡。
		/// </summary>
        public static string SkillKeyword_Card = "Card";
		/// <summary>
		/// 西行妖
		/// </summary>
        public static string Enemy_Enemy_SaigyouAyakashi = "Enemy_SaigyouAyakashi";
		/// <summary>
		/// 幽灵
		/// </summary>
        public static string Enemy_Enemy_Yuyuko_Ghost = "Enemy_Yuyuko_Ghost";
		/// <summary>
		/// 西行妖
		/// 可与特殊BOSS-“西行寺幽幽子”战斗
		/// “西行寺幽幽子”代替当前区域的BOSS出场。
		/// 若已经和当前区域的BOSS结束战斗，此事件无效。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_Event_SaigyouAyakash = "Event_SaigyouAyakash";
		/// <summary>
		/// 符卡
		/// 这个技能造成的伤害不会获得符卡能量。
		/// </summary>
        public static string SkillKeyword_SC = "SC";
		/// <summary>
		/// 符卡消耗
		/// 这张牌在打出时需要消耗标记层数的符卡层数。如果符卡层数不足，将无法打出并降级回上一级的卡牌。
		/// </summary>
        public static string SkillKeyword_SC_Cost = "SC_Cost";
        public static string SkillEffect_SE_S_S_Youmu_0 = "SE_S_S_Youmu_0";
        public static string SkillEffect_SE_S_S_Youmu_1 = "SE_S_S_Youmu_1";
        public static string SkillEffect_SE_S_S_Youmu_10 = "SE_S_S_Youmu_10";
        public static string SkillEffect_SE_S_S_Youmu_1_1 = "SE_S_S_Youmu_1_1";
        public static string SkillEffect_SE_S_S_Youmu_2 = "SE_S_S_Youmu_2";
        public static string SkillEffect_SE_S_S_Youmu_Ex_10 = "SE_S_S_Youmu_Ex_10";
        public static string SkillEffect_SE_S_S_Youmu_Ex_2 = "SE_S_S_Youmu_Ex_2";
        public static string SkillEffect_SE_S_S_Youmu_Ex_R_1 = "SE_S_S_Youmu_Ex_R_1";
        public static string SkillEffect_SE_S_S_Youmu_R_1 = "SE_S_S_Youmu_R_1";
        public static string SkillEffect_SE_S_S_Youmu_R_3 = "SE_S_S_Youmu_R_3";
        public static string SkillEffect_SE_S_S_Youmu_R_EX = "SE_S_S_Youmu_R_EX";
        public static string SkillEffect_SE_S_S_Yuyuko_0 = "SE_S_S_Yuyuko_0";
        public static string SkillEffect_SE_S_S_Yuyuko_1 = "SE_S_S_Yuyuko_1";
        public static string SkillEffect_SE_S_S_Yuyuko_6 = "SE_S_S_Yuyuko_6";
        public static string SkillEffect_SE_S_S_Yuyuko_7 = "SE_S_S_Yuyuko_7";
        public static string SkillEffect_SE_T_S_Youmu_0 = "SE_T_S_Youmu_0";
        public static string SkillEffect_SE_T_S_Youmu_0_1 = "SE_T_S_Youmu_0_1";
        public static string SkillEffect_SE_T_S_Youmu_1 = "SE_T_S_Youmu_1";
        public static string SkillEffect_SE_T_S_Youmu_10_0 = "SE_T_S_Youmu_10_0";
        public static string SkillEffect_SE_T_S_Youmu_1_0 = "SE_T_S_Youmu_1_0";
        public static string SkillEffect_SE_T_S_Youmu_2 = "SE_T_S_Youmu_2";
        public static string SkillEffect_SE_T_S_Youmu_3 = "SE_T_S_Youmu_3";
        public static string SkillEffect_SE_T_S_Youmu_4 = "SE_T_S_Youmu_4";
        public static string SkillEffect_SE_T_S_Youmu_5 = "SE_T_S_Youmu_5";
        public static string SkillEffect_SE_T_S_Youmu_6 = "SE_T_S_Youmu_6";
        public static string SkillEffect_SE_T_S_Youmu_7 = "SE_T_S_Youmu_7";
        public static string SkillEffect_SE_T_S_Youmu_7_0 = "SE_T_S_Youmu_7_0";
        public static string SkillEffect_SE_T_S_Youmu_7_1 = "SE_T_S_Youmu_7_1";
        public static string SkillEffect_SE_T_S_Youmu_9 = "SE_T_S_Youmu_9";
        public static string SkillEffect_SE_T_S_Youmu_Ex_0 = "SE_T_S_Youmu_Ex_0";
        public static string SkillEffect_SE_T_S_Youmu_Ex_10_0 = "SE_T_S_Youmu_Ex_10_0";
        public static string SkillEffect_SE_T_S_Youmu_Ex_2 = "SE_T_S_Youmu_Ex_2";
        public static string SkillEffect_SE_T_S_Youmu_Ex_3 = "SE_T_S_Youmu_Ex_3";
        public static string SkillEffect_SE_T_S_Youmu_Ex_5 = "SE_T_S_Youmu_Ex_5";
        public static string SkillEffect_SE_T_S_Youmu_Ex_7 = "SE_T_S_Youmu_Ex_7";
        public static string SkillEffect_SE_T_S_Youmu_Ex_9 = "SE_T_S_Youmu_Ex_9";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_1 = "SE_T_S_Youmu_Ex_R_1";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_2_0 = "SE_T_S_Youmu_Ex_R_2_0";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_2_1 = "SE_T_S_Youmu_Ex_R_2_1";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_3 = "SE_T_S_Youmu_Ex_R_3";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_3_0 = "SE_T_S_Youmu_Ex_R_3_0";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_3_1 = "SE_T_S_Youmu_Ex_R_3_1";
        public static string SkillEffect_SE_T_S_Youmu_Ex_R_3_2 = "SE_T_S_Youmu_Ex_R_3_2";
        public static string SkillEffect_SE_T_S_Youmu_P = "SE_T_S_Youmu_P";
        public static string SkillEffect_SE_T_S_Youmu_R_1 = "SE_T_S_Youmu_R_1";
        public static string SkillEffect_SE_T_S_Youmu_R_2_0 = "SE_T_S_Youmu_R_2_0";
        public static string SkillEffect_SE_T_S_Youmu_R_3 = "SE_T_S_Youmu_R_3";
        public static string SkillEffect_SE_T_S_Yuyuko_10 = "SE_T_S_Yuyuko_10";
        public static string SkillEffect_SE_T_S_Yuyuko_11 = "SE_T_S_Yuyuko_11";
        public static string SkillEffect_SE_T_S_Yuyuko_2 = "SE_T_S_Yuyuko_2";
        public static string SkillEffect_SE_T_S_Yuyuko_3 = "SE_T_S_Yuyuko_3";
        public static string SkillEffect_SE_T_S_Yuyuko_4 = "SE_T_S_Yuyuko_4";
        public static string SkillEffect_SE_T_S_Yuyuko_5 = "SE_T_S_Yuyuko_5";
        public static string SkillEffect_SE_T_S_Yuyuko_6 = "SE_T_S_Yuyuko_6";
        public static string SkillEffect_SE_T_S_Yuyuko_8 = "SE_T_S_Yuyuko_8";
        public static string SkillEffect_SE_T_S_Yuyuko_8_0 = "SE_T_S_Yuyuko_8_0";
        public static string SkillEffect_SE_T_S_Yuyuko_9 = "SE_T_S_Yuyuko_9";
        public static string SkillEffect_SE_T_S_Yuyuko_Ghost_0 = "SE_T_S_Yuyuko_Ghost_0";
        public static string SkillEffect_SE_T_S_Yuyuko_R_0 = "SE_T_S_Yuyuko_R_0";
        public static string SkillEffect_SE_T_S_Yuyuko_R_0_0 = "SE_T_S_Yuyuko_R_0_0";
        public static string SkillEffect_SE_T_S_Yuyuko_R_1 = "SE_T_S_Yuyuko_R_1";
        public static string SkillEffect_SE_T_S_Yuyuko_R_2 = "SE_T_S_Yuyuko_R_2";
        public static string SkillEffect_SE_T_S_Yuyuko_R_3 = "SE_T_S_Yuyuko_R_3";
        public static string SkillEffect_SE_T_S_Yuyuko_R_4 = "SE_T_S_Yuyuko_R_4";
        public static string SkillExtended_SE_Youmu_2 = "SE_Youmu_2";
        public static string SkillExtended_SE_Youmu_5 = "SE_Youmu_5";
        public static string SkillExtended_SE_Youmu_9 = "SE_Youmu_9";
		/// <summary>
		/// 半灵标记
		/// 这张技能牌是由半灵出手的。
		/// </summary>
        public static string SkillExtended_SE_Youmu_R_1 = "SE_Youmu_R_1";
        public static string SkillExtended_SE_Yuyuko_S_8 = "SE_Yuyuko_S_8";
		/// <summary>
		/// <color=#4D5AAF>符卡消耗：1</color>——恢复1点费用，往手中加入1张柄击，附带放逐。
		/// <sprite name=비용1><sprite name=이상>
		/// </summary>
        public static string SkillExtended_SkillEn_Youmu_0 = "SkillEn_Youmu_0";
		/// <summary>
		/// 妖梦每消耗1层符卡层数，费用消耗降低1点。使用时刷新妖梦的固定能力。
		/// </summary>
        public static string SkillExtended_SkillEn_Youmu_1 = "SkillEn_Youmu_1";
		/// <summary>
		/// 柄击
		/// 作为固定能力时费用-1。
		/// </summary>
        public static string Skill_S_Youmu_0 = "S_Youmu_0";
		/// <summary>
		/// 凭依之缚
		/// 命中时，选择一个效果触发：
		/// -对目标施加持续4回合的嘲讽。
		/// -使自己在本回合内无视嘲讽。
		/// </summary>
        public static string Skill_S_Youmu_1 = "S_Youmu_1";
		/// <summary>
		/// 反射下界斩
		/// <color=#EfC0CB>符卡升级：2——「待宵反射卫星斩」</color>
		/// </summary>
        public static string Skill_S_Youmu_10 = "S_Youmu_10";
		/// <summary>
		/// 普通反击
		/// </summary>
        public static string Skill_S_Youmu_10_0 = "S_Youmu_10_0";
		/// <summary>
		/// 剑技「血振魍魉」
		/// </summary>
        public static string Skill_S_Youmu_1_0 = "S_Youmu_1_0";
		/// <summary>
		/// 瞑斩「心之眼」
		/// </summary>
        public static string Skill_S_Youmu_1_1 = "S_Youmu_1_1";
		/// <summary>
		/// 心抄斩
		/// <color=#EfC0CB>符卡升级：2——樱花剑「闪闪散华」</color>
		/// 使用后本回合内可再释放一次。
		/// </summary>
        public static string Skill_S_Youmu_2 = "S_Youmu_2";
		/// <summary>
		/// 结跏跗斩
		/// <color=#EfC0CB>符卡升级：2——奥义「西行春风斩」</color>
		/// 同时攻击除该目标外一个随机目标。
		/// 如果只攻击一个目标，本次攻击必定暴击且本技能获得迅速。
		/// </summary>
        public static string Skill_S_Youmu_3 = "S_Youmu_3";
		/// <summary>
		/// 弦月斩
		/// 如果在本场战斗已经使用过了「弦月斩」，重复释放一次。
		/// </summary>
        public static string Skill_S_Youmu_4 = "S_Youmu_4";
		/// <summary>
		/// 断命剑「冥想斩」
		/// <color=#EfC0CB>符卡升级：3——断迷剑「迷津慈航斩」</color>
		/// <color=#4D5AAF>符卡消耗：&b</color>
		/// 这个技能的费用下降&b，下降的数值为妖梦当前拥有的符卡层数。
		/// </summary>
        public static string Skill_S_Youmu_5 = "S_Youmu_5";
		/// <summary>
		/// 折伏无间
		/// <color=#4D5AAF>符卡消耗: 1</color>
		/// 无视防御。
		/// </summary>
        public static string Skill_S_Youmu_6 = "S_Youmu_6";
		/// <summary>
		/// 生死流转斩-一式
		/// <color=#EfC0CB>符卡升级：3——转生剑「圆心流转斩」</color>
		/// 使用后将一张[生死流转斩-二式]加入手卡，附带放逐，1回合后弃牌。
		/// </summary>
        public static string Skill_S_Youmu_7 = "S_Youmu_7";
		/// <summary>
		/// 生死流转斩-二式
		/// 使用后将一张[生死流转斩-终式]加入手牌，附带放逐，1回合后弃牌。
		/// </summary>
        public static string Skill_S_Youmu_7_0 = "S_Youmu_7_0";
		/// <summary>
		/// 生死流转斩-终式
		/// </summary>
        public static string Skill_S_Youmu_7_1 = "S_Youmu_7_1";
		/// <summary>
		/// 狱界剑「二百由旬之一闪」
		/// <color=#EfC0CB>符卡升级：1——狱炎剑「业风闪影阵」</color>
		/// 随机将一张妖梦的专属技能加入手卡，并使其附带费用消耗-1，放逐，两回合后弃牌。
		/// </summary>
        public static string Skill_S_Youmu_8 = "S_Youmu_8";
		/// <summary>
		/// 断想剑「草木成佛斩」
		/// <color=#EfC0CB>符卡升级：3——断灵剑「成佛得脱斩」</color>
		/// 每消耗1层符卡层数，手中的这张牌费用-1。
		/// 此技能如果没暴击时，将造成痛苦伤害。相反，将无视敌人的防御力并造成20%额外伤害。
		/// </summary>
        public static string Skill_S_Youmu_9 = "S_Youmu_9";
		/// <summary>
		/// 拔刀术
		/// 使用后，获得一次等待次数。
		/// </summary>
        public static string Skill_S_Youmu_Ex_0 = "S_Youmu_Ex_0";
		/// <summary>
		/// 「待宵反射卫星斩」
		/// <color=#4D5AAF>符卡消耗：2</color>
		/// </summary>
        public static string Skill_S_Youmu_Ex_10 = "S_Youmu_Ex_10";
		/// <summary>
		/// 反射斩
		/// </summary>
        public static string Skill_S_Youmu_Ex_10_0 = "S_Youmu_Ex_10_0";
		/// <summary>
		/// 樱花剑「闪闪散华」
		/// <color=#4D5AAF>符卡消耗：&a</color>
		/// 使用后将一张樱花剑「闪闪散华」加入卡牌，这张樱花剑「闪闪散华」的符卡消耗降为1，附带2回合后弃牌，放逐。
		/// </summary>
        public static string Skill_S_Youmu_Ex_2 = "S_Youmu_Ex_2";
		/// <summary>
		/// 奥义「西行春风斩」
		/// <color=#4D5AAF>符卡消耗：2</color>
		/// 重复释放本技能1次。
		/// 同时攻击除该目标外一个随机目标。
		/// 如果只攻击一个目标，本次攻击必定暴击。
		/// </summary>
        public static string Skill_S_Youmu_Ex_3 = "S_Youmu_Ex_3";
		/// <summary>
		/// 断迷剑「迷津慈航斩」
		/// <color=#4D5AAF>符卡消耗：&b
		/// </color>这个技能的费用下降&b，下降的数值为妖梦当前拥有的符卡层数。
		/// 对除目标以外的敌人造成三分之一的伤害（&a）。
		/// </summary>
        public static string Skill_S_Youmu_Ex_5 = "S_Youmu_Ex_5";
		/// <summary>
		/// 转生剑「圆心流转斩」
		/// <color=#4D5AAF>符卡消耗：3</color>
		/// 重复释放该技能5次。
		/// 重复释放完后如果目标仍未死亡，才会对目标施加保护结界干扰减益。
		/// </summary>
        public static string Skill_S_Youmu_Ex_7 = "S_Youmu_Ex_7";
		/// <summary>
		/// 狱炎剑「业风闪影阵」
		/// <color=#EfC0CB>符卡升级：3——狱神剑「业风神闪斩」</color>
		/// <color=#4D5AAF>符卡消耗：1</color>
		/// 展示三张妖梦的专属技能，选择一张加入手卡，并使其附带费用消耗-1，放逐，两回合后弃牌。
		/// </summary>
        public static string Skill_S_Youmu_Ex_8_0 = "S_Youmu_Ex_8_0";
		/// <summary>
		/// 狱神剑「业风神闪斩」
		/// <color=#4D5AAF>符卡消耗：3</color>
		/// 展示五张妖梦的专属技能，选择三张加入手卡，并使其附带费用消耗-1，放逐，两回合后弃牌。
		/// </summary>
        public static string Skill_S_Youmu_Ex_8_1 = "S_Youmu_Ex_8_1";
		/// <summary>
		/// 断灵剑「成佛得脱斩」
		/// <color=#4D5AAF>符卡消耗：3</color>
		/// 每消耗1层符卡层数，手中的这张牌费用-1。
		/// 此技能如果没暴击时，将造成痛苦伤害。相反，将无视敌人的防御力并造成40%额外伤害。
		/// </summary>
        public static string Skill_S_Youmu_Ex_9 = "S_Youmu_Ex_9";
		/// <summary>
		/// 恶魂
		/// <color=#4D5AAF>符卡消耗：2</color>
		/// 抽取2个技能。
		/// 如果妖梦存活，恢复2点法力值，并且本回合内，妖梦每次使用“拔刀术”时，获得1次交换机会。
		/// </summary>
        public static string Skill_S_Youmu_Ex_LucyD_1 = "S_Youmu_Ex_LucyD_1";
		/// <summary>
		/// 魂魄「幽明求闻持聪明之法」
		/// <color=#4D5AAF>符卡消耗：5</color>
		/// <color=#919191>此世与彼世被幽明结界分割开来。到了彼世很多未解决的杀人事件都有了答案。就算不被任何人知道，罪孽仍旧存在。</color>
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_1 = "S_Youmu_Ex_R_1";
		/// <summary>
		/// 空观剑「六根清净斩」
		/// <color=#4D5AAF>符卡消耗：5</color>
		/// 倒计时内如果指向的敌方使用的技能的目标包括妖梦及妖梦左右的角色时，使该技能伤害变为0，并对其造成5次&a（攻击力100%）点伤害后造成1次&b（攻击力200%）点伤害。
		/// 倒计时期间妖梦不可行动。
		/// 如果成功格挡攻击，获得一层符卡层数，并在下一回合开始时将炯眼剑抽回手中。
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_2 = "S_Youmu_Ex_R_2";
		/// <summary>
		/// 空观剑「六根清净斩」-一式
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_2_0 = "S_Youmu_Ex_R_2_0";
		/// <summary>
		/// 空观剑「六根清净斩」-终式
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_2_1 = "S_Youmu_Ex_R_2_1";
		/// <summary>
		/// 人鬼「未来永劫斩」
		/// <color=#4D5AAF>符卡消耗：5</color>
		/// 无视防御。
		/// 先造成一次&a（60%攻击力）点伤害，再造成16次&b（29%攻击力）点伤害，最后造成一次&c（500%攻击力）点伤害。
		/// 释放结束后，如果目标仍有行动，才会对目标施加保护结界干扰减益。
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_3 = "S_Youmu_Ex_R_3";
		/// <summary>
		/// 人鬼「未来永劫斩」-一式
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_3_0 = "S_Youmu_Ex_R_3_0";
		/// <summary>
		/// 人鬼「未来永劫斩」-二式
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_3_1 = "S_Youmu_Ex_R_3_1";
		/// <summary>
		/// 人鬼「未来永劫斩」-终式
		/// </summary>
        public static string Skill_S_Youmu_Ex_R_3_2 = "S_Youmu_Ex_R_3_2";
		/// <summary>
		/// 奇妙半身
		/// <color=#EfC0CB>符卡升级：2——恶魂</color>
		/// 抽取2个技能，使妖梦获得1层符卡层数。
		/// </summary>
        public static string Skill_S_Youmu_LucyD_1 = "S_Youmu_LucyD_1";
		/// <summary>
		/// 半灵撞击
		/// </summary>
        public static string Skill_S_Youmu_P = "S_Youmu_P";
		/// <summary>
		/// 半灵撞击
		/// </summary>
        public static string Skill_S_Youmu_P_0 = "S_Youmu_P_0";
		/// <summary>
		/// 魂符「幽明的苦轮」
		/// <color=#EfC0CB>符卡升级：5——魂魄「幽明求闻持聪明之法」</color>
		/// <color=#919191>此世与彼世被幽明结界分割开来。到了彼世很多未解决的杀人事件都有了答案。就算不被任何人知道，罪孽仍旧存在。</color>
		/// </summary>
        public static string Skill_S_Youmu_R_1 = "S_Youmu_R_1";
		/// <summary>
		/// 炯眼剑
		/// <color=#EfC0CB>符卡升级：5——空观剑「六根清净斩」</color>
		/// 倒计时内如果指向的敌方使用的技能的目标包括妖梦及其左右角色时，使该技能伤害变为0并造成&a（攻击力130%）点伤害。
		/// 倒计时期间妖梦不可行动。
		/// 如果成功格挡攻击，获得一层符卡层数，并在下一回合开始时将这张牌抽回手中。
		/// </summary>
        public static string Skill_S_Youmu_R_2 = "S_Youmu_R_2";
		/// <summary>
		/// 炯眼剑
		/// </summary>
        public static string Skill_S_Youmu_R_2_0 = "S_Youmu_R_2_0";
		/// <summary>
		/// 人符「现世斩」
		/// <color=#EfC0CB>符卡升级：5——人鬼「未来永劫斩」</color>
		/// 释放结束后，如果目标仍有行动，才会对目标施加保护结界干扰减益。
		/// </summary>
        public static string Skill_S_Youmu_R_3 = "S_Youmu_R_3";
		/// <summary>
		/// <color=red>「流 刃 似 火」</color>
		/// <color=#919191>即使历经生死轮回，守护的心仍旧不灭，手中的剑仍为了守护之人挥舞。</color>
		/// </summary>
        public static string Skill_S_Youmu_R_EX = "S_Youmu_R_EX";
		/// <summary>
		/// 亡乡「亡我乡 -自尽-」
		/// 对全场的目标造成相当于各个角色最大生命值80%的痛苦伤害（最低20点）。
		/// Lunatic难度：不会对友方的幽灵造成伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_0 = "S_Yuyuko_0";
		/// <summary>
		/// 华灵「Butterfly Delusion」
		/// </summary>
        public static string Skill_S_Yuyuko_1 = "S_Yuyuko_1";
		/// <summary>
		/// 寿命「通向无寿国的期票」
		/// 累计受到&a（最大体力值的20%）点伤害后，取消该技能。
		/// 已受到伤害：&b
		/// </summary>
        public static string Skill_S_Yuyuko_10 = "S_Yuyuko_10";
		/// <summary>
		/// 樱符「完全墨染的樱花 -开花-」
		/// 释放时消灭场上所有的幽灵，每消灭1个该技能的倍率提升30%并对所有敌人造成30%攻击力的痛苦伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_11 = "S_Yuyuko_11";
		/// <summary>
		/// 樱符「Sense of Cherry Blossom」
		/// 该技能倒计时期间获得[蝴蝶梦之舞]增益。
		/// 当该技能结算完成后，解除[蝴蝶梦之舞]增益。
		/// Lunatic难度：大幅度增加[蝴蝶梦之舞]的增益属性。
		/// </summary>
        public static string Skill_S_Yuyuko_2 = "S_Yuyuko_2";
		/// <summary>
		/// 灵符「无寿之梦」
		/// </summary>
        public static string Skill_S_Yuyuko_3 = "S_Yuyuko_3";
		/// <summary>
		/// 再迷「幻想乡的黄泉归」
		/// 在场上召唤一个幽灵。
		/// Lunatic难度：额外召唤一个幽灵。
		/// </summary>
        public static string Skill_S_Yuyuko_4 = "S_Yuyuko_4";
		/// <summary>
		/// 樱符「西行樱吹雪」
		/// 这个技能将造成痛苦伤害而非物理伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_5 = "S_Yuyuko_5";
		/// <summary>
		/// 幽蝶「Ghost Spot　- 樱花 -」
		/// 召唤1个幽灵。
		/// Lunatic难度：额外召唤1个幽灵。
		/// </summary>
        public static string Skill_S_Yuyuko_6 = "S_Yuyuko_6";
		/// <summary>
		/// 亡舞「生者必灭之理 -魔境-」
		/// </summary>
        public static string Skill_S_Yuyuko_7 = "S_Yuyuko_7";
		/// <summary>
		/// 蝶符「凤蝶纹的死枪」
		/// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_8 = "S_Yuyuko_8";
		/// <summary>
		/// 蝶符「凤蝶纹的死枪」
		/// </summary>
        public static string Skill_S_Yuyuko_8_0 = "S_Yuyuko_8_0";
		/// <summary>
		/// 幽曲「埋骨于弘川 -神灵-」
		/// 如果有幽灵存活，重复释放一次。
		/// </summary>
        public static string Skill_S_Yuyuko_9 = "S_Yuyuko_9";
		/// <summary>
		/// Normal难度
		/// 面向对射击游戏感觉一般的人。
		/// <color=#919191>将面对相当于普通难度弹幕的程度的幽幽子的攻击。</color>
		/// </summary>
        public static string Skill_S_Yuyuko_Difficulty_0 = "S_Yuyuko_Difficulty_0";
		/// <summary>
		/// Lunatic难度
		/// 幽幽子大部分的面板属性提升，部分符卡会被加强，面向奇特的人的难度。
		/// 战斗结束后会获得额外奖励“西行妖之殇”。
		/// <color=#919191>将面对相当于疯狂难度弹幕的程度的幽幽子的攻击，在如潮水一般的攻击下生存下来吧！</color>
		/// </summary>
        public static string Skill_S_Yuyuko_Difficulty_1 = "S_Yuyuko_Difficulty_1";
		/// <summary>
		/// 幽灵冲撞
		/// </summary>
        public static string Skill_S_Yuyuko_Ghost_0 = "S_Yuyuko_Ghost_0";
		/// <summary>
		/// 「反魂蝶 -一分咲-」
		/// 同时对目标的左右造成50%的溅射伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_R_0 = "S_Yuyuko_R_0";
		/// <summary>
		/// 「反魂蝶 -一分咲-」
		/// </summary>
        public static string Skill_S_Yuyuko_R_0_0 = "S_Yuyuko_R_0_0";
		/// <summary>
		/// 「反魂蝶 -三分咲-」
		/// 对所有敌人造成&a（50%攻击力）点可以暴击的痛苦伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_R_1 = "S_Yuyuko_R_1";
		/// <summary>
		/// 「反魂蝶 -五分咲-」
		/// 对命中的目标造成&a（75%攻击力）点可以暴击的痛苦伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_R_2 = "S_Yuyuko_R_2";
		/// <summary>
		/// 「反魂蝶 -八分咲-」
		/// 对命中的目标造成&a（100%攻击力）点可以暴击的痛苦伤害。
		/// </summary>
        public static string Skill_S_Yuyuko_R_3 = "S_Yuyuko_R_3";
		/// <summary>
		/// <color=#EfC0CB><i>「西行寺无余涅槃」</i></color>
		/// 该技能将重复释放7次。
		/// 每次释放时同时对命中的目标造成&a（100%攻击力）点的痛苦伤害。
		/// <color=#EfC0CB>华丽的舞蹈与华丽的弹幕，将会带来最华丽的死亡。</color>
		/// </summary>
        public static string Skill_S_Yuyuko_R_4 = "S_Yuyuko_R_4";
		/// <summary>
		/// 魂魄妖梦
		/// Passive:
		/// 每使用两个手中的妖梦的技能，会对随机目标使用一张“半灵冲撞”（33%攻击力），并刷新固定能力。
		/// 妖梦每次使用非符卡技能造成非痛苦伤害或者受到伤害时叠加一层符卡能量，符卡能量叠加至4层时获得1层符卡层数，部分卡牌可以消耗符卡层数获得更加强力的效果。
		/// </summary>
        public static string Character_Youmu = "Youmu";
        public static string SimpleCampDialogue_CampDial_Youmu_Hein = "CampDial_Youmu_Hein";
        public static string SimpleCampDialogue_CampDial_Youmu_Joey = "CampDial_Youmu_Joey";
        public static string SimpleCampDialogue_CampDial_Youmu_Sizz = "CampDial_Youmu_Sizz";
        public static string SimpleCampDialogue_CampDial_Youmu_Trisha = "CampDial_Youmu_Trisha";
        public static string SimpleCampDialogue_CampDial_Youmu_Miss = "CampDial_Youmu_Miss";
        public static string SimpleCampDialogue_CampDial_Youmu_Azar = "CampDial_Youmu_Azar";
        public static string SimpleCampDialogue_CampDial_Youmu_Lian = "CampDial_Youmu_Lian";
        public static string SimpleCampDialogue_CampDial_Youmu_Pheonix = "CampDial_Youmu_Pheonix";
        public static string SimpleCampDialogue_CampDial_Youmu_Priest = "CampDial_Youmu_Priest";
        public static string SimpleCampDialogue_CampDial_Youmu_Iron = "CampDial_Youmu_Iron";
        public static string SimpleCampDialogue_CampDial_Youmu_Charon = "CampDial_Youmu_Charon";
        public static string SimpleCampDialogue_CampDial_Youmu_SilverStein = "CampDial_Youmu_SilverStein";
        public static string SimpleCampDialogue_CampDial_Youmu_Huz = "CampDial_Youmu_Huz";
        public static string SimpleCampDialogue_CampDial_Youmu_Red = "CampDial_Youmu_Red";
        public static string SimpleCampDialogue_CampDial_Youmu_Blue = "CampDial_Youmu_Blue";
        public static string SimpleCampDialogue_CampDial_Youmu_Narhan = "CampDial_Youmu_Narhan";
        public static string SimpleCampDialogue_CampDial_Youmu_Johan = "CampDial_Youmu_Johan";
        public static string SimpleCampDialogue_CampDial_Youmu_Ilya = "CampDial_Youmu_Ilya";
        public static string SimpleCampDialogue_CampDial_Youmu_Leryn = "CampDial_Youmu_Leryn";
        public static string SimpleCampDialogue_CampDial_Youmu_Momori = "CampDial_Youmu_Momori";
        public static string SimpleCampDialogue_CampDial_Youmu_Mokou = "CampDial_Youmu_Mokou";
        public static string SimpleCampDialogue_CampDial_Youmu_Patchouli = "CampDial_Youmu_Patchouli";
        public static string SimpleCampDialogue_CampDial_Youmu_RemiliaScarlet = "CampDial_Youmu_RemiliaScarlet";
        public static string SimpleCampDialogue_CampDial_Youmu_FlandreScarlet = "CampDial_Youmu_FlandreScarlet";
        public static string SimpleCampDialogue_CampDial_Youmu_KirisameMarisa = "CampDial_Youmu_KirisameMarisa";
        public static string SkillExtended_Youmu_Ex_CounterEnemy = "Youmu_Ex_CounterEnemy";
		/// <summary>
		/// 白楼剑
		/// 造成的伤害+3。
		/// 造成非痛苦伤害时，给予敌人防御力-4%(<sprite=0>100%)的破甲减益，持续3回合，最多叠加5层。
		/// <color=#919191>可以斩断对方的迷惘，对幽灵使用会成佛；对人使用一说锋利度较差会有点痛，一说可以斩断活着的人类。</color>
		/// </summary>
        public static string Item_Equip_Youmu_Hakurouken = "Youmu_Hakurouken";
		/// <summary>
		/// 楼观剑
		/// 造成的伤害+2。
		/// 造成伤害时额外造成伤害量30%的<color=purple>痛苦伤害</color>。
		/// 同时装备楼观剑和白楼剑时，暴击率提升50%。造成暴击伤害时，造成的伤害量增加50%。
		/// <color=#919191>有着不适合普通人使用的长度，据说拥有一挥便可杀伤十只幽灵的威力。
		/// “斩不断的东西几乎不存在！”——魂魄妖梦。</color>
		/// </summary>
        public static string Item_Equip_Youmu_Roukanken = "Youmu_Roukanken";
        public static string Character_Skin_Youmu_Swim = "Youmu_Swim";
		/// <summary>
		/// 西行寺幽幽子
		/// </summary>
        public static string Enemy_Yuyuko = "Yuyuko";
		/// <summary>
		/// 西行妖之殇
		/// 造成非痛苦伤害时，给予敌人最大生命值-2%(<sprite=0>150%)的弱化减益，最多叠加10层。
		/// <color=#919191>「富士见之女，于西行妖满开时，分开幽明境（意为死亡），其魂将安息于白玉楼中，封印西行妖之花，以是为结界。可能的话，望不会再次遭受痛苦，永久忘却轮回转生…」</color>
		/// </summary>
        public static string Item_Equip_Yuyuko_Fan = "Yuyuko_Fan";
        public static string EnemyQueue_Yuyuko_Queue = "Yuyuko_Queue";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// 자, 선택하세요!
		/// English:
		/// Choose now!
		/// Japanese:
		/// 選んでください！ 
		/// Chinese:
		/// 撒，做出选择吧！
		/// Chinese-TW:
		/// 撒，做出選擇吧！
		/// </summary>
        public static string BattleDiaNormalModeChoose1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Choose1");
		/// <summary>
		/// Korean:
		/// 초대받지 않은 손님이 온 것 같네요.
		/// English:
		/// It seems we have uninvited guests~
		/// Japanese:
		/// 招かれざる客が来たようね
		/// Chinese:
		/// 似乎有些特别的访客不请自来了~
		/// Chinese-TW:
		/// 似乎有些特別的訪客不請自來了~
		/// </summary>
        public static string BattleDiaNormalModeStart1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start1");
		/// <summary>
		/// Korean:
		/// 이런 곳까지 왔다는 건, 어차피 살아서 돌아갈 생각은 없다고 보면 되겠죠?
		/// English:
		/// It seems we have uninvited guests~
		/// Japanese:
		/// こんなところに来たということは、生きて帰れるとは思わないでしょ？
		/// Chinese:
		/// 都来到这种地方了，反正你们也没想过再活着回去吧？
		/// Chinese-TW:
		/// 都來到這種地方了，反正你們也沒想過再活著回去吧？
		/// </summary>
        public static string BattleDiaNormalModeStart2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start2");
		/// <summary>
		/// Korean:
		/// 당신들의 죽음으로 사이교우 아야카시의 만개에 완벽한 마침표를 찍어볼까요.
		/// English:
		/// Did you truly believe you'd survive coming here?
		/// Japanese:
		/// あなたの死によって、西行妖を開花させましょう。 
		/// Chinese:
		/// 就用你们的死亡，来为西行妖的盛开画上完美的句号。
		/// Chinese-TW:
		/// 就用你們的死亡，來為西行妖的盛開畫上完美的句號。
		/// </summary>
        public static string BattleDiaNormalModeStart3 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start3");
		/// <summary>
		/// Korean:
		/// 영원히 이곳에 남아 이 아름다운 벚꽃을 감상하시길!
		/// English:
		/// Stay here forever and enjoy this beautiful cherry blossom!
		/// Japanese:
		/// 永遠にここで、美しい桜を楽しみなさい！ 
		/// Chinese:
		/// 永远地留在这里欣赏这美丽的樱花吧！
		/// Chinese-TW:
		/// 永遠地留在這裡欣賞這美麗的櫻花吧！
		/// </summary>
        public static string BattleDiaNormalModeStart4 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start4");
		/// <summary>
		/// Korean:
		/// <color=#EfC0CB><i><b>소 녀 여</b></i></color>
		/// English:
		/// <color=#EfC0CB><i><b>Au-to-ma-ta</b></i></color>
		/// Japanese:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		/// Chinese:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		/// Chinese-TW:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		/// </summary>
        public static string BattleDiaPhase2Endding1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase2/Endding1");
		/// <summary>
		/// Korean:
		/// <color=#EfC0CB><i><b>소 녀 여</b></i></color>
		///                               <color=#EfC0CB><i><b>그 저 스 러 질 뿐</b></i></color>
		/// English:
		/// <color=#EfC0CB><i><b>Au-to-ma-ta</b></i></color>
		///                               <color=#EfC0CB><i><b>Your Fate is Sealed</b></i></color>
		/// Japanese:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		///                               <color=#EfC0CB><i><b>タイ死ヌイダケ</b></i></color>
		/// Chinese:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		///                               <color=#EfC0CB><i><b>タイ死ヌイダケ</b></i></color>
		/// Chinese-TW:
		/// <color=#EfC0CB><i><b>オトメヨ</b></i></color>
		///                               <color=#EfC0CB><i><b>タイ死ヌイダケ</b></i></color>
		/// </summary>
        public static string BattleDiaPhase2Endding2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase2/Endding2");
		/// <summary>
		/// Korean:
		/// 흩날리는 벚꽃처럼 바람과 함께 사라지거라!
		/// English:
		/// Vanish like scattered cherry petals!
		/// Japanese:
		/// 舞い散る桜のように、風と共に去る！
		/// Chinese:
		/// 就像这飘散着的樱花，随风凋零吧！
		/// Chinese-TW:
		/// 就像這飄散著的櫻花，隨風凋零吧！
		/// </summary>
        public static string BattleDiaPhase3Endding => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase3/Endding");
		/// <summary>
		/// Korean:
		/// 사이교우 아야카시도 멋진 경치가 되어가고 있네요.
		/// English:
		/// Saigyou Ayakashi has become truly magnificent~
		/// Japanese:
		/// 西行妖も素敵な景色になってきましたね
		/// Chinese:
		/// 西行妖已经变成美妙的景象了~
		/// Chinese-TW:
		/// 西行妖已經變成美妙的景象了~
		/// </summary>
        public static string BattleDiaYoumuModeStart1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start1");
		/// <summary>
		/// Korean:
		/// 유유코 님, 어째서 이곳에...
		/// English:
		/// Lady Yuyuko... why are you here...?
		/// Japanese:
		/// 幽々子様、どうしてここに… 
		/// Chinese:
		/// 幽幽子大人您为什么会在这里……
		/// Chinese-TW:
		/// 幽幽子大人您為什麼會在這裡……
		/// </summary>
        public static string BattleDiaYoumuModeStart2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start2");
		/// <summary>
		/// Korean:
		/// 요우무.. 사이교우 아야카시가 피려고 하고 있어!
		/// English:
		/// Behold, Youmu—Saigyou Ayakashi's grand bloom!
		/// Japanese:
		/// これは夢だ。 西行妖が咲こうとしている！
		/// Chinese:
		/// 是妖梦啊。快看，西行妖就要盛开了呢！
		/// Chinese-TW:
		/// 是妖夢啊。快看，西行妖就要盛開了呢！
		/// </summary>
        public static string BattleDiaYoumuModeStart3 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start3");
		/// <summary>
		/// Korean:
		/// 사이교우 아야카시는 피지 않아요. 정신 차리세요, 유유코 님!
		/// English:
		/// It cannot blossom! Awaken, Lady Yuyuko!
		/// Japanese:
		/// 西行妖は咲かない 目を覚ましてください、幽々子様！
		/// Chinese:
		/// 西行妖是不会盛开的。快醒醒，幽幽子大人！
		/// Chinese-TW:
		/// 西行妖是不會盛開的。快醒醒，幽幽子大人！
		/// </summary>
        public static string BattleDiaYoumuModeStart4 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start4");
		/// <summary>
		/// Korean:
		/// 방어 형태: 아군 유령이 사망할 때, 자신의 체력을 &b(치유력의 200%)만큼 회복합니다.
		/// English:
		/// Defense Form: Heal &b HP (200% Healing) when allied Ghosts die.
		/// Japanese:
		/// 防御形態。味方の幽霊が死亡時に体力が&b回復する(治癒力の200%)。 
		/// Chinese:
		/// 防御形态，友方幽灵死亡时，自身恢复&b（200%治疗力）的生命值。
		/// Chinese-TW:
		/// 防禦形態，友方幽靈死亡時，自身恢復&b（200%治療力）的生命值。
		/// </summary>
        public static string BuffB_Yuyuko_PPhase_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Buff/B_Yuyuko_P/Phase_1");
		/// <summary>
		/// Korean:
		/// 공격 형태: 아군 유령이 사망할 때, 모든 적 캐릭터에게 &b(공격력의 20%)의 고통 피해를 줍니다.
		/// English:
		/// Offense Form: Deal &b (20% ATK) Pain damage to all enemies per Ghost death.
		/// Japanese:
		/// 攻撃形態。味方の幽霊が死亡時に敵全体に&b(攻撃力の20%) の苦痛ダメージを与える。 
		/// Chinese:
		/// 攻击形态，友方幽灵死亡时，对全体敌方角色造成&b（20%攻击力）的痛苦伤害。
		/// Chinese-TW:
		/// 攻擊形態，友方幽靈死亡時，對全體敵方角色造成&b（20%攻擊力）的痛苦傷害。
		/// </summary>
        public static string BuffB_Yuyuko_PPhase_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Buff/B_Yuyuko_P/Phase_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		/// Chinese-TW:
		/// </summary>
        public static string BuffB_Yuyuko_PPhase_3 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Buff/B_Yuyuko_P/Phase_3");
		/// <summary>
		/// Korean:
		/// 부르셨나요? 언제든 준비되어 있습니다!
		/// English:
		/// You called? I'm fully prepared!
		/// Japanese:
		/// 私を呼びましたか？もちろん準備は完了しています！
		/// Chinese:
		/// 您叫我吗？当然已经准备好了！
		/// Chinese-TW:
		/// 您叫我嗎？當然已經準備好了！
		/// </summary>
        public static string CharacterYoumu_CampSelectWord => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_CampSelectWord");
		/// <summary>
		/// Korean:
		/// 아직이야…… 아직 기회는 있어요!
		/// English:
		/// Not over yet... There's still hope!
		/// Japanese:
		/// まだ終わってない…まだチャンスはある！ 
		/// Chinese:
		/// 还没结束……还有机会！
		/// Chinese-TW:
		/// 還沒結束……還有機會！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_AllyND_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_0");
		/// <summary>
		/// Korean:
		/// 윽, 좋지 않아……
		/// English:
		/// Ugh, this is bad...
		/// Japanese:
		/// おっと、これはまずいな......。
		/// Chinese:
		/// 呜呜，这下不妙了……
		/// Chinese-TW:
		/// 嗚嗚，這下不妙了……
		/// </summary>
        public static string CharacterYoumu_Text_Battle_AllyND_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_1");
		/// <summary>
		/// Korean:
		/// 괜찮으신가요?
		/// English:
		/// Are you injured?
		/// Japanese:
		/// 大丈夫ですか？ 
		/// Chinese:
		/// 没事吧？
		/// Chinese-TW:
		/// 沒事吧？
		/// </summary>
        public static string CharacterYoumu_Text_Battle_AllyND_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_2");
		/// <summary>
		/// Korean:
		/// 지금이다!!!
		/// English:
		/// How about this technique!
		/// Japanese:
		/// こんな技はどうでしょう！ 
		/// Chinese:
		/// 这招怎样！
		/// Chinese-TW:
		/// 這招怎樣！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Cri_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_0");
		/// <summary>
		/// Korean:
		/// 이건 어때!
		/// English:
		/// Perhaps this move will suffice?
		/// Japanese:
		/// そんなときはこんな技はいかが？ 
		/// Chinese:
		/// 既然这样，这招如何？
		/// Chinese-TW:
		/// 既然這樣，這招如何？
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Cri_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_1");
		/// <summary>
		/// Korean:
		/// 그럼 이건 어때?
		/// English:
		/// Now!!!
		/// Japanese:
		/// 今だ！！！
		/// Chinese:
		/// 就是现在！！！
		/// Chinese-TW:
		/// 就是現在！！！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Cri_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_2");
		/// <summary>
		/// Korean:
		/// 역전해 보이겠습니다!
		/// English:
		/// Time to turn the tide!
		/// Japanese:
		/// ちょっと逆にしてみよう！
		/// Chinese:
		/// 就让我来逆转给你看！
		/// Chinese-TW:
		/// 就讓我來逆轉給你看！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Healed_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_0");
		/// <summary>
		/// Korean:
		/// 이대로는… 끝낼 수 없어요!
		/// English:
		/// This won't... end here!
		/// Japanese:
		/// このままでは......終わらない！
		/// Chinese:
		/// 这样下去的话……还没完！
		/// Chinese-TW:
		/// 這樣下去的話……還沒完！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Healed_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_1");
		/// <summary>
		/// Korean:
		/// 준비됐나요?
		/// English:
		/// Are you ready?
		/// Japanese:
		/// 準備はいいですか？
		/// Chinese:
		/// 准备好了吗？
		/// Chinese-TW:
		/// 準備好了嗎？
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Idle_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Idle_0");
		/// <summary>
		/// Korean:
		/// 간단하네요~
		/// English:
		/// Too easy~
		/// Japanese:
		/// これは本当に簡単ですよ～ 
		/// Chinese:
		/// 这真是轻轻松松呢~
		/// Chinese-TW:
		/// 這真是輕輕鬆鬆呢~
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Kill_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Kill_0");
		/// <summary>
		/// Korean:
		/// 이건, 아프네요……
		/// English:
		/// This agony...
		/// Japanese:
		/// これは本当に痛い......。
		/// Chinese:
		/// 这下真是痛啊……
		/// Chinese-TW:
		/// 這下真是痛啊……
		/// </summary>
        public static string CharacterYoumu_Text_Battle_ND_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_0");
		/// <summary>
		/// Korean:
		/// 으으, 방심했어……
		/// English:
		/// I let my guard down...
		/// Japanese:
		/// う、う、うっかりしてました......。
		/// Chinese:
		/// 呜呜呜，大意了……
		/// Chinese-TW:
		/// 嗚嗚嗚，大意了……
		/// </summary>
        public static string CharacterYoumu_Text_Battle_ND_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_1");
		/// <summary>
		/// Korean:
		/// 다음엔…기필…코……
		/// English:
		/// Next time... I'll...
		/// Japanese:
		/// 次は......必ず......。
		/// Chinese:
		/// 下一次…的…话……
		/// Chinese-TW:
		/// 下一次…的…話……
		/// </summary>
        public static string CharacterYoumu_Text_Battle_ND_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_2");
		/// <summary>
		/// Korean:
		/// 뒤는 맡기겠습니다……
		/// English:
		/// The rest is yours...
		/// Japanese:
		/// 次は任せます... 
		/// Chinese:
		/// 之后就拜托你们了……
		/// Chinese-TW:
		/// 之後就拜託你們了……
		/// </summary>
        public static string CharacterYoumu_Text_Battle_ND_3 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_3");
		/// <summary>
		/// Korean:
		/// 갑니다!
		/// English:
		/// Let the battle commence!
		/// Japanese:
		/// 勝負はこれからだ！
		/// Chinese:
		/// 要上了哦！
		/// Chinese-TW:
		/// 要上了哦！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Start_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_0");
		/// <summary>
		/// Korean:
		/// 승부입니다!
		/// English:
		/// Victory shall be ours!
		/// Japanese:
		/// 勝ちに行きましょう！
		/// Chinese:
		/// 决一胜负吧！
		/// Chinese-TW:
		/// 決一勝負吧！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Start_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_1");
		/// <summary>
		/// Korean:
		/// 제 차례입니다!
		/// English:
		/// My turn!
		/// Japanese:
		/// 私の番だ！
		/// Chinese:
		/// 到我的回合了！
		/// Chinese-TW:
		/// 到我的回合了！
		/// </summary>
        public static string CharacterYoumu_Text_Battle_Start_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_2");
		/// <summary>
		/// Korean:
		/// 검이 더 날카로워 지겠네요.
		/// English:
		/// My blade stays honed.
		/// Japanese:
		/// 刃はすでに研いである。
		/// Chinese:
		/// 刀已经很锋利了呢
		/// Chinese-TW:
		/// 刀已經很鋒利了呢
		/// </summary>
        public static string CharacterYoumu_Text_Field_GetItem_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_GetItem_0");
		/// <summary>
		/// Korean:
		/// 잠깐 쉬었다 가죠.
		/// English:
		/// Let's rest briefly.
		/// Japanese:
		/// 少し休憩しましょう。
		/// Chinese:
		/// 稍微休息一下吧。
		/// Chinese-TW:
		/// 稍微休息一下吧。
		/// </summary>
        public static string CharacterYoumu_Text_Field_Idle_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Idle_0");
		/// <summary>
		/// Korean:
		/// 명계의 벚꽃도 아름답답니다. 꽃구경 하기 좋을거에요!
		/// English:
		/// The Netherworld's cherry blossoms are splendid today.
		/// Japanese:
		/// 冥界の桜は綺麗です。 今日は花見日和ですね。
		/// Chinese:
		/// 冥界的樱花也很美呢，真是赏花的好天气啊。
		/// Chinese-TW:
		/// 冥界的櫻花也很美呢，真是賞花的好天氣啊。
		/// </summary>
        public static string CharacterYoumu_Text_Field_Idle_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Idle_1");
		/// <summary>
		/// Korean:
		/// 다들 사쿠라모찌도 드셔보세요!
		/// English:
		/// Let's enjoy sakura mochi!
		/// Japanese:
		/// 桜のお菓子を食べましょう！
		/// Chinese:
		/// 一起来吃点樱饼吧！
		/// Chinese-TW:
		/// 一起來吃點櫻餅吧！
		/// </summary>
        public static string CharacterYoumu_Text_Field_Potion_P_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Potion_P_0");
		/// <summary>
		/// Korean:
		/// 내 검에 벨 수 없는 것 따위 없어!
		/// English:
		/// Nothing exists that cannot be cut!
		/// Japanese:
		/// 切れないものはあんまりない！
		/// Chinese:
		/// 斩不掉的东西，是不存在的！
		/// Chinese-TW:
		/// 斬不掉的東西，是不存在的！
		/// </summary>
        public static string CharacterYoumu_Text_PharosLeader_0 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_0");
		/// <summary>
		/// Korean:
		/// 윽, 좋지 않아……
		/// English:
		/// Oh dear, this is troublesome...
		/// Japanese:
		/// おっと、これはまずい......。
		/// Chinese:
		/// 呜呜，这下不妙了啊……
		/// Chinese-TW:
		/// 嗚嗚，這下不妙了啊……
		/// </summary>
        public static string CharacterYoumu_Text_PharosLeader_1 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_1");
		/// <summary>
		/// Korean:
		/// 방해되는 건 모두 베어버리겠어!
		/// English:
		/// I'll cut down everything that's in my way!
		/// Japanese:
		/// 私の邪魔をするものはとりあえず斬る！ 
		/// Chinese:
		/// 妨碍我的东西，都斩掉！
		/// Chinese-TW:
		/// 妨礙我的東西，都斬掉！
		/// </summary>
        public static string CharacterYoumu_Text_PharosLeader_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_2");
		/// <summary>
		/// Korean:
		/// <color=#4D5AAF>스펠카드 소모: 2</color>
		/// English:
		/// <color=#4D5AAF>Spell Card Cost: 2</color>
		/// Japanese:
		/// <color=#4D5AAF>符の消費: ２</color>
		/// Chinese:
		/// <color=#4D5AAF>符卡消耗：2</color>
		/// Chinese-TW:
		/// <color=#4D5AAF>符卡消耗：2</color>
		/// </summary>
        public static string SkillS_Youmu_Ex_2 => ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Skill/S_Youmu_Ex_2");

    }
}