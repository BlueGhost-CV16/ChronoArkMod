using ChronoArkMod;
namespace AkiSister
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 秋穰子
		/// Passive:
		/// 每回合抽取技能前，向牌库底置入1张<color=#D1EEEE>「收实者的梨樱草」</color>，获得1次等待次数，为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延）
		/// 使用带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能后，获得1层[甜香如故]（下次抽取技能时，优先从牌库底抽取并解除1层该增益）。
		/// 当交换或丢弃带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能时，向随机友军施加1层<color=#FFA500>[香气]</color>（优先选择<color=#FFA500>[香气]</color>层数未满的友军）。
		/// <color=#919191>-等级达到5级后，展现自己的决心。</color>
		/// </summary>
        public static string Character_AkiMinoriko = "AkiMinoriko";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Joey = "CampDial_AkiMinoriko_Joey";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Miss = "CampDial_AkiMinoriko_Miss";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Azar = "CampDial_AkiMinoriko_Azar";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Pheonix = "CampDial_AkiMinoriko_Pheonix";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Priest = "CampDial_AkiMinoriko_Priest";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_SilverStein = "CampDial_AkiMinoriko_SilverStein";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Narhan = "CampDial_AkiMinoriko_Narhan";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_AkiSizuha = "CampDial_AkiMinoriko_AkiSizuha";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_HakureiReimu = "CampDial_AkiMinoriko_HakureiReimu";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Daiyousei = "CampDial_AkiMinoriko_Daiyousei";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Patchouli = "CampDial_AkiMinoriko_Patchouli";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_RemiliaScarlet = "CampDial_AkiMinoriko_RemiliaScarlet";
        public static string SimpleCampDialogue_CampDial_AkiMinoriko_Mokou = "CampDial_AkiMinoriko_Mokou";
		/// <summary>
		/// 角罂粟花
		/// 治疗友军时，如果其拥有体力极限，向其施加1层<color=#FFA500>[香气]</color>增益。
		/// 对友军进行治疗时，进行一次判定：如果治疗的结果因目标身上的受到治疗量增加/减少发生改变，则额外进行一次治疗。
		/// 此次治疗的治疗量为前述效果的改变量，且不会受到目标身上受到治疗量增加/减少效果的影响。
		/// <color=#00FFFF>所祝福之人具有纯净的特质。</color>
		/// </summary>
        public static string Item_Equip_AkiMinoriko_Flowers = "AkiMinoriko_Flowers";
		/// <summary>
		/// 角罂粟花
		/// 治疗友军时，向其施加1层<color=#FFA500>[香气]</color>增益。
		/// 对友军进行治疗时，进行一次判定：如果治疗的结果因目标身上的受到治疗量增加/减少发生改变，则额外进行一次治疗。
		/// 此次治疗的治疗量为前述效果的改变量，且不会受到目标身上受到治疗量增加/减少效果的影响。
		/// <color=#00FFFF>所祝福之人具有纯净的特质。
		/// 花语：自然</color>
		/// </summary>
        public static string Item_Equip_AkiMinoriko_Flowers_Gold = "AkiMinoriko_Flowers_Gold";
        public static string Character_Skin_AkiMinoriko_God = "AkiMinoriko_God";
		/// <summary>
		/// 飘香的番薯
		/// 每回合第一次交换技能时，根据其的拥有者，将一张拥有者相同的<color=#D1EEEE>「收实者的梨樱草」</color>置入手中。
		/// </summary>
        public static string Item_Passive_AkiMinoriko_Potatoes = "AkiMinoriko_Potatoes";
		/// <summary>
		/// 秋静叶
		/// Passive:
		/// 每回合抽取技能前，向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>，获得1次等待次数，为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延）
		/// 使用带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能后，获得1层[零落成泥]（回合结束时，根据该增益的层数，将弃牌库底相应数量的技能洗入牌库底，随后解除该增益）。
		/// 当交换或丢弃带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能时，向随机友军施加1层<color=#FF3030>[秋意]</color>（若自身<color=#FF3030>[秋意]</color>未达到最大层数，优先选择自身）。
		/// <color=#919191>-等级达到5级后，展现自己的决心。</color>
		/// </summary>
        public static string Character_AkiSizuha = "AkiSizuha";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Hein = "CampDial_AkiSizuha_Hein";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Sizz = "CampDial_AkiSizuha_Sizz";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Miss = "CampDial_AkiSizuha_Miss";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Azar = "CampDial_AkiSizuha_Azar";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Iron = "CampDial_AkiSizuha_Iron";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Charon = "CampDial_AkiSizuha_Charon";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_SilverStein = "CampDial_AkiSizuha_SilverStein";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Huz = "CampDial_AkiSizuha_Huz";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Johan = "CampDial_AkiSizuha_Johan";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Ilya = "CampDial_AkiSizuha_Ilya";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Leryn = "CampDial_AkiSizuha_Leryn";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_AkiMinoriko = "CampDial_AkiSizuha_AkiMinoriko";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_HakureiReimu = "CampDial_AkiSizuha_HakureiReimu";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Daiyousei = "CampDial_AkiSizuha_Daiyousei";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_IzayoiSakuya = "CampDial_AkiSizuha_IzayoiSakuya";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Mokou = "CampDial_AkiSizuha_Mokou";
        public static string SimpleCampDialogue_CampDial_AkiSizuha_Youmu = "CampDial_AkiSizuha_Youmu";
		/// <summary>
		/// 秋福寿草
		/// 受到痛苦伤害时，进行一次闪避判定，如果成功则使受到的伤害变为0。
		/// 闪避判定失败后，额外进行一次闪避判定并以额外判定的结果作为最终的结果。（额外的闪避判定不会再次触发额外判定）
		/// <color=#00FFFF>嫩黄色的可爱小花，纪念勇于为他人献身之人。</color>
		/// </summary>
        public static string Item_Equip_AkiSizuha_Flowers = "AkiSizuha_Flowers";
		/// <summary>
		/// 秋福寿草
		/// 该角色的闪避率可以突破上限。
		/// 受到痛苦伤害时，进行一次闪避判定，如果成功则使受到的伤害变为0。
		/// 闪避判定失败后，额外进行一次闪避判定并以额外判定的结果作为最终的结果。（额外的闪避判定不会再次触发额外判定）
		/// <color=#00FFFF>嫩黄色的可爱小花，纪念勇于为他人献身之人。
		/// 花语：替身</color>
		/// </summary>
        public static string Item_Equip_AkiSizuha_Flowers_Gold = "AkiSizuha_Flowers_Gold";
        public static string Character_Skin_AkiSizuha_God = "AkiSizuha_God";
		/// <summary>
		/// 飘飞的红叶
		/// 每回合第一次交换技能时，根据其的拥有者，将一张拥有者相同的<color=#D1EEEE>「牧凋人的杏棠花」</color>置入手中。
		/// </summary>
        public static string Item_Passive_AkiSizuha_Leaves = "AkiSizuha_Leaves";
        public static string Character_Skin_AkiSizuha_Swim = "AkiSizuha_Swim";
		/// <summary>
		/// 秋穰子
		/// </summary>
        public static string Enemy_Boss_AkiMinoriko = "Boss_AkiMinoriko";
		/// <summary>
		/// 秋静叶
		/// </summary>
        public static string Enemy_Boss_AkiSizuha = "Boss_AkiSizuha";
		/// <summary>
		/// 秋日
		/// </summary>
        public static string Buff_B_AkiMinoriko_4_S = "B_AkiMinoriko_4_S";
		/// <summary>
		/// 秋色
		/// 自身使用带有X回合后弃牌的技能时，&c受到&a的&b（&d治疗力）点治疗。
		/// </summary>
        public static string Buff_B_AkiMinoriko_5_S = "B_AkiMinoriko_5_S";
		/// <summary>
		/// 丰收象征
		/// </summary>
        public static string Buff_B_AkiMinoriko_6_S = "B_AkiMinoriko_6_S";
		/// <summary>
		/// 霉变
		/// 受到伤害量增加的幅度等同于该减益的持续时间。
		/// 每当自身被施加超过层数上限的<color=#42417B>[枯萎]</color>时，使该减益的持续时间增加1回合。
		/// </summary>
        public static string Buff_B_AkiMinoriko_8_T = "B_AkiMinoriko_8_T";
		/// <summary>
		/// 丰裕与收成的象征
		/// 每回合开始时，向牌库底置入1张<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>。
		/// <Hard>战斗开始时，向牌库底置入1张<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>。</Hard>
		/// 每回合开始时，为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延）
		/// </summary>
        public static string Buff_B_AkiMinoriko_Boss_P = "B_AkiMinoriko_Boss_P";
		/// <summary>
		/// 甜香如故
		/// 下次抽取技能时，优先从牌库底抽取并解除1层该增益。
		/// </summary>
        public static string Buff_B_AkiMinoriko_P_0_S = "B_AkiMinoriko_P_0_S";
		/// <summary>
		/// 香气
		/// 受到治疗时，如果自身不存在体力极限，减少1层。
		/// 每当<color=#FFA500>[香气]</color>的叠加层数减少1层或被施加超过上限的<color=#FFA500>[香气]</color>时，向随机敌人施加1层<color=#42417B>[枯萎]</color>（优先选择<color=#42417B>[枯萎]</color>层数未满的敌人）。
		/// </summary>
        public static string Buff_B_AkiMinoriko_P_S = "B_AkiMinoriko_P_S";
		/// <summary>
		/// 枯萎
		/// </summary>
        public static string Buff_B_AkiMinoriko_P_T = "B_AkiMinoriko_P_T";
		/// <summary>
		/// 香气渐醇
		/// 自身施加的<color=#FFA500>[香气]</color>每层将提供8%的受到治疗量提升。
		/// 回合结束时，令拥有<color=#FFA500>[香气]</color>的所有友军，延长其拥有的[秋日]持续时间1回合。
		/// </summary>
        public static string Buff_B_AkiMinoriko_R_1_S = "B_AkiMinoriko_R_1_S";
		/// <summary>
		/// 谷物神的允诺
		/// 本场战斗中，<color=#42417B>[枯萎]</color>的施加可以超过上限。
		/// 超过层数上限的<color=#42417B>[枯萎]</color>降低的命中率变为二分之一。
		/// 超过上限的<color=#42417B>[枯萎]</color>会在回合结束时以二分之一的伤害结算，随后移除超过上限的<color=#42417B>[枯萎]</color>。
		/// </summary>
        public static string Buff_B_AkiMinoriko_R_2_S = "B_AkiMinoriko_R_2_S";
		/// <summary>
		/// 金色传说
		/// 每回合中，第一次抽取不带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能时，使其费用消耗降低1点，并为其添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// </summary>
        public static string Buff_B_AkiMinoriko_R_3_S = "B_AkiMinoriko_R_3_S";
		/// <summary>
		/// 秋月
		/// </summary>
        public static string Buff_B_AkiSizuha_4_S = "B_AkiSizuha_4_S";
		/// <summary>
		/// 萧瑟
		/// 命中率降低的幅度等同于该减益的持续时间。
		/// 每当自身被施加超过层数上限的<color=#42417B>[凋零]</color>时，使该减益的持续时间增加1回合。
		/// </summary>
        public static string Buff_B_AkiSizuha_5_T = "B_AkiSizuha_5_T";
		/// <summary>
		/// 红叶象征
		/// </summary>
        public static string Buff_B_AkiSizuha_6_S = "B_AkiSizuha_6_S";
		/// <summary>
		/// 凋零
		/// </summary>
        public static string Buff_B_AkiSizuha_Boss_2_T = "B_AkiSizuha_Boss_2_T";
		/// <summary>
		/// 「金色传说」
		/// </summary>
        public static string Buff_B_AkiSizuha_Boss_6_S = "B_AkiSizuha_Boss_6_S";
		/// <summary>
		/// 寂寞与终焉的象征
		/// 每回合开始时，向牌库顶置入1张<color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>。
		/// <Hard>战斗开始时，向牌库顶置入1张<color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>。</Hard>
		/// 每回合开始时，为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延）
		/// </summary>
        public static string Buff_B_AkiSizuha_Boss_P = "B_AkiSizuha_Boss_P";
		/// <summary>
		/// 对话控制
		/// </summary>
        public static string Buff_B_AkiSizuha_Boss_Speak = "B_AkiSizuha_Boss_Speak";
		/// <summary>
		/// 零落成泥
		/// 回合结束时，根据该增益的层数，将弃牌库底相应数量的技能洗入牌库底，随后解除该增益。
		/// </summary>
        public static string Buff_B_AkiSizuha_P_0_S = "B_AkiSizuha_P_0_S";
		/// <summary>
		/// 秋意
		/// 成功闪避时减少1层。
		/// 每当<color=#FF3030>[秋意]</color>的叠加层数减少1层或被施加超过上限的<color=#FF3030>[秋意]</color>时，向随机敌人施加1层<color=#42417B>[凋零]</color>（优先选择<color=#42417B>[凋零]</color>层数未满的敌人）。
		/// </summary>
        public static string Buff_B_AkiSizuha_P_S = "B_AkiSizuha_P_S";
		/// <summary>
		/// 凋零
		/// </summary>
        public static string Buff_B_AkiSizuha_P_T = "B_AkiSizuha_P_T";
		/// <summary>
		/// 秋意渐浓
		/// 自身施加的<color=#FF3030>[秋意]</color>每层将提供8%的闪避率。
		/// 回合结束时，令拥有<color=#FF3030>[秋意]</color>的所有友军，延长其拥有的[秋月]持续时间1回合。
		/// </summary>
        public static string Buff_B_AkiSizuha_R_1_S = "B_AkiSizuha_R_1_S";
		/// <summary>
		/// 红叶神的默许
		/// 本场战斗中，<color=#42417B>[凋零]</color>的施加可以超过上限。
		/// 超过层数上限的<color=#42417B>[凋零]</color>降低的痛苦抗性变为二分之一。
		/// 超过上限的<color=#42417B>[凋零]</color>会在回合结束时以二分之一的伤害结算，随后移除超过上限的<color=#42417B>[凋零]</color>。
		/// </summary>
        public static string Buff_B_AkiSizuha_R_2_S = "B_AkiSizuha_R_2_S";
		/// <summary>
		/// 金色传说
		/// 每回合中，第一次抽取不带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能时，使其费用消耗降低1点，并为其添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// </summary>
        public static string Buff_B_AkiSizuha_R_3_S = "B_AkiSizuha_R_3_S";
		/// <summary>
		/// 眷爱众生之神
		/// 若自身同时拥有[秋日]、[秋月]与[眷爱众生之神]，该增益提供的基础属性翻倍，并额外获得[秋日]与[秋月]提供的属性。
		/// 回合结束时，若自身同时拥有<color=#FF3030>[秋意]</color>和<color=#FFA500>[香气]</color>，延长该增益的持续时间1回合。
		/// </summary>
        public static string Buff_B_Aki_R_1 = "B_Aki_R_1";
		/// <summary>
		/// 秋日的消亡
		/// 如果自身拥有[秋日]，自身施加<color=#42417B>[枯萎]</color>时，额外施加1层<color=#42417B>[凋零]</color>。
		/// </summary>
        public static string Buff_B_Aki_R_2_0 = "B_Aki_R_2_0";
		/// <summary>
		/// 秋月的逝去
		/// 如果自身拥有[秋月]，自身施加<color=#42417B>[凋零]</color>时，额外施加1层<color=#42417B>[枯萎]</color>。
		/// </summary>
        public static string Buff_B_Aki_R_2_1 = "B_Aki_R_2_1";
		/// <summary>
		/// 固有-<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>
		/// 该技能始终带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// </summary>
        public static string SkillKeyword_EX_AkiMinoriko_Potatoes = "EX_AkiMinoriko_Potatoes";
		/// <summary>
		/// 「番薯共鸣」
		/// 该技能拥有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>时，触发后缀中的额外效果。
		/// </summary>
        public static string SkillKeyword_EX_AkiMinoriko_PotatoesNeed = "EX_AkiMinoriko_PotatoesNeed";
		/// <summary>
		/// 固有-<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>
		/// 该技能始终带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// </summary>
        public static string SkillKeyword_EX_AkiSizuha_Leaves = "EX_AkiSizuha_Leaves";
		/// <summary>
		/// 「红叶共鸣」
		/// 该技能拥有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>时，触发后缀中的额外效果。
		/// </summary>
        public static string SkillKeyword_EX_AkiSizuha_LeavesNeed = "EX_AkiSizuha_LeavesNeed";
        public static string EnemyQueue_Queue_Aki_Normal = "Queue_Aki_Normal";
		/// <summary>
		/// 金秋之地
		/// 选择该事件后，根据不同的选项，当前区域的BOSS可变为“秋姐妹”。
		/// 若已经和当前区域的BOSS结束战斗，此事件无效。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_RE_AkiSister = "RE_AkiSister";
		/// <summary>
		/// <sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>
		/// 2回合后弃牌。
		/// </summary>
        public static string SkillExtended_SE_AkiMinoriko_P = "SE_AkiMinoriko_P";
        public static string SkillExtended_SE_AkiMinoriko_R_3 = "SE_AkiMinoriko_R_3";
		/// <summary>
		///  <sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>
		/// 2回合后弃牌。
		/// </summary>
        public static string SkillExtended_SE_AkiSizuha_P = "SE_AkiSizuha_P";
        public static string SkillExtended_SE_AkiSizuha_R_3 = "SE_AkiSizuha_R_3";
        public static string SkillEffect_SE_S_S_AkiMinoriko_6 = "SE_S_S_AkiMinoriko_6";
        public static string SkillEffect_SE_S_S_AkiMinoriko_R_1 = "SE_S_S_AkiMinoriko_R_1";
        public static string SkillEffect_SE_S_S_AkiMinoriko_R_2 = "SE_S_S_AkiMinoriko_R_2";
        public static string SkillEffect_SE_S_S_AkiMinoriko_R_3 = "SE_S_S_AkiMinoriko_R_3";
        public static string SkillEffect_SE_S_S_AkiSizuha_2 = "SE_S_S_AkiSizuha_2";
        public static string SkillEffect_SE_S_S_AkiSizuha_4 = "SE_S_S_AkiSizuha_4";
        public static string SkillEffect_SE_S_S_AkiSizuha_6 = "SE_S_S_AkiSizuha_6";
        public static string SkillEffect_SE_S_S_AkiSizuha_7 = "SE_S_S_AkiSizuha_7";
        public static string SkillEffect_SE_S_S_AkiSizuha_Boss_2 = "SE_S_S_AkiSizuha_Boss_2";
        public static string SkillEffect_SE_S_S_AkiSizuha_Boss_4 = "SE_S_S_AkiSizuha_Boss_4";
        public static string SkillEffect_SE_S_S_AkiSizuha_R_1 = "SE_S_S_AkiSizuha_R_1";
        public static string SkillEffect_SE_S_S_AkiSizuha_R_2 = "SE_S_S_AkiSizuha_R_2";
        public static string SkillEffect_SE_S_S_AkiSizuha_R_3 = "SE_S_S_AkiSizuha_R_3";
        public static string SkillEffect_SE_S_S_Aki_R_2 = "SE_S_S_Aki_R_2";
        public static string SkillEffect_SE_Tick_B_AkiMinoriko_8_T = "SE_Tick_B_AkiMinoriko_8_T";
        public static string SkillEffect_SE_Tick_B_AkiMinoriko_P_T = "SE_Tick_B_AkiMinoriko_P_T";
        public static string SkillEffect_SE_Tick_B_AkiSizuha_5_T = "SE_Tick_B_AkiSizuha_5_T";
        public static string SkillEffect_SE_Tick_B_AkiSizuha_P_T = "SE_Tick_B_AkiSizuha_P_T";
        public static string SkillEffect_SE_T_S_AkiMinoriko_1 = "SE_T_S_AkiMinoriko_1";
        public static string SkillEffect_SE_T_S_AkiMinoriko_2 = "SE_T_S_AkiMinoriko_2";
        public static string SkillEffect_SE_T_S_AkiMinoriko_3 = "SE_T_S_AkiMinoriko_3";
        public static string SkillEffect_SE_T_S_AkiMinoriko_4 = "SE_T_S_AkiMinoriko_4";
        public static string SkillEffect_SE_T_S_AkiMinoriko_5 = "SE_T_S_AkiMinoriko_5";
        public static string SkillEffect_SE_T_S_AkiMinoriko_8 = "SE_T_S_AkiMinoriko_8";
        public static string SkillEffect_SE_T_S_AkiMinoriko_9 = "SE_T_S_AkiMinoriko_9";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_1 = "SE_T_S_AkiMinoriko_Boss_1";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_2 = "SE_T_S_AkiMinoriko_Boss_2";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_3 = "SE_T_S_AkiMinoriko_Boss_3";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_4 = "SE_T_S_AkiMinoriko_Boss_4";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_6 = "SE_T_S_AkiMinoriko_Boss_6";
        public static string SkillEffect_SE_T_S_AkiMinoriko_Boss_P = "SE_T_S_AkiMinoriko_Boss_P";
        public static string SkillEffect_SE_T_S_AkiMinoriko_P = "SE_T_S_AkiMinoriko_P";
        public static string SkillEffect_SE_T_S_AkiMinoriko_R_1 = "SE_T_S_AkiMinoriko_R_1";
        public static string SkillEffect_SE_T_S_AkiMinoriko_R_2 = "SE_T_S_AkiMinoriko_R_2";
        public static string SkillEffect_SE_T_S_AkiSizuha_1 = "SE_T_S_AkiSizuha_1";
        public static string SkillEffect_SE_T_S_AkiSizuha_2 = "SE_T_S_AkiSizuha_2";
        public static string SkillEffect_SE_T_S_AkiSizuha_3 = "SE_T_S_AkiSizuha_3";
        public static string SkillEffect_SE_T_S_AkiSizuha_5 = "SE_T_S_AkiSizuha_5";
        public static string SkillEffect_SE_T_S_AkiSizuha_7 = "SE_T_S_AkiSizuha_7";
        public static string SkillEffect_SE_T_S_AkiSizuha_Boss_1 = "SE_T_S_AkiSizuha_Boss_1";
        public static string SkillEffect_SE_T_S_AkiSizuha_Boss_2 = "SE_T_S_AkiSizuha_Boss_2";
        public static string SkillEffect_SE_T_S_AkiSizuha_Boss_3 = "SE_T_S_AkiSizuha_Boss_3";
        public static string SkillEffect_SE_T_S_AkiSizuha_Boss_6 = "SE_T_S_AkiSizuha_Boss_6";
        public static string SkillEffect_SE_T_S_AkiSizuha_Boss_P = "SE_T_S_AkiSizuha_Boss_P";
        public static string SkillEffect_SE_T_S_AkiSizuha_P = "SE_T_S_AkiSizuha_P";
        public static string SkillEffect_SE_T_S_AkiSizuha_R_1 = "SE_T_S_AkiSizuha_R_1";
        public static string SkillEffect_SE_T_S_AkiSizuha_R_2 = "SE_T_S_AkiSizuha_R_2";
        public static string SkillEffect_SE_T_S_Aki_R_1 = "SE_T_S_Aki_R_1";
        public static string SkillEffect_SE_T_S_Aki_R_2 = "SE_T_S_Aki_R_2";
		/// <summary>
		/// 根据支付的费用，向手中置入相应数量的<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiMinoriko_0 = "SkillEn_AkiMinoriko_0";
		/// <summary>
		/// 「番薯共鸣」：根据目标持续时间最长的痛苦减益（持续时间无限视为6回合），对目标造成该减益每回合伤害量乘以剩余回合数（超过6回合时视为6回合）的额外伤害。
		/// 1费及以上单体攻击技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiMinoriko_1 = "SkillEn_AkiMinoriko_1";
		/// <summary>
		/// 费用消耗降低1点，使用后向牌库底置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// 2费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiMinoriko_2 = "SkillEn_AkiMinoriko_2";
		/// <summary>
		/// 根据支付的费用，向手中置入相应数量的<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiSizuha_0 = "SkillEn_AkiSizuha_0";
		/// <summary>
		/// 「红叶共鸣」：根据目标持续时间最长的痛苦减益（持续时间无限视为6回合），对目标造成该减益每回合伤害量乘以剩余回合数（超过6回合时视为6回合）的额外伤害。
		/// 1费及以上单体攻击技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiSizuha_1 = "SkillEn_AkiSizuha_1";
		/// <summary>
		/// 费用消耗降低1点，使用后向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_AkiSizuha_2 = "SkillEn_AkiSizuha_2";
		/// <summary>
		/// 秋符「秋色的恨挽」
		/// 为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延。
		/// 向牌库底置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_1 = "S_AkiMinoriko_1";
		/// <summary>
		/// 秋符「秋实的丰穰」
		/// 随机为2个手中的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_2 = "S_AkiMinoriko_2";
		/// <summary>
		/// 秋符「秋水的离声」
		/// 消耗目标2层<color=#FFA500>[香气]</color>并解除目标的1个随机减益，重复解除直至<color=#FFA500>[香气]</color>层数不足。
		/// </summary>
        public static string Skill_S_AkiMinoriko_3 = "S_AkiMinoriko_3";
		/// <summary>
		/// 秋符「秋日的誓还」
		/// 为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延。
		/// </summary>
        public static string Skill_S_AkiMinoriko_4 = "S_AkiMinoriko_4";
		/// <summary>
		/// 秋符「Autumn Sky」
		/// 抽取1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// 如果牌库中没有<color=#D1EEEE>「收实者的梨樱草」</color>，则改为查看自身所有的尚未学习的专属技能（不包括一次性和放逐技能与秋符「Autumn Sky」），选择其中1个生成。
		/// 生成的技能附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>与放逐。
		/// </summary>
        public static string Skill_S_AkiMinoriko_5 = "S_AkiMinoriko_5";
		/// <summary>
		/// 实符「Warm Color Harvest」
		/// 向手中置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// 若指向的技能未拥有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>，向其添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>并额外获得1层<color=#FFA500>[香气]</color>。
		/// 若指向的技能已经拥有了<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>，将其弃置并额外向手中置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_6 = "S_AkiMinoriko_6";
		/// <summary>
		/// 实符「谷物神的无动于衷」
		/// 「番薯共鸣」：为手中的所有技能增加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 展示手牌中所有带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能，可以选择并丢弃其中的任意个技能，并将等于丢弃技能数量+1个<color=#D1EEEE>「收实者的梨樱草」</color>置入手中。
		/// </summary>
        public static string Skill_S_AkiMinoriko_7 = "S_AkiMinoriko_7";
		/// <summary>
		/// 丰符「Otoshi Harvester」
		/// 如果目标已经拥有了[霉变]，不再施加[霉变]。
		/// 命中后，手牌中每有一个技能拥有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>，向目标施加1层<color=#42417B>[枯萎]</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_8 = "S_AkiMinoriko_8";
		/// <summary>
		/// 烧芋「Sweet Potato Room」
		/// 无法使用。
		/// 「番薯共鸣」：可以使用。
		/// 恢复所有友军的体力极限。
		/// </summary>
        public static string Skill_S_AkiMinoriko_9 = "S_AkiMinoriko_9";
		/// <summary>
		/// 秋符「秋色的恨挽」
		/// 为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延。
		/// 向牌库底置入1张<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_1 = "S_AkiMinoriko_Boss_1";
		/// <summary>
		/// 秋符「秋实的丰穰」
		/// 随机为2个手中的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_2 = "S_AkiMinoriko_Boss_2";
		/// <summary>
		/// 秋符「秋水的离声」
		/// 重复释放手牌中<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>的数量的次数。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_3 = "S_AkiMinoriko_Boss_3";
		/// <summary>
		/// 秋符「秋日的誓还」
		/// 为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延。
		/// 向手中置入1张<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_4 = "S_AkiMinoriko_Boss_4";
		/// <summary>
		/// 实符「谷物神的无动于衷」
		/// 丢弃手中所有带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能，并将等于丢弃技能数量的<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>置入手中。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_5 = "S_AkiMinoriko_Boss_5";
		/// <summary>
		/// 「金色传说」
		/// 该技能将造成痛苦伤害。
		/// 手中每个带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能都会增加该技能10%的伤害量。
		/// 使用后，为手中所有技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_6 = "S_AkiMinoriko_Boss_6";
		/// <summary>
		/// <color=#D1EEEE>「悲秋·收实者的梨樱草」</color>
		/// 抽取1个技能。
		/// 该技能因为交换而丢弃时，抽取1个技能。
		/// 回合结束时，如果该技能在手中，向随机友方施加1层<color=#42417B>[枯萎]</color>（优先选择<color=#42417B>[枯萎]</color>层数未满的敌人）。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Boss_P = "S_AkiMinoriko_Boss_P";
		/// <summary>
		/// 「五谷丰穰波」
		/// 抽取2个技能，并为其添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 如果抽取的技能已经拥有了<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>，将其丢弃并再次抽取技能（最多重复2次）。
		/// </summary>
        public static string Skill_S_AkiMinoriko_Lucy1 = "S_AkiMinoriko_Lucy1";
		/// <summary>
		/// <color=#D1EEEE>「收实者的梨樱草」</color>
		/// 抽取1个技能。
		/// 该技能因为交换而丢弃时，抽取1个技能。
		/// 该技能被施加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>后，向随机敌人施加1层<color=#42417B>[枯萎]</color>（优先选择<color=#42417B>[枯萎]</color>层数未满的敌人）。
		/// 回合结束时，如果该技能有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>，丢弃该技能并抽取1个技能。（不触发下一个效果）
		/// 回合结束时，如果该技能在手中，向随机敌人施加1层<color=#42417B>[枯萎]</color>（优先选择<color=#42417B>[枯萎]</color>层数未满的敌人）。
		/// </summary>
        public static string Skill_S_AkiMinoriko_P = "S_AkiMinoriko_P";
		/// <summary>
		/// 秋符「无常秋日与少女的心」
		/// 如果自身拥有[香气渐醇]，额外施加1层<color=#FFA500>[香气]</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_R_1 = "S_AkiMinoriko_R_1";
		/// <summary>
		/// 枯萎「谷物神的允诺」
		/// 如果自身拥有[谷物神的允诺]，额外施加1层<color=#42417B>[枯萎]</color>。
		/// </summary>
        public static string Skill_S_AkiMinoriko_R_2 = "S_AkiMinoriko_R_2";
		/// <summary>
		/// 「金色传说」
		/// 「番薯共鸣」：为手中的所有技能增加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>。
		/// 减少手牌中所有带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能1点费用消耗。
		/// </summary>
        public static string Skill_S_AkiMinoriko_R_3 = "S_AkiMinoriko_R_3";
		/// <summary>
		/// 秋符「秋霞的芳彩」
		/// 为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延。
		/// </summary>
        public static string Skill_S_AkiSizuha_1 = "S_AkiSizuha_1";
		/// <summary>
		/// 秋符「秋叶的连契」
		/// 随机为2个手中的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 使用时，向其它所有友军施加1层<color=#FF3030>[秋意]</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_2 = "S_AkiSizuha_2";
		/// <summary>
		/// 秋符「秋风的骑袭」
		/// 释放时，向1名其它友军施加1层<color=#FF3030>[秋意]</color>。
		/// 每次释放后，消耗2层<color=#FF3030>[秋意]</color>重复释放1次，直至无法重复释放。
		/// </summary>
        public static string Skill_S_AkiSizuha_3 = "S_AkiSizuha_3";
		/// <summary>
		/// 秋符「秋月的觉醒」
		/// 为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延。
		/// 向手中置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_4 = "S_AkiSizuha_4";
		/// <summary>
		/// 秋符「Fall in Blast」
		/// 如果目标已经拥有了[萧瑟]，不再施加[萧瑟]。
		/// 命中后，手牌中每有一个技能拥有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>，向目标施加1层<color=#42417B>[凋零]</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_5 = "S_AkiSizuha_5";
		/// <summary>
		/// 叶符「一叶知秋」
		/// 向手中置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// 若指向的技能未拥有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>，向其添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>并额外获得1层<color=#FF3030>[秋意]</color>。
		/// 若指向的技能已经拥有了<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>，将其弃置并额外向手中置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_6 = "S_AkiSizuha_6";
		/// <summary>
		/// 叶符「金秋之地」
		/// 使用时，向其他所有友军施加仅持续2回合的[秋月]。
		/// 「红叶共鸣」：向其他友军施加的[秋月]变为3回合，并使自身获得1次完美闪避。
		/// </summary>
        public static string Skill_S_AkiSizuha_7 = "S_AkiSizuha_7";
		/// <summary>
		/// 落叶「红叶神的降临」
		/// 查看目标所有的尚未学习的专属技能（不包括一次性和放逐技能与落叶「红叶神的降临」），选择其中1个生成。
		/// 生成的技能费用消耗降低1点，附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>与放逐。
		/// 向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_8 = "S_AkiSizuha_8";
		/// <summary>
		/// 枯道「Lost Windrow」
		/// 「红叶共鸣」：为手中的所有技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 展示手牌中所有带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能，可以选择并丢弃其中的任意个技能，并将等于丢弃技能数量+1个<color=#D1EEEE>「牧凋人的杏棠花」</color>置入手中。
		/// </summary>
        public static string Skill_S_AkiSizuha_9 = "S_AkiSizuha_9";
		/// <summary>
		/// 秋符「秋霞的芳彩」
		/// 为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延。
		/// 向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_1 = "S_AkiSizuha_Boss_1";
		/// <summary>
		/// 秋符「秋叶的连契」
		/// 随机为2个手中的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_2 = "S_AkiSizuha_Boss_2";
		/// <summary>
		/// 秋符「秋风的骑袭」
		/// 根据手牌中的<color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>的数量，向随机敌人重复释放。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_3 = "S_AkiSizuha_Boss_3";
		/// <summary>
		/// 秋符「秋月的觉醒」
		/// 为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延。
		/// 向手中置入1张<color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_4 = "S_AkiSizuha_Boss_4";
		/// <summary>
		/// 枯道「Lost Windrow」
		/// 丢弃手中所有带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能，并将等于丢弃技能数量的<color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>置入手中。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_5 = "S_AkiSizuha_Boss_5";
		/// <summary>
		/// 「金色传说」
		/// 手中每个带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能都会增加该技能20%的治疗量。
		/// 使用后，为手中所有技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_6 = "S_AkiSizuha_Boss_6";
		/// <summary>
		/// <color=#D1EEEE>「悲秋·牧凋人的杏棠花」</color>
		/// 抽取1个技能。
		/// 该技能因为交换而丢弃时，抽取1个技能。
		/// 回合结束时，如果该技能在手中，向随机友方施加1层<color=#42417B>[凋零]</color>（优先选择<color=#42417B>[凋零]</color>层数未满的友军）。
		/// </summary>
        public static string Skill_S_AkiSizuha_Boss_P = "S_AkiSizuha_Boss_P";
		/// <summary>
		/// 「枫叶红尽染」
		/// 抽取2个技能，并为其添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 如果抽取的技能已经拥有了<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>，将其丢弃并再次抽取技能（最多重复2次）。
		/// </summary>
        public static string Skill_S_AkiSizuha_Lucy1 = "S_AkiSizuha_Lucy1";
		/// <summary>
		/// <color=#D1EEEE>「牧凋人的杏棠花」</color>
		/// 抽取1个技能。
		/// 该技能因为交换而丢弃时，抽取1个技能。
		/// 该技能被施加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>后，向随机敌人施加1层<color=#42417B>[凋零]</color>（优先选择<color=#42417B>[凋零]</color>层数未满的敌人）。
		/// 回合结束时，如果该技能有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>，丢弃该技能并抽取1个技能。（不触发下一个效果）
		/// 回合结束时，如果该技能在手中，向随机敌人施加1层<color=#42417B>[凋零]</color>（优先选择<color=#42417B>[凋零]</color>层数未满的敌人）。
		/// </summary>
        public static string Skill_S_AkiSizuha_P = "S_AkiSizuha_P";
		/// <summary>
		/// 秋符「悲寂秋月与少女之情」
		/// 如果自身拥有[秋意渐浓]，额外施加1层<color=#FF3030>[秋意]</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_R_1 = "S_AkiSizuha_R_1";
		/// <summary>
		/// 凋零「红叶神的默许」
		/// 如果自身拥有[红叶神的默许]，额外施加1层<color=#42417B>[凋零]</color>。
		/// </summary>
        public static string Skill_S_AkiSizuha_R_2 = "S_AkiSizuha_R_2";
		/// <summary>
		/// 「金色传说」
		/// 「红叶共鸣」：为手中的所有技能增加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
		/// 减少手牌中所有带有<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>的技能1点费用消耗。
		/// </summary>
        public static string Skill_S_AkiSizuha_R_3 = "S_AkiSizuha_R_3";
		/// <summary>
		/// 秋符「不人气的神明姐妹」
		/// 恢复3点法力值。
		/// 如果秋静叶存活，向手中置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// 如果秋穰子存活，向手中置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_Aki_Lucy1 = "S_Aki_Lucy1";
		/// <summary>
		/// 秋符「不人气的神明姐妹」
		/// 恢复3点法力值。
		/// 如果秋静叶存活，向手中置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
		/// 如果秋穰子存活，向手中置入1张<color=#D1EEEE>「收实者的梨樱草」</color>。
		/// </summary>
        public static string Skill_S_Aki_Lucy2 = "S_Aki_Lucy2";
		/// <summary>
		/// 秋符「平淡秋季与少女闲暇」
		/// <color=#919191>同时学习秋符「悲寂秋月与少女之情」与秋符「无常秋日与少女的心」后，在战斗开始时置入牌库底。</color>
		/// </summary>
        public static string Skill_S_Aki_R_1 = "S_Aki_R_1";
		/// <summary>
		/// 消逝「秋神姐妹的放纵」
		/// 同时给予秋穰子[秋日的消亡]增益。
		/// <color=#919191>同时学习凋零「红叶神的默许」与枯萎「谷物神的允诺」后，在战斗开始时置入牌库底。</color>
		/// </summary>
        public static string Skill_S_Aki_R_2 = "S_Aki_R_2";
		/// <summary>
		/// 金秋「秋神姐妹的共舞」
		/// 放逐牌库、手牌、弃牌库中所有带有放逐的技能。随后，依据放逐的技能的数量：
		/// 1.抽取X个技能（不会超过手牌上限）。
		/// 2.恢复X点法力值（不会超过法力值上限）。
		/// 3.生成X*4点的防护墙。
		/// 4.超额治疗所有友军X点生命值。
		/// （X为放逐的技能的数量）
		/// <color=#919191>同时学习秋静叶的「金色传说」与秋穰子的「金色传说」后，在战斗开始时置入牌库底。</color>
		/// </summary>
        public static string Skill_S_Aki_R_3 = "S_Aki_R_3";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// English:
		/// 就是你们……把收获祭破坏的吧！
		/// Japanese:
		/// 収穫祭を台無しにしたのはあなたたちでしょう？
		/// Chinese:
		/// 就是你们……把收获祭破坏的吧！
		/// Chinese-TW:
		/// 就是你們……把收穫祭破壞的吧！
		/// </summary>
        public static string BattleDiaAkiSisterNormalStart1 => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("BattleDia/AkiSister/Normal/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// 不可饶恕……
		/// Japanese:
		/// 許さない......
		/// Chinese:
		/// 不可饶恕……
		/// Chinese-TW:
		/// 不可饒恕……
		/// </summary>
        public static string BattleDiaAkiSisterNormalStart2 => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("BattleDia/AkiSister/Normal/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// 感受神明的怒火吧！
		/// Japanese:
		/// 神々の怒りを受けなさい！
		/// Chinese:
		/// 感受神明的怒火吧！
		/// Chinese-TW:
		/// 感受神明的怒火吧！
		/// </summary>
        public static string BattleDiaAkiSisterNormalStart3 => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("BattleDia/AkiSister/Normal/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// <color=#00FFFF>Dodge!</color>
		/// Japanese:
		/// <color=#00FFFF>回避！</color>
		/// Chinese:
		/// <color=#00FFFF>回避！</color>
		/// Chinese-TW:
		/// <color=#00FFFF>回避！</color>
		/// </summary>
        public static string BattleDiaAkiSizuha_FlowersDodge => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("BattleDia/AkiSizuha_Flowers/Dodge");
		/// <summary>
		/// Korean:
		/// English:
		/// All ally
		/// Japanese:
		/// すべての味方
		/// Chinese:
		/// 所有友军
		/// Chinese-TW:
		/// 所有友軍
		/// </summary>
        public static string BuffAllally => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("Buff/Allally");
		/// <summary>
		/// Korean:
		/// English:
		/// Self
		/// Japanese:
		/// 自身
		/// Chinese:
		/// 自身
		/// Chinese-TW:
		/// 自身
		/// </summary>
        public static string BuffSelf => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("Buff/Self");
		/// <summary>
		/// Korean:
		/// English:
		/// 我的烤番薯味道也不差的哦！
		/// Japanese:
		/// 私の焼き芋もなかなか美味しいですよ！ 
		/// Chinese:
		/// 我的烤番薯味道也不差的哦！
		/// Chinese-TW:
		/// 我的烤番薯味道也不差的哦！
		/// </summary>
        public static string DiaPotatos => ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate("Dia/Potatos");

    }
}