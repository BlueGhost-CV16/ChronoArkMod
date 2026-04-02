using ChronoArkMod;
namespace Mokou
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 迷途竹林
		/// 可与特殊BOSS-“蓬莱山辉夜”战斗
		/// “蓬莱山辉夜”代替当前区域的BOSS出场。
		/// 若已经和当前区域的BOSS结束战斗，此事件无效。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_Bamboo_Forest = "Bamboo_Forest";
		/// <summary>
		/// 难题完成
		/// </summary>
        public static string Buff_B_Kaguya_Achieve = "B_Kaguya_Achieve";
		/// <summary>
		/// 难题未完成
		/// </summary>
        public static string Buff_B_Kaguya_Fail = "B_Kaguya_Fail";
		/// <summary>
		/// 难题未完成
		/// 下个回合开始时，随机丢弃1个技能，法力值减少1点。
		/// </summary>
        public static string Buff_B_Kaguya_LucyD_2_Bad = "B_Kaguya_LucyD_2_Bad";
		/// <summary>
		/// 难题完成
		/// 下个回合开始时，抽取1个技能，恢复1点法力值。
		/// </summary>
        public static string Buff_B_Kaguya_LucyD_2_Good = "B_Kaguya_LucyD_2_Good";
		/// <summary>
		/// 「永夜归返」记录
		/// </summary>
        public static string Buff_B_Kaguya_LucyRare_Record = "B_Kaguya_LucyRare_Record";
		/// <summary>
		/// 神宝「耀眼的龙玉」
		/// 每回合结束时，超额治疗所有友方6点体力值。
		/// <color=#919191>完成了难题「龙颈之玉　-五色的弹丸-」获得的奖励。</color>
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_1 = "B_Kaguya_Lucy_1";
		/// <summary>
		/// 神宝「佛体的金刚石」
		/// 每回合开始时，额外回复1点费用。
		/// <color=#919191>完成了难题「佛御石之钵　-不碎的意志-」获得的奖励。</color>
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_2 = "B_Kaguya_Lucy_2";
		/// <summary>
		/// 神宝「火蜥蜴之盾」
		/// 全队受到的伤害减少2点，如果伤害减到0以下，视为0点伤害。
		/// <color=#919191>完成了难题「火鼠的皮衣　-不焦躁的内心-」获得的奖励。</color>
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_3 = "B_Kaguya_Lucy_3";
		/// <summary>
		/// 神宝「无限的生命之泉」
		/// 所有友方获得「无限的生命之泉」增益状态。
		/// <color=#919191>完成了难题「燕的子安贝　-永命线-」获得的奖励。</color>
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_4 = "B_Kaguya_Lucy_4";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// 每次使用手牌时，连锁治疗使用者4点体力值。
		/// <color=#919191>完成了难题难题「蓬莱的弹枝　-七色的弹幕-」获得的奖励。</color>
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_5 = "B_Kaguya_Lucy_5";
		/// <summary>
		/// 神宝「火蜥蜴之盾」
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_DEF = "B_Kaguya_Lucy_DEF";
		/// <summary>
		/// 神宝「无限的生命之泉」
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_DOD = "B_Kaguya_Lucy_DOD";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// </summary>
        public static string Buff_B_Kaguya_Lucy_HP = "B_Kaguya_Lucy_HP";
		/// <summary>
		/// Lunatic
		/// 每个阶段出现<b>额外的</b>弹幕攻击
		/// </summary>
        public static string Buff_B_Kaguya_Lunatic = "B_Kaguya_Lunatic";
		/// <summary>
		/// 妹红-不死鸟形态
		/// 赤魂层数上限变为4，每经过5回合，赤魂层数-1。
		/// 战斗开始时，将一张「这不知是第几次的生命，燃烧殆尽吧」加入手牌，并从另外三张妹红的稀有技能中挑选一张加入手牌。仅在本场战斗中，装备一件[不死鸟之尾]。
		/// </summary>
        public static string Buff_B_Kaguya_MokouMode = "B_Kaguya_MokouMode";
		/// <summary>
		/// 竹取飞翔
		/// 自身体力值每次归1时，进入下一个阶段。
		/// 当前阶段（&a/5）：
		/// &b
		/// &c
		/// </summary>
        public static string Buff_B_Kaguya_P = "B_Kaguya_P";
		/// <summary>
		/// 蓬莱之躯
		/// 生命值无法降低到1以下。每当生命值降到1时，生命值变成1。
		/// </summary>
        public static string Buff_B_Kaguya_P_0 = "B_Kaguya_P_0";
		/// <summary>
		/// 辉夜的五难题
		/// 当前难题：&a
		/// 当前阶段难题完成次数：&b
		/// 当前阶段难题未完成次数：&c
		/// 辉夜改变阶段时，如果完成次数大于未完成次数，全体友方获得每个难题独特的增益；反之，辉夜获得提升10%攻击力与治疗力的增益。
		/// </summary>
        public static string Buff_B_Kaguya_P_1 = "B_Kaguya_P_1";
		/// <summary>
		/// 两难选择
		/// 被选定为难题「佛御石之钵　-不碎的意志-」的目标。
		/// </summary>
        public static string Buff_B_Kaguya_S_2 = "B_Kaguya_S_2";
		/// <summary>
		/// 出手标记
		/// 这个角色是最后一次使用的手牌的角色。
		/// </summary>
        public static string Buff_B_Kaguya_S_3 = "B_Kaguya_S_3";
		/// <summary>
		/// 伤害统计
		/// </summary>
        public static string Buff_B_Kaguya_S_4 = "B_Kaguya_S_4";
		/// <summary>
		/// 无限的生命之泉
		/// 回合开始时，恢复25%最大体力值。
		/// </summary>
        public static string Buff_B_Kaguya_S_4_0 = "B_Kaguya_S_4_0";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// 本阶段内，辉夜受到伤害量降低，所有抗性提高。
		/// 辉夜受到的伤害量会随着回合结束而增加，所有抗性随着回合结束降低。
		/// 辉夜会发出逐渐强大的攻击。
		/// </summary>
        public static string Buff_B_Kaguya_S_5 = "B_Kaguya_S_5";
		/// <summary>
		/// 难题目标
		/// 使用该角色的技能即可受到难题的连锁治疗。
		/// </summary>
        public static string Buff_B_Kaguya_S_5_0 = "B_Kaguya_S_5_0";
		/// <summary>
		/// 「永夜归返」
		/// 本阶段内，辉夜会在接下来的5回合内发出强大的攻击并在发出最后一次攻击的回合结束时死亡。<color=#red>
		/// 本阶段内，我方不会因为团灭而失败。</color>
		/// 如果每回合结束时没有造成角色死亡，获得额外的奖励。
		/// 如果完成了辉夜的难题，回合开始时获得相对应的露西的帮助。
		/// 成功完成的回合数：&a
		/// 辉夜会在每回合开始时恢复全部生命值。辉夜失去生命值时，生成相当于其失去的生命值20%的防护墙。
		/// </summary>
        public static string Buff_B_Kaguya_S_6 = "B_Kaguya_S_6";
		/// <summary>
		/// 操控永远的力量
		/// 无法行动
		/// 该减益不会被解除。
		/// <color=#919191>被困于永远之中吧！——蓬莱山辉夜</color>
		/// </summary>
        public static string Buff_B_Kaguya_S_6_0 = "B_Kaguya_S_6_0";
		/// <summary>
		/// 「无限的生命之泉」
		/// 成功完成了辉夜的难题「燕的子安贝　-永命线-」，全体友方获得增益。
		/// </summary>
        public static string Buff_B_Kaguya_S_Achieve = "B_Kaguya_S_Achieve";
		/// <summary>
		/// 难题未完成
		/// 未成功完成了辉夜的难题，辉夜获得增益。
		/// </summary>
        public static string Buff_B_Kaguya_S_Fail = "B_Kaguya_S_Fail";
		/// <summary>
		/// 自机狙目标改变
		/// </summary>
        public static string Buff_B_Kaguya_Trace = "B_Kaguya_Trace";
		/// <summary>
		/// 流血
		/// </summary>
        public static string Buff_B_Kaguya_T_10 = "B_Kaguya_T_10";
		/// <summary>
		/// 命中率降低
		/// </summary>
        public static string Buff_B_Kaguya_T_2_1 = "B_Kaguya_T_2_1";
		/// <summary>
		/// 符卡封位
		/// 走位被封住了！要撞子弹了！
		/// </summary>
        public static string Buff_B_Kaguya_T_5_0 = "B_Kaguya_T_5_0";
		/// <summary>
		/// 星星灼烧
		/// </summary>
        public static string Buff_B_Kaguya_T_7 = "B_Kaguya_T_7";
		/// <summary>
		/// 体力值削减
		/// </summary>
        public static string Buff_B_Kaguya_T_9 = "B_Kaguya_T_9";
		/// <summary>
		/// 「不灭赤魂」
		/// 每重生一次，层数+1。每拥有一层「不灭赤魂」，生命上限+12；攻击力、治疗力+1；受到的伤害-1；命中率、暴击率、debuff成功率、抵抗率+5%；回合结束时对所有敌人施加赤魂层数的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>。
		/// </summary>
        public static string Buff_B_Mokou_0 = "B_Mokou_0";
		/// <summary>
		/// 回溯之殇
		/// <color=#919191>
		/// 为什么我的火力减少了0.01？</color>
		/// </summary>
        public static string Buff_B_Mokou_Legacy = "B_Mokou_Legacy";
		/// <summary>
		/// 火焰身躯
		/// 被击中时给双方施加2层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤（&a%）</color>。
		/// </summary>
        public static string Buff_B_Mokou_S_2 = "B_Mokou_S_2";
		/// <summary>
		/// 正直者的试炼
		/// 如果倒计时内没有受到攻击，则将一张aoe攻击形式的灭罪「正直者之死」置入手中；如果受到攻击，对双方施加3层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤（&a%）</color>。
		/// </summary>
        public static string Buff_B_Mokou_S_3 = "B_Mokou_S_3";
		/// <summary>
		/// 「蓬莱人形」
		/// 如果自身有<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，保护体力极限。
		/// </summary>
        public static string Buff_B_Mokou_S_5 = "B_Mokou_S_5";
		/// <summary>
		/// 妹红的保护
		/// </summary>
        public static string Buff_B_Mokou_S_5_0 = "B_Mokou_S_5_0";
		/// <summary>
		/// 轮回「徐福时空」
		/// </summary>
        public static string Buff_B_Mokou_S_6 = "B_Mokou_S_6";
		/// <summary>
		/// ＊这种世道赶紧烧个精光吧！＊
		/// 每回合结束时，对所有敌人施加3次<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，每次1层。
		/// 每次敌人被施加超过层数上限的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>时，立刻结算1次<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>。这次<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>只会造成一半的伤害。
		/// </summary>
        public static string Buff_B_Mokou_S_R_1 = "B_Mokou_S_R_1";
		/// <summary>
		/// 「不死鸟重生」
		/// </summary>
        public static string Buff_B_Mokou_S_R_2 = "B_Mokou_S_R_2";
		/// <summary>
		/// 「涅槃重生」
		/// </summary>
        public static string Buff_B_Mokou_S_R_2_1 = "B_Mokou_S_R_2_1";
		/// <summary>
		/// 符卡冷却
		/// 解除时，将一张不死「火鸟 -凤翼天翔-」加入弃牌库中。
		/// </summary>
        public static string Buff_B_Mokou_S_R_3 = "B_Mokou_S_R_3";
		/// <summary>
		/// <color=red>「火 似 刃 流」</color>
		/// 受到的痛苦伤害减半。
		/// <color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>的攻击力下降效果变为攻击力上升。
		/// </summary>
        public static string Buff_B_Mokou_S_R_EX = "B_Mokou_S_R_EX";
		/// <summary>
		/// 灭罪
		/// 无法攻击藤原妹红以外的目标
		/// 攻击目标时解除。
		/// </summary>
        public static string Buff_B_Mokou_T_2 = "B_Mokou_T_2";
		/// <summary>
		/// 火焰萃取
		/// 行动时，自身每拥有1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，治疗妹红3%最大体力值的体力值。
		/// </summary>
        public static string Buff_B_Mokou_T_9 = "B_Mokou_T_9";
		/// <summary>
		/// 眩晕
		/// 无法行动
		/// </summary>
        public static string Buff_B_Mokou_T_R_3 = "B_Mokou_T_R_3";
		/// <summary>
		/// <color=orange>「月岩笠的诅咒」</color>
		/// 自身对&target造成的伤害降低20%，受到来自&target的伤害降低50%。
		/// 击中&target时，如果其有<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，转移其的1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>到自己身上。
		/// 击杀时或者持续时间结束后，将“<color=orange>时效「月岩笠的诅咒」</color>”技能放入牌库。
		/// </summary>
        public static string Buff_B_Mokou_T_R_4 = "B_Mokou_T_R_4";
		/// <summary>
		/// 难题
		/// 由辉夜所布下的难题。每回合结束时，如果完成了难题，我方获得增益；如果没有完成难题，辉夜获得增益。
		/// </summary>
        public static string SkillKeyword_conundrum = "conundrum";
		/// <summary>
		/// 过热
		/// 妹红拥有标识层数的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>时，结算并移除标识层数的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，触发后续的额外效果。
		/// </summary>
        public static string SkillKeyword_exburn = "exburn";
		/// <summary>
		/// 蓬莱山辉夜
		/// </summary>
        public static string Enemy_Kaguya = "Kaguya";
		/// <summary>
		/// 藤原妹红
		/// Passive:
		/// 每次被击中时，如果受到伤害大于0，获得1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>。
		/// 每次体力低于0受到致命伤害时，无效此伤害，清除自身所有DEBUFF并提升全属性，然后恢复全部生命值，一场战斗最多生效等级除以2（向上取整）的次数。
		/// </summary>
        public static string Character_Mokou = "Mokou";
        public static string SimpleCampDialogue_CampDial_Mokou_Hein = "CampDial_Mokou_Hein";
        public static string SimpleCampDialogue_CampDial_Mokou_Joey = "CampDial_Mokou_Joey";
        public static string SimpleCampDialogue_CampDial_Mokou_Sizz = "CampDial_Mokou_Sizz";
        public static string SimpleCampDialogue_CampDial_Mokou_Trisha = "CampDial_Mokou_Trisha";
        public static string SimpleCampDialogue_CampDial_Mokou_Miss = "CampDial_Mokou_Miss";
        public static string SimpleCampDialogue_CampDial_Mokou_Azar = "CampDial_Mokou_Azar";
        public static string SimpleCampDialogue_CampDial_Mokou_Lian = "CampDial_Mokou_Lian";
        public static string SimpleCampDialogue_CampDial_Mokou_Pheonix = "CampDial_Mokou_Pheonix";
        public static string SimpleCampDialogue_CampDial_Mokou_Priest = "CampDial_Mokou_Priest";
        public static string SimpleCampDialogue_CampDial_Mokou_Iron = "CampDial_Mokou_Iron";
        public static string SimpleCampDialogue_CampDial_Mokou_Charon = "CampDial_Mokou_Charon";
        public static string SimpleCampDialogue_CampDial_Mokou_SilverStein = "CampDial_Mokou_SilverStein";
        public static string SimpleCampDialogue_CampDial_Mokou_Huz = "CampDial_Mokou_Huz";
        public static string SimpleCampDialogue_CampDial_Mokou_Red = "CampDial_Mokou_Red";
        public static string SimpleCampDialogue_CampDial_Mokou_Blue = "CampDial_Mokou_Blue";
        public static string SimpleCampDialogue_CampDial_Mokou_Narhan = "CampDial_Mokou_Narhan";
        public static string SimpleCampDialogue_CampDial_Mokou_Johan = "CampDial_Mokou_Johan";
        public static string SimpleCampDialogue_CampDial_Mokou_Ilya = "CampDial_Mokou_Ilya";
        public static string SimpleCampDialogue_CampDial_Mokou_Leryn = "CampDial_Mokou_Leryn";
        public static string SimpleCampDialogue_CampDial_Mokou_Momori = "CampDial_Mokou_Momori";
        public static string SimpleCampDialogue_CampDial_Mokou_Patchouli = "CampDial_Mokou_Patchouli";
        public static string SimpleCampDialogue_CampDial_Mokou_RemiliaScarlet = "CampDial_Mokou_RemiliaScarlet";
		/// <summary>
		/// 绀珠之药
		/// 当友军在濒死的情况下受到伤害时，免疫此次伤害，将体力值恢复至1点。（每场战斗中，每个友方最多触发1次）
		/// <color=#919191>模糊了生与死的界限的危险药物，过多使用会丧失对死亡的畏惧感，因此严苛地限制了使用次数。</color>
		/// </summary>
        public static string Item_Passive_Mokou_Legacy = "Mokou_Legacy";
		/// <summary>
		/// 不死鸟之尾
		/// 受到的伤害-2
		/// 被击中时给予攻击者1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤（100%）</color>。如果装备者是藤原妹红，额外给予攻击者和自身1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤（100%）</color>。
		/// 根据装备角色的<color=purple>痛苦成功率</color>增加概率。
		/// </summary>
        public static string Item_Equip_Mokou_Plume = "Mokou_Plume";
        public static string EnemyQueue_Queue_Kaguya = "Queue_Kaguya";
        public static string SkillEffect_SE_Mokou_TBT_1 = "SE_Mokou_TBT_1";
        public static string SkillEffect_SE_S_S_Mokou_1 = "SE_S_S_Mokou_1";
        public static string SkillEffect_SE_S_S_Mokou_1_0 = "SE_S_S_Mokou_1_0";
        public static string SkillEffect_SE_S_S_Mokou_2 = "SE_S_S_Mokou_2";
        public static string SkillEffect_SE_S_S_Mokou_5 = "SE_S_S_Mokou_5";
        public static string SkillEffect_SE_S_S_Mokou_6 = "SE_S_S_Mokou_6";
        public static string SkillEffect_SE_S_S_Mokou_7 = "SE_S_S_Mokou_7";
        public static string SkillEffect_SE_S_S_Mokou_8 = "SE_S_S_Mokou_8";
        public static string SkillEffect_SE_S_S_Mokou_8_0 = "SE_S_S_Mokou_8_0";
        public static string SkillEffect_SE_S_S_Mokou_R_1 = "SE_S_S_Mokou_R_1";
        public static string SkillEffect_SE_S_S_Mokou_R_2 = "SE_S_S_Mokou_R_2";
        public static string SkillEffect_SE_S_S_Mokou_R_3 = "SE_S_S_Mokou_R_3";
        public static string SkillEffect_SE_S_S_Mokou_R_EX = "SE_S_S_Mokou_R_EX";
        public static string SkillEffect_SE_Tick_B_Kaguya_T_10 = "SE_Tick_B_Kaguya_T_10";
        public static string SkillEffect_SE_Tick_B_Kaguya_T_9 = "SE_Tick_B_Kaguya_T_9";
        public static string SkillEffect_SE_Tick_B_Mokou_T_R_4 = "SE_Tick_B_Mokou_T_R_4";
        public static string SkillEffect_SE_T_S_Kaguya_1 = "SE_T_S_Kaguya_1";
        public static string SkillEffect_SE_T_S_Kaguya_10 = "SE_T_S_Kaguya_10";
        public static string SkillEffect_SE_T_S_Kaguya_11 = "SE_T_S_Kaguya_11";
        public static string SkillEffect_SE_T_S_Kaguya_1_0 = "SE_T_S_Kaguya_1_0";
        public static string SkillEffect_SE_T_S_Kaguya_1_1 = "SE_T_S_Kaguya_1_1";
        public static string SkillEffect_SE_T_S_Kaguya_1_2 = "SE_T_S_Kaguya_1_2";
        public static string SkillEffect_SE_T_S_Kaguya_1_Left = "SE_T_S_Kaguya_1_Left";
        public static string SkillEffect_SE_T_S_Kaguya_1_Right = "SE_T_S_Kaguya_1_Right";
        public static string SkillEffect_SE_T_S_Kaguya_2_0 = "SE_T_S_Kaguya_2_0";
        public static string SkillEffect_SE_T_S_Kaguya_2_1 = "SE_T_S_Kaguya_2_1";
        public static string SkillEffect_SE_T_S_Kaguya_2_2 = "SE_T_S_Kaguya_2_2";
        public static string SkillEffect_SE_T_S_Kaguya_3_0 = "SE_T_S_Kaguya_3_0";
        public static string SkillEffect_SE_T_S_Kaguya_3_1 = "SE_T_S_Kaguya_3_1";
        public static string SkillEffect_SE_T_S_Kaguya_3_2 = "SE_T_S_Kaguya_3_2";
        public static string SkillEffect_SE_T_S_Kaguya_4_0 = "SE_T_S_Kaguya_4_0";
        public static string SkillEffect_SE_T_S_Kaguya_4_1 = "SE_T_S_Kaguya_4_1";
        public static string SkillEffect_SE_T_S_Kaguya_4_2 = "SE_T_S_Kaguya_4_2";
        public static string SkillEffect_SE_T_S_Kaguya_5_0 = "SE_T_S_Kaguya_5_0";
        public static string SkillEffect_SE_T_S_Kaguya_5_1 = "SE_T_S_Kaguya_5_1";
        public static string SkillEffect_SE_T_S_Kaguya_5_2 = "SE_T_S_Kaguya_5_2";
        public static string SkillEffect_SE_T_S_Kaguya_5_3 = "SE_T_S_Kaguya_5_3";
        public static string SkillEffect_SE_T_S_Kaguya_5_4 = "SE_T_S_Kaguya_5_4";
        public static string SkillEffect_SE_T_S_Kaguya_5_4_0 = "SE_T_S_Kaguya_5_4_0";
        public static string SkillEffect_SE_T_S_Kaguya_6 = "SE_T_S_Kaguya_6";
        public static string SkillEffect_SE_T_S_Kaguya_7 = "SE_T_S_Kaguya_7";
        public static string SkillEffect_SE_T_S_Kaguya_8 = "SE_T_S_Kaguya_8";
        public static string SkillEffect_SE_T_S_Kaguya_9 = "SE_T_S_Kaguya_9";
        public static string SkillEffect_SE_T_S_Kaguya_Difficulty_2 = "SE_T_S_Kaguya_Difficulty_2";
        public static string SkillEffect_SE_T_S_Kaguya_End_1_0 = "SE_T_S_Kaguya_End_1_0";
        public static string SkillEffect_SE_T_S_Kaguya_End_1_1 = "SE_T_S_Kaguya_End_1_1";
        public static string SkillEffect_SE_T_S_Kaguya_End_2_0 = "SE_T_S_Kaguya_End_2_0";
        public static string SkillEffect_SE_T_S_Kaguya_End_2_1 = "SE_T_S_Kaguya_End_2_1";
        public static string SkillEffect_SE_T_S_Kaguya_End_3_0 = "SE_T_S_Kaguya_End_3_0";
        public static string SkillEffect_SE_T_S_Kaguya_End_4_0 = "SE_T_S_Kaguya_End_4_0";
        public static string SkillEffect_SE_T_S_Kaguya_End_4_1 = "SE_T_S_Kaguya_End_4_1";
        public static string SkillEffect_SE_T_S_Kaguya_End_5 = "SE_T_S_Kaguya_End_5";
        public static string SkillEffect_SE_T_S_Kaguya_End_aoe = "SE_T_S_Kaguya_End_aoe";
        public static string SkillEffect_SE_T_S_Kaguya_Lucy_0 = "SE_T_S_Kaguya_Lucy_0";
        public static string SkillEffect_SE_T_S_Kaguya_Lucy_2 = "SE_T_S_Kaguya_Lucy_2";
        public static string SkillEffect_SE_T_S_Kaguya_Lucy_3 = "SE_T_S_Kaguya_Lucy_3";
        public static string SkillEffect_SE_T_S_Kaguya_Lucy_4 = "SE_T_S_Kaguya_Lucy_4";
        public static string SkillEffect_SE_T_S_Mokou_2 = "SE_T_S_Mokou_2";
        public static string SkillEffect_SE_T_S_Mokou_3 = "SE_T_S_Mokou_3";
        public static string SkillEffect_SE_T_S_Mokou_3_0 = "SE_T_S_Mokou_3_0";
        public static string SkillEffect_SE_T_S_Mokou_4 = "SE_T_S_Mokou_4";
        public static string SkillEffect_SE_T_S_Mokou_7 = "SE_T_S_Mokou_7";
        public static string SkillEffect_SE_T_S_Mokou_8_0 = "SE_T_S_Mokou_8_0";
        public static string SkillEffect_SE_T_S_Mokou_9 = "SE_T_S_Mokou_9";
        public static string SkillEffect_SE_T_S_Mokou_R_3 = "SE_T_S_Mokou_R_3";
        public static string SkillEffect_SE_T_S_Mokou_R_4 = "SE_T_S_Mokou_R_4";
		/// <summary>
		/// <color=orange>过热2：——抽取1个技能，回复1点法力值。</color>
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_Mokou_0 = "SkillEn_Mokou_0";
		/// <summary>
		/// 妹红每拥有1层[不灭赤魂]，造成的伤害增加20%。
		/// 1费及以上的攻击技能
		/// </summary>
        public static string SkillExtended_SkillEn_Mokou_1 = "SkillEn_Mokou_1";
        public static string SkillExtended_SkillEn_S_Mokou_R_3 = "SkillEn_S_Mokou_R_3";
		/// <summary>
		/// 操控永远程度的能力
		/// </summary>
        public static string Skill_SP_Kaguya_ChangePhase = "SP_Kaguya_ChangePhase";
		/// <summary>
		/// 刀弹
		/// </summary>
        public static string Skill_S_Kaguya_10 = "S_Kaguya_10";
		/// <summary>
		/// 札弹
		/// </summary>
        public static string Skill_S_Kaguya_11 = "S_Kaguya_11";
        public static string Skill_S_Kaguya_1_0 = "S_Kaguya_1_0";
        public static string Skill_S_Kaguya_1_1 = "S_Kaguya_1_1";
        public static string Skill_S_Kaguya_1_2 = "S_Kaguya_1_2";
		/// <summary>
		/// 神宝「耀眼的龙玉」
		/// 使用后，继续对目标左边的角色使用此技能，但是技能倍率减少25%，重复2次。
		/// </summary>
        public static string Skill_S_Kaguya_1_Left = "S_Kaguya_1_Left";
		/// <summary>
		/// 神宝「耀眼的龙玉」
		/// 使用后，继续对目标右边的角色使用此技能，但是技能倍率减少25%，重复2次。
		/// </summary>
        public static string Skill_S_Kaguya_1_Right = "S_Kaguya_1_Right";
		/// <summary>
		/// 难题「龙颈之玉 -五色的弹丸-」
		/// 按下回合结束按钮时，如果至少一半的角色没有体力极限（向上取整）， 超额恢复所有友方8点体力值；反之，下一回合开始时辉夜恢复10%最大生命值。
		/// </summary>
        public static string Skill_S_Kaguya_1_S = "S_Kaguya_1_S";
		/// <summary>
		/// 神宝「佛体的金刚石」
		/// </summary>
        public static string Skill_S_Kaguya_2_0 = "S_Kaguya_2_0";
		/// <summary>
		/// 鳞弹-自机狙
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_2_1 = "S_Kaguya_2_1";
		/// <summary>
		/// 三连星星弹
		/// 本技能会重复释放3次。
		/// </summary>
        public static string Skill_S_Kaguya_2_2 = "S_Kaguya_2_2";
		/// <summary>
		/// 难题「佛御石之钵 -不碎的意志-」
		/// 本阶段内，回合开始时随机指定一名角色，按下回合结束按钮时，如果其本回合内没有使用过<b>手中的</b>技能，下一回合开始时回复1点法力值，抽取1个技能；反之，下一回合开始时法力值减少1点，随机丢弃1个手中的技能。
		/// </summary>
        public static string Skill_S_Kaguya_2_S = "S_Kaguya_2_S";
		/// <summary>
		/// 神宝「火蜥蜴之盾」
		/// </summary>
        public static string Skill_S_Kaguya_3_0 = "S_Kaguya_3_0";
		/// <summary>
		/// 椭圆玉弹-自机狙
		/// 对目标重复释放3次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_3_1 = "S_Kaguya_3_1";
		/// <summary>
		/// 限位激光-自机狙
		/// 对目标重复释放1次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_3_2 = "S_Kaguya_3_2";
		/// <summary>
		/// 难题「火鼠的皮衣 -不焦躁的内心-」
		/// 按下回合结束按钮时，如果最后出牌的人没有手牌，则清除所有友方的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>；反之，再对所有友方施加2层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>。
		/// </summary>
        public static string Skill_S_Kaguya_3_S = "S_Kaguya_3_S";
		/// <summary>
		/// 神宝「无限的生命之泉」
		/// 优先攻击不处于眩晕状态的敌人。
		/// </summary>
        public static string Skill_S_Kaguya_4_0 = "S_Kaguya_4_0";
		/// <summary>
		/// 限位小玉弹
		/// </summary>
        public static string Skill_S_Kaguya_4_1 = "S_Kaguya_4_1";
		/// <summary>
		/// 二连星星弹
		/// 本技能会重复释放2次。
		/// </summary>
        public static string Skill_S_Kaguya_4_2 = "S_Kaguya_4_2";
		/// <summary>
		/// 难题「燕的子安贝 -永命线-」
		/// 本回合内造成的伤害：&a
		/// 按下回合结束按钮时，如果<b>本回合内造成的伤害</b>大于辉夜最大生命值的20%（&b），则解除所有友军的干扰减益与辉夜的“无限的生命之泉”增益状态；反之随机对1个不处于眩晕状态的友方角色造成无法抵抗的眩晕。
		/// </summary>
        public static string Skill_S_Kaguya_4_S = "S_Kaguya_4_S";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// </summary>
        public static string Skill_S_Kaguya_5_0 = "S_Kaguya_5_0";
		/// <summary>
		/// 反弹鳞弹-自机狙
		/// 对目标重复释放6次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_5_1 = "S_Kaguya_5_1";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// </summary>
        public static string Skill_S_Kaguya_5_2 = "S_Kaguya_5_2";
		/// <summary>
		/// 使魔自机狙
		/// 对目标重复释放5次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_5_3 = "S_Kaguya_5_3";
		/// <summary>
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// 对目标两侧的角色造成50%的溅射伤害。
		/// </summary>
        public static string Skill_S_Kaguya_5_4 = "S_Kaguya_5_4";
		/// <summary>
		/// 溅射攻击
		/// </summary>
        public static string Skill_S_Kaguya_5_4_0 = "S_Kaguya_5_4_0";
		/// <summary>
		/// 难题「蓬莱的弹枝 -七色的弹幕-」
		/// 本阶段内，每次使用手中的技能后，下一个使用的技能的拥有者（露西除外）如果不是该技能的拥有者的左右的角色，其受到&a点（辉夜50%攻击力）的伤害；如果是，连锁治疗其&b点（辉夜33%攻击力）体力值。
		/// 回合结束时，如果治疗次数大于伤害次数，视为完成难题。
		/// 治疗次数：&c
		/// 伤害次数：&d
		/// </summary>
        public static string Skill_S_Kaguya_5_S = "S_Kaguya_5_S";
		/// <summary>
		/// 小玉弹
		/// </summary>
        public static string Skill_S_Kaguya_6 = "S_Kaguya_6";
		/// <summary>
		/// 星星弹
		/// </summary>
        public static string Skill_S_Kaguya_7 = "S_Kaguya_7";
		/// <summary>
		/// 椭弹
		/// </summary>
        public static string Skill_S_Kaguya_8 = "S_Kaguya_8";
		/// <summary>
		/// 蝶弹
		/// </summary>
        public static string Skill_S_Kaguya_9 = "S_Kaguya_9";
		/// <summary>
		/// 新难题「竹取物语」
		/// 立即检查一次当前难题完成情况。
		/// 结算当前难题，并进入下一阶段。
		/// </summary>
        public static string Skill_S_Kaguya_ChangePhase = "S_Kaguya_ChangePhase";
		/// <summary>
		/// Normal难度
		/// 面向一般人的难度模式。
		/// <color=#919191>将面对相当于普通难度弹幕的程度的辉夜的攻击。</color>
		/// </summary>
        public static string Skill_S_Kaguya_Difficulty_0 = "S_Kaguya_Difficulty_0";
		/// <summary>
		/// Lunatic难度
		/// 辉夜大部分的面板属性提升，每个阶段会进行额外的行动，不推荐给任何人尝试程度的难度。
		/// <color=#919191>将面对相当于疯狂难度弹幕的程度的辉夜的攻击，在如潮水一般的攻击下生存下来吧！</color>
		/// </summary>
        public static string Skill_S_Kaguya_Difficulty_1 = "S_Kaguya_Difficulty_1";
		/// <summary>
		/// 决斗！藤原妹红VS蓬莱山辉夜
		/// 妹红将独自与辉夜决斗，除了妹红以外的调查员仅在这场战斗中无法战斗。（Lunatic难度）
		/// 在这场战斗中，妹红将发挥出全力。
		/// </summary>
        public static string Skill_S_Kaguya_Difficulty_2 = "S_Kaguya_Difficulty_2";
		/// <summary>
		/// Debug模式
		/// 死吧辉夜，这就是管理员的力量！
		/// </summary>
        public static string Skill_S_Kaguya_Difficulty_Debug = "S_Kaguya_Difficulty_Debug";
		/// <summary>
		/// 「永夜归返　-待宵-」
		/// </summary>
        public static string Skill_S_Kaguya_End_1_0 = "S_Kaguya_End_1_0";
		/// <summary>
		/// 「永夜归返　-初月-」
		/// 对目标重复释放5次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_End_1_1 = "S_Kaguya_End_1_1";
		/// <summary>
		/// 「永夜归返　-子时四刻-」
		/// </summary>
        public static string Skill_S_Kaguya_End_2_0 = "S_Kaguya_End_2_0";
		/// <summary>
		/// 「永夜归返　-子之刻-」
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_End_2_1 = "S_Kaguya_End_2_1";
		/// <summary>
		/// 「永夜归返　-丑时四刻-」
		/// </summary>
        public static string Skill_S_Kaguya_End_3_0 = "S_Kaguya_End_3_0";
		/// <summary>
		/// 「永夜归返　-寅时四刻-」
		/// </summary>
        public static string Skill_S_Kaguya_End_4_0 = "S_Kaguya_End_4_0";
		/// <summary>
		/// 「永夜归返　-寅之刻-」
		/// 对目标重复释放7次。
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string Skill_S_Kaguya_End_4_1 = "S_Kaguya_End_4_1";
		/// <summary>
		/// 「永夜归返　-世间开明-」
		/// 使用时，结算并移除本回合之前所有弹幕所施加的痛苦减益。
		/// </summary>
        public static string Skill_S_Kaguya_End_5 = "S_Kaguya_End_5";
		/// <summary>
		/// 「永夜归返」
		/// 记录下当前法力值、全队的HP、体力极限、增益状态、减益状态。将一张2费的使用后放逐的「永夜归返　-世间开明-」加入手卡。
		/// </summary>
        public static string Skill_S_Kaguya_LucyRare = "S_Kaguya_LucyRare";
		/// <summary>
		/// 「永夜归返　-世间开明-」
		/// 将所记录下来的一切都还原成记录时的状态。
		/// </summary>
        public static string Skill_S_Kaguya_LucyRare_0 = "S_Kaguya_LucyRare_0";
		/// <summary>
		/// 「永夜归返」-储存的角色列表
		/// 费用：&a
		/// &b
		/// </summary>
        public static string Skill_S_Kaguya_LucyRare_1 = "S_Kaguya_LucyRare_1";
		/// <summary>
		/// 「永夜归返」-储存的Buff列表
		/// &a
		/// </summary>
        public static string Skill_S_Kaguya_LucyRare_2 = "S_Kaguya_LucyRare_2";
		/// <summary>
		/// 「永夜归返」-储存的Debuff列表
		/// &a
		/// </summary>
        public static string Skill_S_Kaguya_LucyRare_3 = "S_Kaguya_LucyRare_3";
		/// <summary>
		/// 露西的复现-神宝「耀眼的龙玉」
		/// <color=#919191>你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西</color>
		/// </summary>
        public static string Skill_S_Kaguya_Lucy_0 = "S_Kaguya_Lucy_0";
		/// <summary>
		/// 露西的复现-神宝「佛体的金刚石」
		/// 解除所有友军的过载，抽2个技能，恢复2点费用。
		/// L难度下，改为不再解除过载，抽1个技能，恢复1点费用。
		/// <color=#919191>你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西</color>
		/// </summary>
        public static string Skill_S_Kaguya_Lucy_1 = "S_Kaguya_Lucy_1";
		/// <summary>
		/// 露西的复现-神宝「火蜥蜴之盾」
		/// <color=#919191>你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西</color>
		/// </summary>
        public static string Skill_S_Kaguya_Lucy_2 = "S_Kaguya_Lucy_2";
		/// <summary>
		/// 露西的复现-神宝「无限的生命之泉」
		/// <color=#919191>你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西</color>
		/// </summary>
        public static string Skill_S_Kaguya_Lucy_3 = "S_Kaguya_Lucy_3";
		/// <summary>
		/// 露西的复现-神宝「蓬莱的玉枝　-梦色之乡-」
		/// <color=#919191>你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西</color>
		/// </summary>
        public static string Skill_S_Kaguya_Lucy_4 = "S_Kaguya_Lucy_4";
		/// <summary>
		/// 焰符「自灭火焰大旋风」
		/// <color=orange>过热：2——恢复一点费用</color>
		/// 使用后本回合内可再释放一次，再次释放的焰符「自灭火焰大旋风」造成的伤害与施加的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>层数变为一半。
		/// </summary>
        public static string Skill_S_Mokou_1 = "S_Mokou_1";
		/// <summary>
		/// 焰符「自灭火焰大旋风」
		/// <color=orange>过热：2——恢复一点费用</color>
		/// </summary>
        public static string Skill_S_Mokou_1_0 = "S_Mokou_1_0";
        public static string SkillEffect_SE_Mokou_1_T = "SE_Mokou_1_T";
        public static string SkillEffect_SE_Mokou_1_0_T = "SE_Mokou_1_0_T";
		/// <summary>
		/// <sprite name="Mokou_B_Mokou_T_1">烧伤
		/// </summary>
        public static string Buff_B_Mokou_T_1 = "B_Mokou_T_1";
		/// <summary>
		/// 藤原「灭罪寺院伤」
		/// <color=orange>过热：3——对具有<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>的目标施加[灭罪]而非[发怒！]。获得[蓬莱人形]增益。</color>
		/// 给与所有敌人[发怒！]。
		/// 如果只有1个目标，给予的层数+1。
		/// </summary>
        public static string Skill_S_Mokou_2 = "S_Mokou_2";
		/// <summary>
		/// 灭罪「正直者之死」
		/// 使用时，给予目标‘发怒！’。如果倒计时内没有受到攻击，则将一张本回合内0费，指向所有敌人的附带迅速的灭罪「正直者之死」置入手中，附带一回合后放逐；如果受到攻击，则对双方施加3层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>（仅生效一次）。
		/// </summary>
        public static string Skill_S_Mokou_3 = "S_Mokou_3";
		/// <summary>
		/// 灭罪「正直者之死」
		/// </summary>
        public static string Skill_S_Mokou_3_0 = "S_Mokou_3_0";
		/// <summary>
		/// 不灭「不死鸟之尾」
		/// <color=orange>过热：4——每重复释放一次，抽一张牌。</color>
		/// 根据自身的赤魂层数重复释放此技能。
		/// 重复释放的不灭「不死鸟之尾」造成一半伤害。
		/// </summary>
        public static string Skill_S_Mokou_4 = "S_Mokou_4";
		/// <summary>
		/// 「蓬莱人形」
		/// <color=orange>过热：3——给予全队2回合的体力极限保护。</color>
		/// 对自身施加&a（不灭赤魂层数+1）层数的<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>，治疗自身&b%（（不灭赤魂层数+1）*20%）的最大体力值（&c）。
		/// </summary>
        public static string Skill_S_Mokou_5 = "S_Mokou_5";
		/// <summary>
		/// 不死「徐福时空」
		/// 使用后，不灭赤魂层数减少1层（可以再次复活1次）。
		/// </summary>
        public static string Skill_S_Mokou_6 = "S_Mokou_6";
		/// <summary>
		/// 咒符「无差别放火之符」
		/// <color=orange>过热：3——所有敌人的痛苦减益持续时间增加1回合。</color>
		/// 自身有剩余体力极限时，多施加1层<color=purple><sprite name="Mokou_B_Mokou_T_1">烧伤</color>。
		/// </summary>
        public static string Skill_S_Mokou_7 = "S_Mokou_7";
		/// <summary>
		/// 惜命「不死之身的舍身击」
		/// <color=orange>过热：2——额外加入一张「不死之身的舍身击」加入手牌。</color>
		/// 将一张「不死之身的舍身击」加入手牌。
		/// </summary>
        public static string Skill_S_Mokou_8 = "S_Mokou_8";
		/// <summary>
		/// 「不死之身的舍身击」
		/// 造成相当于自身最大体力值75%（&a）的额外伤害。
		/// </summary>
        public static string Skill_S_Mokou_8_0 = "S_Mokou_8_0";
		/// <summary>
		/// 不死「凯风快晴飞翔蹴」
		/// <color=orange>过热：1——将一张不死「凯风快晴飞翔蹴」置入手中，附带一回合后弃牌，放逐。</color>
		/// </summary>
        public static string Skill_S_Mokou_9 = "S_Mokou_9";
		/// <summary>
		/// 烈火汲取
		/// <color=orange>过热：2——抽取1个技能并恢复1点法力值。</color>
		/// 抽取1个技能并恢复1点法力值。
		/// </summary>
        public static string Skill_S_Mokou_LucyD_1 = "S_Mokou_LucyD_1";
		/// <summary>
		/// 「这不知是第几次的生命，燃烧殆尽吧」
		/// </summary>
        public static string Skill_S_Mokou_R_1 = "S_Mokou_R_1";
		/// <summary>
		/// 「不死鸟重生」
		/// 不灭赤魂层数归0（可以再次重生）。
		/// </summary>
        public static string Skill_S_Mokou_R_2 = "S_Mokou_R_2";
		/// <summary>
		/// 不死「火鸟 -凤翼天翔-」
		/// 使用后立即触发一次重生，如果自身已经无法继续重生，则改为造成相当于自身100%最大体力值的<color=purple>痛苦伤害</color>。
		/// 自身每拥有1层[不灭赤魂]，手中的此卡减少1点费用。
		/// 这张卡只造成25%的伤害。
		/// </summary>
        public static string Skill_S_Mokou_R_3 = "S_Mokou_R_3";
		/// <summary>
		/// <color=orange>时效「月岩笠的诅咒」</color>
		/// 若目标抵抗了该技能的“<color=orange>「月岩笠的诅咒」</color>”减益，在弃牌库中生成“<color=orange>时效「月岩笠的诅咒」</color>”技能。
		/// <color=#919191>没留在历史上的杀人事件。到了现代很多未解决的杀人事件都已经过了时效。只要不被任何人知道就不算有罪喔。</color>
		/// </summary>
        public static string Skill_S_Mokou_R_4 = "S_Mokou_R_4";
		/// <summary>
		/// <color=red>「火 似 刃 流」</color>
		/// <color=#919191>哪怕是现在，我也仍然记得一千三百年前的那个黑暗的夜晚。即使是这个被罪恶的意识所折磨的永恒现实，我也仍会继续活下去。</color>
		/// </summary>
        public static string Skill_S_Mokou_R_EX = "S_Mokou_R_EX";
		/// <summary>
		/// 自机狙
		/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
		/// </summary>
        public static string SkillKeyword_Trace_barrage = "Trace_barrage";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// ......偽の月と偽物が対なのが、よく似合いますよ『輝夜様』。
		/// Chinese:
		/// ……虚伪的月配上虚伪的人，和我们很相称不是吗，「辉夜姬」。
		/// Chinese-TW:
		/// ……虛偽的月配上虛偽的人，和我們很相稱不是嗎，「輝夜姬」。
		/// </summary>
        public static string BattleDiaEirinDiaGood1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Good1");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// ......どうしたの、永琳？
		/// Chinese:
		/// ……这是怎么回事，永琳？
		/// Chinese-TW:
		/// ……這是怎麼回事，永琳？
		/// </summary>
        public static string BattleDiaEirinDiaStart1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// あなたも私を裏切ったの？
		/// Chinese:
		/// 难道你也背叛我了吗？
		/// Chinese-TW:
		/// 難道你也背叛我了嗎？
		/// </summary>
        public static string BattleDiaEirinDiaStart2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// ああ、はははは。なんて愚かね。 
		/// Chinese:
		/// 啊哈哈哈哈。真是愚蠢呢。
		/// Chinese-TW:
		/// 啊哈哈哈哈。 真是愚蠢呢。
		/// </summary>
        public static string BattleDiaEirinDiaStart3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// 口調は姫様とまったく同じなのに、自分が『偽物』であることにさえ気づいていない哀れな存在。
		/// Chinese:
		/// 连自己是「伪物」都不知道的可怜虫。说话语气倒是跟公主一模一样。
		/// Chinese-TW:
		/// 連自己是「偽物」都不知道的可憐蟲。 說話語氣倒是跟公主一模一樣。
		/// </summary>
        public static string BattleDiaEirinDiaStart4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// 永琳、何言ってるの、一体何なの… 
		/// Chinese:
		/// 你在说什么啊、永琳，到底……
		/// Chinese-TW:
		/// 你在說什麼啊、永琳，到底……
		/// </summary>
        public static string BattleDiaEirinDiaStart5 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start5");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// いい機会です。私は姫様と戦ったことがないので、 「あなた」の力が私を満足させることを願っています。 
		/// Chinese:
		/// 正好。我还从来没有和公主交手过。希望「你」的力量能让我满意。
		/// Chinese-TW:
		/// 正好。 我還從來沒有和公主交手過。 希望「你」的力量能讓我滿意。
		/// </summary>
        public static string BattleDiaEirinDiaStart6 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start6");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// さあ、満月の下で死力を尽くして戦いましょう！ 
		/// Chinese:
		/// 来，在这满月之下死战到底吧！
		/// Chinese-TW:
		/// 來，在這滿月之下死戰到底吧！
		/// </summary>
        public static string BattleDiaEirinDiaStart7 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start7");
		/// <summary>
		/// Korean:
		/// 난제완료
		/// English:
		/// Impossible Request completed
		/// Japanese:
		/// 難題達成
		/// Chinese:
		/// 难题完成
		/// Chinese-TW:
		/// 難題完成
		/// </summary>
        public static string BattleDiaKaguyaAchieve => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Achieve");
		/// <summary>
		/// Korean:
		/// 난제미완료
		/// English:
		/// Impossible Request not completed
		/// Japanese:
		/// 難題未達成
		/// Chinese:
		/// 难题未完成
		/// Chinese-TW:
		/// 難題未完成
		/// </summary>
        public static string BattleDiaKaguyaFail => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Fail");
		/// <summary>
		/// Korean:
		/// 주문 해제
		/// English:
		/// Japanese:
		/// 詠唱解除
		/// Chinese:
		/// 吟唱解除
		/// Chinese-TW:
		/// 吟唱解除
		/// </summary>
        public static string BattleDiaKaguyaNoEnd => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/NoEnd");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// もう一人の......私？ 偽物はどこから来たの？
		/// Chinese:
		/// 另一个……我？什么地方来的冒牌货吗？
		/// Chinese-TW:
		/// 另一個……我？ 什麼地方來的冒牌貨嗎？
		/// </summary>
        public static string BattleDiaKaguyaDiaStart1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// ああ、あなたはここに閉じ込められていて何も知らないのね。 
		/// Chinese:
		/// 呵呵，看来你一直被困在这里，什么都不知道呢。
		/// Chinese-TW:
		/// 呵呵，看來你一直被困在這裡，什麼都不知道呢。
		/// </summary>
        public static string BattleDiaKaguyaDiaStart2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// 真実を見せてあげる。
		/// Chinese:
		/// 事到如今，让你见识下所谓的真相吧。
		/// Chinese-TW:
		/// 事到如今，讓你見識下所謂的真相吧。
		/// </summary>
        public static string BattleDiaKaguyaDiaStart3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// ただの偽物が、よくもそんな戯言を言う。
		/// Chinese:
		/// 区区冒牌货，竟在此大放厥词。
		/// Chinese-TW:
		/// 區區冒牌貨，竟在此大放厥詞。
		/// </summary>
        public static string BattleDiaKaguyaDiaStart4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// 本物の月がもたらす狂気を教えてあげる！ 
		/// Chinese:
		/// 让你见识一下吧，真实之月所带来的毒气！
		/// Chinese-TW:
		/// 讓你見識一下吧，真實之月所帶來的毒氣！
		/// </summary>
        public static string BattleDiaKaguyaDiaStart5 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start5");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// 残念ね。本物の満月は私にしか見えないの！
		/// Chinese:
		/// 真是遗憾。真正的满月只有在我这里才能看得到！
		/// Chinese-TW:
		/// 真是遺憾。 真正的滿月只有在我這裡才能看得到！
		/// </summary>
        public static string BattleDiaKaguyaDiaStart6 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start6");
		/// <summary>
		/// Korean:
		/// 나를 화나게 하다니.
		/// English:
		/// You made me angry
		/// Japanese:
		/// お前たちは私を怒らせた。
		/// Chinese:
		/// 你们惹老子生气了
		/// Chinese-TW:
		/// 你們惹老子生氣了
		/// </summary>
        public static string BattleDiaMokouAngry1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Angry1");
		/// <summary>
		/// Korean:
		/// 각오는 됐겠지!
		/// English:
		/// Be aware!
		/// Japanese:
		/// かかってこい！
		/// Chinese:
		/// 做好觉悟吧！
		/// Chinese-TW:
		/// 做好覺悟吧！
		/// </summary>
        public static string BattleDiaMokouAngry2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Angry2");
		/// <summary>
		/// Korean:
		/// <color=red>「부활」</color>
		/// English:
		/// <color=red>「Resurrection」</color>
		/// Japanese:
		/// <color=red>「リザレクション」</color>
		/// Chinese:
		/// <color=red>「复活」</color>
		/// Chinese-TW:
		/// <color=red>「复活」</color>
		/// </summary>
        public static string BattleDiaMokouRebirth => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Rebirth");
		/// <summary>
		/// Korean:
		/// 모코우의 레어 스킬을 선택해 손에 넣습니다.
		/// English:
		/// Choose 1 of rare skills from Mokou to add to your hand
		/// Japanese:
		/// 藤原妹紅のレアスキル3つから1つ選んで手札に加える
		/// Chinese:
		/// 选择一张妹红的稀有技能加入手卡
		/// Chinese-TW:
		/// 選擇一張妹紅的稀有技能加入手卡
		/// </summary>
        public static string BattleDiaMokouModeChoose1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Choose1");
		/// <summary>
		/// Korean:
		/// 어머, 이번에는 내가 이긴 것 같네.
		/// English:
		/// Hey, it seems like I won this time.
		/// Japanese:
		/// どうやら今回は私の勝ちみたいね。
		/// Chinese:
		/// 诶呀，看来这次还是我赢下来了呢。
		/// Chinese-TW:
		/// 誒呀，看來這次還是我贏下來了呢。
		/// </summary>
        public static string BattleDiaMokouModeNormal1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal1");
		/// <summary>
		/// Korean:
		/// 그럼 여기까지만 할까.
		/// English:
		/// So, if you want to know the answer, come back next time.
		/// Japanese:
		/// だから、もう終わりしましょう。
		/// Chinese:
		/// 那么，想知道答案就下次再来吧。
		/// Chinese-TW:
		/// 那麼，想知道答案就下次再來吧。
		/// </summary>
        public static string BattleDiaMokouModeNormal2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal2");
		/// <summary>
		/// Korean:
		/// 잘 가, 모코우.
		/// English:
		/// Goodbye, Mokou.
		/// Japanese:
		/// さよなら、妹紅。
		/// Chinese:
		/// 再会了，妹红。
		/// Chinese-TW:
		/// 再會了，妹紅。
		/// </summary>
        public static string BattleDiaMokouModeNormal3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal3");
		/// <summary>
		/// Korean:
		/// 모코우, 실력이 많이 늘었네……
		/// English:
		/// Mokou, you're still so powerful……
		/// Japanese:
		/// 妹紅、ずいぶん強くなったわね......
		/// Chinese:
		/// 妹红，你还是这么强大呢……
		/// Chinese-TW:
		/// 妹紅，你還是這麼强大呢……
		/// </summary>
        public static string BattleDiaMokouModePhase6_1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Phase6_1");
		/// <summary>
		/// Korean:
		/// 이런, 이게 누구람.
		/// English:
		/// Ah, ah, ah, look who this is
		/// Japanese:
		/// ああ、誰かと思えば......
		/// Chinese:
		/// 啊啦啊啦，看看这位是谁啊
		/// Chinese-TW:
		/// 啊啦啊啦，看看這位是誰啊
		/// </summary>
        public static string BattleDiaMokouModeStart1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start1");
		/// <summary>
		/// Korean:
		/// 오랜만이네, 카구야.
		/// English:
		/// It's been a long time, Kaguya
		/// Japanese:
		/// 久しぶりだな、輝夜。
		/// Chinese:
		/// 真是好久不见了呢，辉夜
		/// Chinese-TW:
		/// 真是好久不見了呢，輝夜
		/// </summary>
        public static string BattleDiaMokouModeStart2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start2");
		/// <summary>
		/// Korean:
		/// 함께 한바탕 날뛰어 볼까.
		/// English:
		/// Since you're also here, why don't you join me in making a big fuss
		/// Japanese:
		/// あなたもここへ来たなら一緒に大騒ぎしましょう。 
		/// Chinese:
		/// 既然你也来了，就陪我一起大闹一场吧
		/// Chinese-TW:
		/// 既然你也來了，就陪我一起大鬧一場吧
		/// </summary>
        public static string BattleDiaMokouModeStart3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start3");
		/// <summary>
		/// Korean:
		/// 지난 번 실패를 이번에 만회해주겠어!
		/// English:
		/// The last failure, let me recover this time!
		/// Japanese:
		/// 今回は前回の失敗を取り戻す！
		/// Chinese:
		/// 上一次的失败，就让我这一次讨回来！
		/// Chinese-TW:
		/// 上一次的失敗，就讓我這一次討回來！
		/// </summary>
        public static string BattleDiaMokouModeStart4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start4");
		/// <summary>
		/// Korean:
		/// 자, 선택해!
		/// English:
		/// Make you choose!
		/// Japanese:
		/// さあ、選びなさい！
		/// Chinese:
		/// 撒，做出选择吧！
		/// Chinese-TW:
		/// 撒，做出選擇吧！
		/// </summary>
        public static string BattleDiaNormalModeChoose1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Choose1");
		/// <summary>
		/// Korean:
		/// 잠깐, 내가 이렇게 약할 리 없는데……
		/// English:
		/// Oh, it looks like I lost.
		/// Japanese:
		/// そんな、私の力がこんなに弱いはずがないわ......。
		/// Chinese:
		/// 哎呀，看起来是我输了呢。
		/// Chinese-TW:
		/// 哎呀，看起來是我輸了呢。
		/// </summary>
        public static string BattleDiaNormalModeGood1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Good1");
		/// <summary>
		/// Korean:
		/// 누구야? 누가 말하는거야?
		/// English:
		/// So, as you wish
		/// Japanese:
		/// 誰が話しているの？ あなたは誰？
		/// Chinese:
		/// 那么，如你所愿……
		/// Chinese-TW:
		/// 那麼，如你所願……
		/// </summary>
        public static string BattleDiaNormalModeGood2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Good2");
		/// <summary>
		/// Korean:
		/// 어머, 너무 심하게 했으려나.
		/// English:
		/// Hey, it seems that I started a bit too hard.
		/// Japanese:
		/// ああ、ちょっとやりすぎたわね。
		/// Chinese:
		/// 诶呀，看来我下手有点重了呢。
		/// Chinese-TW:
		/// 誒呀，看來我下手有點重了呢。
		/// </summary>
        public static string BattleDiaNormalModeNormal1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal1");
		/// <summary>
		/// Korean:
		/// 그럼 여기까지만 할까.
		/// English:
		/// So, let's call it a day this time.
		/// Japanese:
		/// だから、今回はもう終わりにしましょう。
		/// Chinese:
		/// 那么，这次就到此为止吧。
		/// Chinese-TW:
		/// 那麼，這次就到此為止吧。
		/// </summary>
        public static string BattleDiaNormalModeNormal2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal2");
		/// <summary>
		/// Korean:
		/// 잘 가, 다들.
		/// English:
		/// Goodbye, everyone.
		/// Japanese:
		/// さようなら、皆さん。 
		/// Chinese:
		/// 再会了，诸位。
		/// Chinese-TW:
		/// 再會了，諸位。
		/// </summary>
        public static string BattleDiaNormalModeNormal3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal3");
		/// <summary>
		/// Korean:
		/// 생각보다 더 강한걸……
		/// English:
		/// You are even stronger than I imagined……
		/// Japanese:
		/// あなた達、予想以上に強いようね... 
		/// Chinese:
		/// 你们比我想象中的还要强大……
		/// Chinese-TW:
		/// 你們比我想像中的還要強大……
		/// </summary>
        public static string BattleDiaNormalModePhase6_1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_1");
		/// <summary>
		/// Korean:
		/// 이렇게 됐으니 전력으로 상대해줄게!
		/// English:
		/// Since that's the case, let me use all my strength!
		/// Japanese:
		/// なら私の全力を見せてあげる！ 
		/// Chinese:
		/// 既然这样，就让我使出全部实力吧！
		/// Chinese-TW:
		/// 既然這樣，就讓我使出全部實力吧！
		/// </summary>
        public static string BattleDiaNormalModePhase6_2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_2");
		/// <summary>
		/// Korean:
		/// 이런 어중간한 영원의 밤 따위……
		/// English:
		/// This half-finished eternal world……
		/// Japanese:
		/// この中途半端な永遠の世界を......
		/// Chinese:
		/// 这种半吊子的永远的世界……
		/// Chinese-TW:
		/// 這種半吊子的永遠的世界……
		/// </summary>
        public static string BattleDiaNormalModePhase6_3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_3");
		/// <summary>
		/// Korean:
		/// 내 영원을 다루는 술법으로 모두 깨뜨리고 말겠어.
		/// English:
		/// With my spell to manipulate eternity, I'll tear it all away.
		/// Japanese:
		/// 永遠を操る力で破壊してあげる。 
		/// Chinese:
		/// 我就用操纵永远的力量来打破给你们看。
		/// Chinese-TW:
		/// 我就用操縱永遠的力量來打破給你們看。
		/// </summary>
        public static string BattleDiaNormalModePhase6_4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_4");
		/// <summary>
		/// Korean:
		/// 여명은 이제 금방일 터.
		/// English:
		/// The dawn shall be upon us soon.
		/// Japanese:
		/// 夜明けが近いわ。
		/// Chinese:
		/// 黎明应该很快就会到来了。
		/// Chinese-TW:
		/// 黎明應該很快就會到來了。
		/// </summary>
        public static string BattleDiaNormalModePhase6_5 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_5");
		/// <summary>
		/// Korean:
		/// 어때?
		/// 이로써 루프는 깨지고, 모든 게 끝날테지!
		/// English:
		/// How's that?
		/// With this, the loop shall be broken, and the dawn shall come!
		/// Japanese:
		/// どう？
		/// このループを破壊し、すべてに終焉をもたらしましょう！
		/// Chinese:
		/// 怎么样？
		/// 这样循环就要被打破了，一切就要过去了！
		/// Chinese-TW:
		/// 怎麼樣？
		/// 這樣迴圈就要被打破了，一切就要過去了！
		/// </summary>
        public static string BattleDiaNormalModePhase6_6 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_6");
		/// <summary>
		/// Korean:
		/// 정말 오랜만에 사람이 왔네
		/// English:
		/// It's been a long time since anyone came here,
		/// Japanese:
		/// 誰かがここに来るのは久しぶりね。
		/// Chinese:
		/// 真是好久没有人来到这里了啊，
		/// Chinese-TW:
		/// 真是好久沒有人來到這裡了啊，
		/// </summary>
        public static string BattleDiaNormalModeStart1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start1");
		/// <summary>
		/// Korean:
		/// 간만에 한바탕 날뛰어 볼까.
		/// English:
		/// Let me make a big fuss after a long absence.
		/// Japanese:
		/// 久しぶりに大騒ぎさせてもらうわ。
		/// Chinese:
		/// 就让我久违的大闹一场吧。
		/// Chinese-TW:
		/// 就讓我久違的大鬧一場吧。
		/// </summary>
        public static string BattleDiaNormalModeStart2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start2");
		/// <summary>
		/// Korean:
		/// 지금까지 수많은 인간들에게 패배를 안겨 주었던 5가지의 난제.
		/// English:
		/// My five requests that so many humans in the past have failed to complete...
		/// Japanese:
		/// これまで多くの人間が果たせなかった私の5つの難題... 
		/// Chinese:
		/// 到现在为止，已经使无数人败退的这五个难题。
		/// Chinese-TW:
		/// 到現在為止，已經使無數人敗退的這五個難題。
		/// </summary>
        public static string BattleDiaNormalModeStart3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start3");
		/// <summary>
		/// Korean:
		/// 당신들은 몇 개나 풀어낼 수 있을까?
		/// English:
		/// How many of them can you fulfill?
		/// Japanese:
		/// あなた達はいくつ達成できる？ 
		/// Chinese:
		/// 你们能解开多少呢？
		/// Chinese-TW:
		/// 你們能解開多少呢？
		/// </summary>
        public static string BattleDiaNormalModeStart4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start4");
		/// <summary>
		/// Korean:
		/// 난제「용 목의 구슬 -오색의 탄환-」
		/// English:
		/// Impossible Request "Jewel from the Dragon's Neck -Five-Colored Shots-"
		/// Japanese:
		/// 難題「龍の頸の玉　-五色の弾丸-」
		/// Chinese:
		/// 难题「龙颈之玉　-五色的弹丸-」
		/// Chinese-TW:
		/// 難題「龍頸之玉　-五色的彈丸-」
		/// </summary>
        public static string BuffB_Kaguya_PConundrum_1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Conundrum_1");
		/// <summary>
		/// Korean:
		/// 난제「부처의 석발 -꺾이지 않는 의지-」
		/// English:
		/// Impossible Request "Buddha's Stone Bowl -Indomitable Will-"
		/// Japanese:
		/// 難題「仏の御石の鉢　-砕けぬ意思-」
		/// Chinese:
		/// 难题「佛御石之钵　-不碎的意志-」
		/// Chinese-TW:
		/// 難題「佛禦石之缽　-不碎的意志-」
		/// </summary>
        public static string BuffB_Kaguya_PConundrum_2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Conundrum_2");
		/// <summary>
		/// Korean:
		/// 난제「불쥐의 가죽옷 -침착한 마음-」
		/// English:
		/// Impossible Request "Robe of Fire Rat -Unhurried Mind-"
		/// Japanese:
		/// 難題「火鼠の皮衣　-焦れぬ心-」
		/// Chinese:
		/// 难题「火鼠的皮衣　-不焦躁的内心-」
		/// Chinese-TW:
		/// 難題「火鼠的皮衣　-不焦躁的內心-」
		/// </summary>
        public static string BuffB_Kaguya_PConundrum_3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Conundrum_3");
		/// <summary>
		/// Korean:
		/// 난제「제비의 자안패 -영명선-」
		/// English:
		/// Impossible Request "Swallow's Cowrie Shell -Everlasting Life-"
		/// Japanese:
		/// 難題「燕の子安貝　-永命線-」
		/// Chinese:
		/// 难题「燕的子安贝　-永命线-」
		/// Chinese-TW:
		/// 難題「燕的子安貝　-永命線-」
		/// </summary>
        public static string BuffB_Kaguya_PConundrum_4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Conundrum_4");
		/// <summary>
		/// Korean:
		/// 난제「봉래의 탄의 가지 -무지개빛 탄막-」
		/// English:
		/// Impossible Request "Bullet Branch of Hourai -Rainbow Danmaku-"
		/// Japanese:
		/// 難題「蓬莱の弾の枝　-虹色の弾幕-」
		/// Chinese:
		/// 难题「蓬莱的弹枝　-七色的弹幕-」
		/// Chinese-TW:
		/// 難題「蓬萊的彈枝　-七色的彈幕-」
		/// </summary>
        public static string BuffB_Kaguya_PConundrum_5 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Conundrum_5");
		/// <summary>
		/// Korean:
		/// 신보「브릴리언트 드래곤 바레트」
		/// English:
		/// Divine Treasure "Brilliant Dragon Barrette"
		/// Japanese:
		/// 神宝「ブリリアントドラゴンバレッタ」
		/// Chinese:
		/// 神宝「耀眼的龙玉」
		/// Chinese-TW:
		/// 神寶「耀眼的龍玉」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_1 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_1");
		/// <summary>
		/// Korean:
		/// 신보「부디스트 다이아몬드」
		/// English:
		/// Divine Treasure "Buddhist Diamond"
		/// Japanese:
		/// 神宝「ブディストダイアモンド」
		/// Chinese:
		/// 神宝「佛体的金刚石」
		/// Chinese-TW:
		/// 神寶「佛體的金剛石」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_2 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_2");
		/// <summary>
		/// Korean:
		/// 신보「샐러맨더 실드」
		/// English:
		/// Divine Treasure "Salamander Shield"
		/// Japanese:
		/// 神宝「サラマンダーシールド」
		/// Chinese:
		/// 神宝「火蜥蜴之盾」
		/// Chinese-TW:
		/// 神寶「火蜥蜴之盾」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_3 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_3");
		/// <summary>
		/// Korean:
		/// 신보「라이프스프링 인피니티」
		/// English:
		/// Divine Treasure "Life Spring Infinity"
		/// Japanese:
		/// 神宝「ライフスプリングインフィニティ」
		/// Chinese:
		/// 神宝「无限的生命之泉」
		/// Chinese-TW:
		/// 神寶「無限的生命之泉」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_4 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_4");
		/// <summary>
		/// Korean:
		/// 신보「봉래의 옥의 가지 -꿈빛 고향-」
		/// English:
		/// Divine Treasure "Jeweled Branch of Hourai -Dreamlike Paradise-"
		/// Japanese:
		/// 神宝「蓬莱の玉の枝　-夢色の郷-」
		/// Chinese:
		/// 神宝「蓬莱的玉枝　-梦色之乡-」
		/// Chinese-TW:
		/// 神寶「蓬萊的玉枝　-夢色之鄉-」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_5 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_5");
		/// <summary>
		/// Korean:
		/// 「영야 되돌리기」
		/// English:
		/// "End of Imperishable Night"
		/// Japanese:
		/// 「永夜返し」
		/// Chinese:
		/// 「永夜归返」
		/// Chinese-TW:
		/// 「永夜歸返」
		/// </summary>
        public static string BuffB_Kaguya_PPhase_6 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_6");
		/// <summary>
		/// Korean:
		/// 턴 시작 시 손에 난제가 없으면 난제「용 목의 구슬 -오색의 탄환-」을 손에 넣습니다.
		/// English:
		/// Create a Impossible Request "Jewel from the Dragon's Neck -Five-Colored Shots-" skill in hand at the start of each turn.
		/// Japanese:
		/// 毎ターン開始時、手札に難題「龍の頸の玉　-五色の弾丸-」がない場合、難題「龍の頸の玉　-五色の弾丸-」を手札に加える。
		/// Chinese:
		/// 每个回合开始时，如果手牌中没有难题「龙颈之玉　-五色的弹丸-」，置入手中一张。
		/// Chinese-TW:
		/// 每個回合開始時，如果手牌中沒有難題「龍頸之玉　-五色的彈丸-」，置入手中一張。
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_1_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_1_S");
		/// <summary>
		/// Korean:
		/// 턴 시작 시 손에 난제가 없으면 난제「부처의 석발 -꺾이지 않는 의지-」를 손에 넣습니다.
		/// English:
		/// Create a Impossible Request "Buddha's Stone Bowl -Indomitable Will-" skill in hand at the start of each turn.
		/// Japanese:
		/// 毎ターン開始時、手札に難題「仏の御石の鉢　-砕けぬ意思-」がない場合、難題「仏の御石の鉢　-砕けぬ意思-」を手札に加える。
		/// Chinese:
		/// 每个回合开始时，如果手牌中没有难题「佛御石之钵　-不碎的意志-」，置入手中一张。
		/// Chinese-TW:
		/// 每個回合開始時，如果手牌中沒有難題「佛禦石之缽　-不碎的意志-」，置入手中一張。
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_2_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_2_S");
		/// <summary>
		/// Korean:
		/// 턴 시작 시 손에 난제가 없으면 난제「불쥐의 가죽옷 -침착한 마음-」을 손에 넣습니다.
		/// English:
		/// Create a Impossible Request "Robe of Fire Rat -Unhurried Mind-" skill in hand at the start of each turn.
		/// Japanese:
		/// 毎ターン開始時、手札に難題「火鼠の皮衣　-焦れぬ心-」がない場合、難題「火鼠の皮衣　-焦れぬ心-」を手札に加える。
		/// Chinese:
		/// 每个回合开始时，如果手牌中没有难题「火鼠的皮衣　-不焦躁的内心-」，置入手中一张。
		/// Chinese-TW:
		/// 每個回合開始時，如果手牌中沒有難題「火鼠的皮衣　-不焦躁的內心-」，置入手中一張。
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_3_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_3_S");
		/// <summary>
		/// Korean:
		/// 턴 시작 시 손에 난제가 없으면 난제「제비의 자안패 -영명선-」을 손에 넣습니다.
		/// English:
		/// Create a Impossible Request "Swallow's Cowrie Shell -Everlasting Life-" skill in hand at the start of each turn.
		/// Japanese:
		/// 毎ターン開始時、手札に難題「燕の子安貝　-永命線-」がない場合、難題「燕の子安貝　-永命線-」を手札に加える。
		/// Chinese:
		/// 每个回合开始时，如果手牌中没有难题「燕的子安贝　-永命线-」，置入手中一张。
		/// Chinese-TW:
		/// 每個回合開始時，如果手牌中沒有難題「燕的子安貝　-永命線-」，置入手中一張。
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_4_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_4_S");
		/// <summary>
		/// Korean:
		/// 턴 시작 시 손에 난제가 없으면 난제「봉래의 탄의 가지 -무지개빛 탄막-」을 손에 넣습니다.
		/// English:
		/// Create a Impossible Request "Bullet Branch of Hourai -Rainbow Danmaku-" skill in hand at the start of each turn.
		/// Japanese:
		/// 毎ターン開始時、手札に難題「蓬莱の弾の枝　-虹色の弾幕-」がない場合、難題「蓬莱の弾の枝　-虹色の弾幕-」を手札に加える。
		/// Chinese:
		/// 每个回合开始时，如果手牌中没有难题「蓬莱的弹枝　-七色的弹幕-」，置入手中一张。
		/// Chinese-TW:
		/// 每個回合開始時，如果手牌中沒有難題「蓬萊的彈枝　-七色的彈幕-」，置入手中一張。
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_5_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_5_S");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		///  
		/// Chinese-TW:
		///  
		/// </summary>
        public static string BuffB_Kaguya_PS_Kaguya_6_S => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_6_S");
		/// <summary>
		/// Korean:
		/// 이런, 벌써 끝이야?
		/// English:
		/// Oh, yeah? Is this over?
		/// Japanese:
		/// おや？ もう終わりか？
		/// Chinese:
		/// 哦呀？这就结束了吗？
		/// Chinese-TW:
		/// 哦呀？這就結束了嗎？
		/// </summary>
        public static string CharacterMokou_Text_Battle_Kill_0 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Character/Mokou_Text_Battle_Kill_0");
		/// <summary>
		/// Korean:
		/// 좋아, 전투를 시작해볼까!
		/// English:
		/// Okay, then let the battle begin!
		/// Japanese:
		/// では戦いを始めよう！
		/// Chinese:
		/// 好吧，那就让战斗开始吧！
		/// Chinese-TW:
		/// 好吧，那就讓戰鬥開始吧！
		/// </summary>
        public static string CharacterMokou_Text_Battle_Start_0 => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Character/Mokou_Text_Battle_Start_0");
		/// <summary>
		/// Korean:
		/// 생존
		/// English:
		/// Alive
		/// Japanese:
		/// 生存している
		/// Chinese:
		/// 正常存活
		/// Chinese-TW:
		/// 正常存活
		/// </summary>
        public static string SkillS_Kaguya_LucyRare_1Alive => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Alive");
		/// <summary>
		/// Korean:
		/// 전투불능
		/// English:
		/// Dead
		/// Japanese:
		/// 戦闘不能
		/// Chinese:
		/// 无法战斗
		/// Chinese-TW:
		/// 無法戰鬥
		/// </summary>
        public static string SkillS_Kaguya_LucyRare_1Dead => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Dead");
		/// <summary>
		/// Korean:
		/// 체력 :
		/// English:
		///  HP:
		/// Japanese:
		/// 体力:
		/// Chinese:
		///  体力值：
		/// Chinese-TW:
		///  體力值：
		/// </summary>
        public static string SkillS_Kaguya_LucyRare_1HP => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/HP");
		/// <summary>
		/// Korean:
		/// 저장하지 않음
		/// English:
		/// No Save
		/// Japanese:
		/// 記録なし
		/// Chinese:
		/// 尚未储存
		/// Chinese-TW:
		/// 尚未儲存
		/// </summary>
        public static string SkillS_Kaguya_LucyRare_1NotSave => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/NotSave");
		/// <summary>
		/// Korean:
		/// 회복 게이지 :
		/// English:
		///  Healing gauge:
		/// Japanese:
		/// 回復ゲージ:
		/// Chinese:
		///  体力极限：
		/// Chinese-TW:
		///  體力極限：
		/// </summary>
        public static string SkillS_Kaguya_LucyRare_1Rec => ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Rec");

    }
}