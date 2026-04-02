using ChronoArkMod;
namespace CirnoAndDaiyousei
{
    public static class ModItemKeys
    {
		/// <summary>
		/// 大妖精
		/// </summary>
        public static string Enemy_Boss_Daiyousei = "Boss_Daiyousei";
		/// <summary>
		/// 蓝大妖精
		/// </summary>
        public static string Enemy_Boss_Daiyousei_Blue = "Boss_Daiyousei_Blue";
		/// <summary>
		/// 粉大妖精
		/// </summary>
        public static string Enemy_Boss_Daiyousei_Pink = "Boss_Daiyousei_Pink";
		/// <summary>
		/// 蕾蒂·霍瓦特洛克
		/// </summary>
        public static string Enemy_Boss_LettyWhiterock = "Boss_LettyWhiterock";
		/// <summary>
		/// <sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>
		/// 自身被施加超过层数上限的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益时，如果不处于无法行动状态，立即对自身施加1次<color=#00BFFF>冻结</color>。如果成功施加，则解除自身的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// </summary>
        public static string Buff_B_Cirno_0 = "B_Cirno_0";
		/// <summary>
		/// <color=#1E90FF>勇气</color>
		/// </summary>
        public static string Buff_B_Cirno_Explorer_0 = "B_Cirno_Explorer_0";
		/// <summary>
		/// 探测！
		/// 无法攻击&target以外的目标。
		/// 攻击目标时减少1层。
		/// </summary>
        public static string Buff_B_Cirno_Explorer_1 = "B_Cirno_Explorer_1";
		/// <summary>
		/// 「不懈探索」
		/// 每次交换或弃牌前，先进行一次<color=#6A5ACD>探底</color>。
		/// 每回合结束时，如果本回合内<color=#6A5ACD>探底</color>的次数不少于3次，消耗所有“<color=#1E90FF>勇气</color>”增益层数并根据消耗的层数使手中的技能从上到下依次费用消耗减少1点。
		/// 如果以此方式让至少9个不同的技能减少了费用，进行世纪的大发现！
		/// </summary>
        public static string Buff_B_Cirno_Explorer_R_3 = "B_Cirno_Explorer_R_3";
		/// <summary>
		/// 「壮绝旅途」
		/// 每次换牌前，先进行一次<color=#6A5ACD>探底</color>。
		/// 每次<color=#6A5ACD>探底</color>时，如果选择了牌，令该牌费用变为0。
		/// </summary>
        public static string Buff_B_Cirno_Explorer_R_3_0 = "B_Cirno_Explorer_R_3_0";
		/// <summary>
		/// 「不懈探索」-记录
		/// 不懈探索已经记录过的技能：&a
		/// </summary>
        public static string Buff_B_Cirno_Explorer_R_3_Record = "B_Cirno_Explorer_R_3_Record";
		/// <summary>
		/// 勇气之心
		/// 暂时获得被动[凝聚的勇气之力]。
		/// </summary>
        public static string Buff_B_Cirno_Explorer_Tem = "B_Cirno_Explorer_Tem";
		/// <summary>
		/// 冻青蛙！
		/// 本回合内，每产生一次<color=#00BFFF>冻结</color>，回复1点费用并抽取1个技能。
		/// 剩余次数：&a
		/// </summary>
        public static string Buff_B_Cirno_Lucy3 = "B_Cirno_Lucy3";
		/// <summary>
		/// 冰冻刀刃
		/// 攻击命中后若目标仍然存活，则对目标施加<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益[&a%]。
		/// 成功施加<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益时减少1层。
		/// </summary>
        public static string Buff_B_Cirno_S_4 = "B_Cirno_S_4";
		/// <summary>
		/// 冻伤疗法
		/// </summary>
        public static string Buff_B_Cirno_S_6 = "B_Cirno_S_6";
		/// <summary>
		/// 「Frost Columns」
		/// 每当敌人瞄准友军时，<b>抢先在敌人行动前</b>攻击，给予其1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益与&a（50%攻击力）点伤害；如果其的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益层数不大于3层，改为给予其2层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益与&b（80%攻击力）点伤害。
		/// </summary>
        public static string Buff_B_Cirno_S_R_1 = "B_Cirno_S_R_1";
		/// <summary>
		/// 「Perfect Freeze」
		/// 自身施加的<color=#00BFFF>冻结</color>效果强化为完美防御。
		/// 自身处于<color=#00BFFF>冻结</color>时，更容易受到敌人攻击。
		/// 受到攻击时，如果自身处于<color=#00BFFF>冻结</color>，反击攻击者&a（50%攻击力）点伤害并施加1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// </summary>
        public static string Buff_B_Cirno_S_R_2 = "B_Cirno_S_R_2";
		/// <summary>
		/// 「Frost King」
		/// 本场战斗中，自己可以在<color=#00BFFF>冻结</color>的状态下行动。
		/// 攻击敌人时，给予1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// 自身施加<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益后，如果目标的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益层数不少于3层，额外施加1层洞察。
		/// </summary>
        public static string Buff_B_Cirno_S_R_3 = "B_Cirno_S_R_3";
		/// <summary>
		/// <color=#00BFFF>冻结</color>
		/// 无法行动。
		/// 当敌方解除<color=#00BFFF>冻结</color>时，只会叠加4层干扰抗性。
		/// 当友方解除<color=#00BFFF>冻结</color>时，不会叠加干扰抗性。
		/// </summary>
        public static string Buff_B_Cirno_T_1 = "B_Cirno_T_1";
		/// <summary>
		/// 过冷
		/// </summary>
        public static string Buff_B_Cirno_T_8 = "B_Cirno_T_8";
		/// <summary>
		/// 恶作剧！
		/// 按下回合结束时，对&a使用一张普通攻击，然后解除。
		/// </summary>
        public static string Buff_B_Cirno_T_9 = "B_Cirno_T_9";
		/// <summary>
		/// <sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>
		/// 受到&a的治疗时，如果自身体力值未满，消耗1层此增益使治疗量增加&b（&a的39%治疗力）点。
		/// </summary>
        public static string Buff_B_Daiyousei_0 = "B_Daiyousei_0";
		/// <summary>
		/// 无名的妖精骑士
		/// 受到攻击后，给予攻击者1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// </summary>
        public static string Buff_B_Daiyousei_Blue_P = "B_Daiyousei_Blue_P";
        public static string Buff_B_Daiyousei_Blue_Speek = "B_Daiyousei_Blue_Speek";
		/// <summary>
		/// <color=#B0E0E6>冻伤</color>
		/// 自身被施加超过层数上限的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益时，如果不处于无法行动状态，立即对自身施加1次<color=#00BFFF>冻结</color>。如果成功施加，则解除自身的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// </summary>
        public static string Buff_B_Daiyousei_Blue_T_0 = "B_Daiyousei_Blue_T_0";
		/// <summary>
		/// 无名的妖精公主
		/// 友军受到攻击后，立刻对其进行一次&a（10%治疗力）的治疗。
		/// </summary>
        public static string Buff_B_Daiyousei_Boss_P = "B_Daiyousei_Boss_P";
		/// <summary>
		/// 无名的妖精公主
		/// </summary>
        public static string Buff_B_Daiyousei_CirnoSpeek = "B_Daiyousei_CirnoSpeek";
		/// <summary>
		/// 接口启动隐藏buff
		/// </summary>
        public static string Buff_B_Daiyousei_EX = "B_Daiyousei_EX";
		/// <summary>
		/// <color=#00FA9A>希望</color>
		/// </summary>
        public static string Buff_B_Daiyousei_Hope_0 = "B_Daiyousei_Hope_0";
		/// <summary>
		/// 「希望乡」
		/// 其他友军释放技能指向单个敌人时，自身会对其进行一次视作被动反击的追击。该追击不会消耗“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”，同时也不会获得“<color=#00FA9A>希望</color>”。
		/// 本场战斗内，被动的反击会连锁治疗自身相当于伤害量一半的治疗量。
		/// 每回合将一张费用为0，附带放逐的希望「灼热的希望之力」置入手中。
		/// </summary>
        public static string Buff_B_Daiyousei_Hope_R_3 = "B_Daiyousei_Hope_R_3";
		/// <summary>
		/// <color=#00FA9A>希望</color>
		/// </summary>
        public static string Buff_B_Daiyousei_Hope_R_3_0 = "B_Daiyousei_Hope_R_3_0";
		/// <summary>
		/// 希望之心
		/// 暂时获得特殊稀有技能无名「已然忘却的妖精之乡」。
		/// </summary>
        public static string Buff_B_Daiyousei_Hope_Tem = "B_Daiyousei_Hope_Tem";
		/// <summary>
		/// 愤怒的妖精们！
		/// </summary>
        public static string Buff_B_Daiyousei_Lunatic = "B_Daiyousei_Lunatic";
		/// <summary>
		/// 大酱的援护
		/// </summary>
        public static string Buff_B_Daiyousei_P = "B_Daiyousei_P";
		/// <summary>
		/// 无名的妖精禁卫
		/// 受到攻击后，给予攻击者仅持续1回合的[浓雾笼罩]减益。
		/// </summary>
        public static string Buff_B_Daiyousei_Pink_P = "B_Daiyousei_Pink_P";
		/// <summary>
		/// 浓雾笼罩
		/// </summary>
        public static string Buff_B_Daiyousei_Pink_T_0 = "B_Daiyousei_Pink_T_0";
		/// <summary>
		/// 种子萌发
		/// 回合开始时，优先抽取自己的一个治疗技能，然后解除该增益。
		/// </summary>
        public static string Buff_B_Daiyousei_S_2 = "B_Daiyousei_S_2";
		/// <summary>
		/// 新叶生长
		/// </summary>
        public static string Buff_B_Daiyousei_S_3 = "B_Daiyousei_S_3";
		/// <summary>
		/// 野花绽放
		/// </summary>
        public static string Buff_B_Daiyousei_S_4 = "B_Daiyousei_S_4";
		/// <summary>
		/// 硕果累累
		/// 回合开始时，如果该角色拥有的“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”的增益层数不为3，消耗该增益的层数，获得等量层数的“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”直至3层。
		/// </summary>
        public static string Buff_B_Daiyousei_S_5 = "B_Daiyousei_S_5";
		/// <summary>
		/// 粼粼波光
		/// 如果自身拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”，获得体力极限保护。
		/// </summary>
        public static string Buff_B_Daiyousei_S_7 = "B_Daiyousei_S_7";
		/// <summary>
		/// 「湖中少女的守护者」
		/// 自身受到的伤害减少30%并由&a承受该部分伤害。
		/// 自身受到治疗时，&a同时受到相当于一半的治疗量的治疗。
		/// 自身被施加“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”时，同时向&a施加。
		/// </summary>
        public static string Buff_B_Daiyousei_S_8 = "B_Daiyousei_S_8";
		/// <summary>
		/// 妖精大战争！
		/// </summary>
        public static string Buff_B_Daiyousei_S_R_2 = "B_Daiyousei_S_R_2";
		/// <summary>
		/// 妖精们的守护者
		/// 本场战斗内，大妖精的被动还会在受到伤害时生效。
		/// </summary>
        public static string Buff_B_Daiyousei_S_R_2_0 = "B_Daiyousei_S_R_2_0";
		/// <summary>
		/// 「无名的妖精公主」
		/// 自身的所有治疗量固定增加1点。
		/// 每回合开始时，给予所有友军1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Buff_B_Daiyousei_S_R_3 = "B_Daiyousei_S_R_3";
		/// <summary>
		/// 「已然忘却的妖精之乡」
		/// 可以在[<color=#00BFFF>冻结</color>]状态下行动。
		/// 使用2费及以上的技能时陷入[<color=#00BFFF>冻结</color>]。
		/// 受到伤害时，立即受到&a的&b（15%治疗力）点治疗。
		/// 受到治疗时，随机解除1层弱化减益或痛苦减益<color=#00BFFF></color>。
		/// </summary>
        public static string Buff_B_Daiyousei_S_R_Ex = "B_Daiyousei_S_R_Ex";
		/// <summary>
		/// 浓雾笼罩
		/// </summary>
        public static string Buff_B_Daiyousei_T_1 = "B_Daiyousei_T_1";
		/// <summary>
		/// 蕾蒂遗物buff
		/// </summary>
        public static string Buff_B_LettyWhiterock_Gift = "B_LettyWhiterock_Gift";
		/// <summary>
		/// 永霜之躯
		/// 受到攻击后，向攻击者施加1层[<color=#FFFAFA>寒气</color>]。（每回合最多触发3次）
		/// 受到伤害时，如果伤害来源拥有[<color=#FFFAFA>寒气</color>]减益，每拥有1层[<color=#FFFAFA>寒气</color>]减益，受到的伤害减少9.9%；如果伤害来源拥有[残阳]，改为每层减少6.6%。
		/// <Hard>即使伤害来源拥有[残阳]，拥有的每层[<color=#FFFAFA>寒气</color>]依旧提供9.9%的受到伤害降低。</Hard>
		/// 每损失150点体力值，向所有调查员施加2层[<color=#FFFAFA>寒气</color>]。
		/// <Hard>改为每损失100点体力值，向所有调查员施加2层[<color=#FFFAFA>寒气</color>]。</Hard>
		/// 当前已损失血量：&a
		/// </summary>
        public static string Buff_B_LettyWhiterock_P = "B_LettyWhiterock_P";
		/// <summary>
		/// 纷乱冰雨
		/// 每回合开始时，对所有调查员施加1层[<color=#FFFAFA>寒气</color>]。
		/// <Hard>自身的速度每比调查员方高出1，攻击力与治疗力增加5%。</Hard>
		/// </summary>
        public static string Buff_B_LettyWhiterock_P_0 = "B_LettyWhiterock_P_0";
		/// <summary>
		/// 彻骨深寒
		/// <color=#EE2C2C>如果所有敌人的[<color=#FFFAFA>寒气</color>]层数总和不小于&a……</color>
		/// </summary>
        public static string Buff_B_LettyWhiterock_P_1 = "B_LettyWhiterock_P_1";
		/// <summary>
		/// <color=#E0FFFF>永冬之境</color>
		/// 该角色施加的[<color=#FFFAFA>寒气</color>]的持续时间变为无限。
		/// </summary>
        public static string Buff_B_LettyWhiterock_R_S_0 = "B_LettyWhiterock_R_S_0";
		/// <summary>
		/// 残阳
		/// 无效自身的[<color=#FFFAFA>寒气</color>]减益造成的属性值降低。
		/// </summary>
        public static string Buff_B_LettyWhiterock_S_0 = "B_LettyWhiterock_S_0";
		/// <summary>
		/// 自机狙目标
		/// </summary>
        public static string Buff_B_LettyWhiterock_Trace = "B_LettyWhiterock_Trace";
		/// <summary>
		/// 寒气
		/// 每次获得此效果时，各个属性的减少的幅度等同于当前层数（不包括速度）。
		/// 如果拥有[<color=#FFFAFA>寒气</color>]的层数不小于8，且自身不处于[<color=#00BFFF>冻结</color>]状态，被施加[<color=#FFFAFA>寒气</color>]时同时被施加[<color=#00BFFF>冻结</color>]。
		/// </summary>
        public static string Buff_B_LettyWhiterock_T_0 = "B_LettyWhiterock_T_0";
		/// <summary>
		/// 琪露诺
		/// Passive:
		/// 敌人出现时，对其施加1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// 自身处于<color=#00BFFF>冻结</color>状态时，更容易受到敌人攻击，并且受击时给予所有敌人1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// </summary>
        public static string Character_Cirno = "Cirno";
        public static string ImageDatas_Cirno_Image = "Cirno_Image";
        public static string ImageDatas_Daiyousei_Image = "Daiyousei_Image";
        public static string SimpleCampDialogue_CampDial_Cirno_Hein = "CampDial_Cirno_Hein";
        public static string SimpleCampDialogue_CampDial_Cirno_Joey = "CampDial_Cirno_Joey";
        public static string SimpleCampDialogue_CampDial_Cirno_Sizz = "CampDial_Cirno_Sizz";
        public static string SimpleCampDialogue_CampDial_Cirno_Miss = "CampDial_Cirno_Miss";
        public static string SimpleCampDialogue_CampDial_Cirno_Azar = "CampDial_Cirno_Azar";
        public static string SimpleCampDialogue_CampDial_Cirno_Lian = "CampDial_Cirno_Lian";
        public static string SimpleCampDialogue_CampDial_Cirno_Iron = "CampDial_Cirno_Iron";
        public static string SimpleCampDialogue_CampDial_Cirno_Charon = "CampDial_Cirno_Charon";
        public static string SimpleCampDialogue_CampDial_Cirno_SilverStein = "CampDial_Cirno_SilverStein";
        public static string SimpleCampDialogue_CampDial_Cirno_Huz = "CampDial_Cirno_Huz";
        public static string SimpleCampDialogue_CampDial_Cirno_Narhan = "CampDial_Cirno_Narhan";
        public static string SimpleCampDialogue_CampDial_Cirno_Johan = "CampDial_Cirno_Johan";
        public static string SimpleCampDialogue_CampDial_Cirno_Ilya = "CampDial_Cirno_Ilya";
        public static string SimpleCampDialogue_CampDial_Cirno_Leryn = "CampDial_Cirno_Leryn";
        public static string SimpleCampDialogue_CampDial_Cirno_Momori = "CampDial_Cirno_Momori";
        public static string SimpleCampDialogue_CampDial_Cirno_Daiyousei = "CampDial_Cirno_Daiyousei";
        public static string SimpleCampDialogue_CampDial_Cirno_Patchouli = "CampDial_Cirno_Patchouli";
        public static string SimpleCampDialogue_CampDial_Cirno_RemiliaScarlet = "CampDial_Cirno_RemiliaScarlet";
        public static string SimpleCampDialogue_CampDial_Cirno_FlandreScarlet = "CampDial_Cirno_FlandreScarlet";
        public static string SimpleCampDialogue_CampDial_Cirno_IzayoiSakuya = "CampDial_Cirno_IzayoiSakuya";
        public static string SimpleCampDialogue_CampDial_Cirno_Reisen = "CampDial_Cirno_Reisen";
        public static string SimpleCampDialogue_CampDial_Cirno_Mokou = "CampDial_Cirno_Mokou";
        public static string SimpleCampDialogue_CampDial_Cirno_Youmu = "CampDial_Cirno_Youmu";
        public static string SimpleCampDialogue_CampDial_Cirno_TouhouAlice = "CampDial_Cirno_TouhouAlice";
		/// <summary>
		/// 巧克力刀
		/// 在篝火处与<color=#96B9FF>稀有</color>及以上品质的装备合成时升级为<color=#FFB900>中奖剑</color>。
		/// <color=#919191>正义使者手持的巧克力长刀，拿在手里瞬间感觉燃起来了！</color>
		/// </summary>
        public static string Item_Equip_Cirno_ChocolateSword = "Cirno_ChocolateSword";
		/// <summary>
		/// 琪露诺的圣剑
		/// 受到攻击后，获得1层“<color=#1E90FF>勇气</color>”增益。
		/// 第三回合开始时，将一张奥义「超⑨武神霸斩」加入手中。
		/// <color=#919191>六把武器组合之后的全新形态，拥有极其强大的破坏力。</color>
		/// </summary>
        public static string Item_Equip_Cirno_CirnoSword = "Cirno_CirnoSword";
		/// <summary>
		/// 饼干剑
		/// 在篝火处与普通及以上品质的装备合成时升级为<color=#74FF3E>西瓜刀</color>。
		/// <color=#919191>看起来很好吃，实际上由于被原使用者的正义感所浸染而变得坚硬无比。</color>
		/// </summary>
        public static string Item_Equip_Cirno_CookieSword = "Cirno_CookieSword";
        public static string Character_Skin_Cirno_Explorer = "Cirno_Explorer";
        public static string ImageDatas_Cirno_Explorer_Passive = "Cirno_Explorer_Passive";
        public static string Character_Skin_Cirno_Fumo = "Cirno_Fumo";
        public static string Character_Skin_Cirno_Mikuji = "Cirno_Mikuji";
		/// <summary>
		/// 中奖剑
		/// 受到攻击后，获得1层“<color=#1E90FF>勇气</color>”增益。
		/// 在篝火处与<color=#FF24E3>英雄</color>及以上品质的装备合成时升级为<color=#FFB900>琪露诺的圣剑</color>。
		/// <color=#919191>形似冰棒的双手巨剑，带来正义的制裁，想要再来一发吗？</color>
		/// </summary>
        public static string Item_Equip_Cirno_PopsicleStickSword = "Cirno_PopsicleStickSword";
		/// <summary>
		/// 西瓜刀
		/// 在篝火处与<color=#74FF3E>高级</color>及以上品质的装备合成时升级为<color=#96B9FF>巧克力刀</color>。
		/// <color=#919191>名副其实的西瓜模样的刀，持有者会感觉充满正义感。</color>
		/// </summary>
        public static string Item_Equip_Cirno_WatermelonSword = "Cirno_WatermelonSword";
		/// <summary>
		/// 大妖精
		/// Passive:
		/// 所有友方在受到攻击后，大妖精会立即对其进行一次10%治疗力的治疗。
		/// </summary>
        public static string Character_Daiyousei = "Daiyousei";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Hein = "CampDial_Daiyousei_Hein";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Joey = "CampDial_Daiyousei_Joey";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Sizz = "CampDial_Daiyousei_Sizz";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Trisha = "CampDial_Daiyousei_Trisha";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Miss = "CampDial_Daiyousei_Miss";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Azar = "CampDial_Daiyousei_Azar";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Lian = "CampDial_Daiyousei_Lian";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Pheonix = "CampDial_Daiyousei_Pheonix";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Priest = "CampDial_Daiyousei_Priest";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Iron = "CampDial_Daiyousei_Iron";
        public static string SimpleCampDialogue_CampDial_Daiyousei_SilverStein = "CampDial_Daiyousei_SilverStein";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Huz = "CampDial_Daiyousei_Huz";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Narhan = "CampDial_Daiyousei_Narhan";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Johan = "CampDial_Daiyousei_Johan";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Leryn = "CampDial_Daiyousei_Leryn";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Momori = "CampDial_Daiyousei_Momori";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Cirno = "CampDial_Daiyousei_Cirno";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Patchouli = "CampDial_Daiyousei_Patchouli";
        public static string SimpleCampDialogue_CampDial_Daiyousei_RemiliaScarlet = "CampDial_Daiyousei_RemiliaScarlet";
        public static string SimpleCampDialogue_CampDial_Daiyousei_FlandreScarlet = "CampDial_Daiyousei_FlandreScarlet";
        public static string SimpleCampDialogue_CampDial_Daiyousei_IzayoiSakuya = "CampDial_Daiyousei_IzayoiSakuya";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Reisen = "CampDial_Daiyousei_Reisen";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Mokou = "CampDial_Daiyousei_Mokou";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Youmu = "CampDial_Daiyousei_Youmu";
        public static string SimpleCampDialogue_CampDial_Daiyousei_TouhouAlice = "CampDial_Daiyousei_TouhouAlice";
        public static string SimpleCampDialogue_CampDial_Daiyousei_Eirin = "CampDial_Daiyousei_Eirin";
        public static string Character_Skin_Daiyousei_Fumo = "Daiyousei_Fumo";
        public static string Character_Skin_Daiyousei_Hope = "Daiyousei_Hope";
        public static string VFXSkill_Daiyousei_Hope_0 = "Daiyousei_Hope_0";
        public static string VFXSkill_Daiyousei_Hope_R_3 = "Daiyousei_Hope_R_3";
		/// <summary>
		/// 充满希望的人偶
		/// 所有友军受到的大于0的治疗量增加1点。
		/// </summary>
        public static string Item_Passive_Daiyousei_Hope_Doll = "Daiyousei_Hope_Doll";
		/// <summary>
		/// 充满希望的发饰
		/// 受到治疗量大于0的治疗后，获得1层“希望”增益。
		/// </summary>
        public static string Item_Equip_Daiyousei_Hope_Hair_Accessory = "Daiyousei_Hope_Hair_Accessory";
        public static string ImageDatas_Daiyousei_Hope_Passive = "Daiyousei_Hope_Passive";
        public static string Character_Skin_Daiyousei_Maid = "Daiyousei_Maid";
        public static string Character_Skin_Daiyousei_Mikuji = "Daiyousei_Mikuji";
		/// <summary>
		/// <color=#6A5ACD>探底</color>
		/// 查看抽牌库中最下面的3个技能，然后可以选择其中1个放在牌库的最上方。
		/// </summary>
        public static string SkillKeyword_Dredge = "Dredge";
		/// <summary>
		/// 寒气结晶
		/// 回合开始时，给予所有敌人1层[<color=#FFFAFA>寒气</color>]。
		/// 受到攻击后，给予攻击者1层[<color=#FFFAFA>寒气</color>]。
		/// 受到带有寒气的敌人攻击时，敌人每拥有1层[<color=#FFFAFA>寒气</color>]，受到的伤害降低9.9%。
		/// 该遗物施加的[<color=#FFFAFA>寒气</color>]的持续时间延长1回合。
		/// </summary>
        public static string Item_Passive_LettyWhiterockGift = "LettyWhiterockGift";
        public static string EnemyQueue_Queue_Daiyousei = "Queue_Daiyousei";
        public static string EnemyQueue_Queue_LettyWhiterock = "Queue_LettyWhiterock";
		/// <summary>
		/// <color=#6A5ACD>再起</color>
		/// 回合结束时，如果满足后缀中的条件，会将弃牌库中的此卡重新抽取回手中。
		/// </summary>
        public static string SkillKeyword_Redraw_End = "Redraw_End";
		/// <summary>
		/// 妖精之家
		/// 和<b>特殊精英怪们</b>战斗。
		/// 胜利时获得特别奖励。
		/// <b>（确定奖励：钥匙）</b>
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_RE_DaiyouseiHouse = "RE_DaiyouseiHouse";
		/// <summary>
		/// 埋“剑”圣地
		/// 获得“饼干剑”。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_RE_IceSword = "RE_IceSword";
		/// <summary>
		/// 凌冬之地
		/// 可与特殊BOSS-“蕾蒂·霍瓦特洛克”战斗
		/// “蕾蒂·霍瓦特洛克”代替当前区域的BOSS出场。
		/// 若已经和当前区域的BOSS结束战斗，此事件无效。
		/// Button
		/// ButtonToolTip
		/// </summary>
        public static string RandomEvent_RE_LettyWhiterockBattle = "RE_LettyWhiterockBattle";
        public static string SkillEffect_SE_S_S_Cirno_0 = "SE_S_S_Cirno_0";
        public static string SkillEffect_SE_S_S_Cirno_1 = "SE_S_S_Cirno_1";
        public static string SkillEffect_SE_S_S_Cirno_5 = "SE_S_S_Cirno_5";
        public static string SkillEffect_SE_S_S_Cirno_Explorer_R_3 = "SE_S_S_Cirno_Explorer_R_3";
        public static string SkillEffect_SE_S_S_Cirno_Explorer_R_3_0 = "SE_S_S_Cirno_Explorer_R_3_0";
        public static string SkillEffect_SE_S_S_Cirno_R_1 = "SE_S_S_Cirno_R_1";
        public static string SkillEffect_SE_S_S_Cirno_R_2 = "SE_S_S_Cirno_R_2";
        public static string SkillEffect_SE_S_S_Cirno_R_3 = "SE_S_S_Cirno_R_3";
        public static string SkillEffect_SE_S_S_Daiyousei_2 = "SE_S_S_Daiyousei_2";
        public static string SkillEffect_SE_S_S_Daiyousei_Hope_0 = "SE_S_S_Daiyousei_Hope_0";
        public static string SkillEffect_SE_S_S_Daiyousei_Hope_R_3 = "SE_S_S_Daiyousei_Hope_R_3";
        public static string SkillEffect_SE_S_S_Daiyousei_Pink_0 = "SE_S_S_Daiyousei_Pink_0";
        public static string SkillEffect_SE_S_S_Daiyousei_R_2 = "SE_S_S_Daiyousei_R_2";
        public static string SkillEffect_SE_S_S_Daiyousei_R_3 = "SE_S_S_Daiyousei_R_3";
        public static string SkillEffect_SE_S_S_LettyWhiterock_R_0 = "SE_S_S_LettyWhiterock_R_0";
        public static string SkillEffect_SE_T_S_Cirno_0 = "SE_T_S_Cirno_0";
        public static string SkillEffect_SE_T_S_Cirno_1 = "SE_T_S_Cirno_1";
        public static string SkillEffect_SE_T_S_Cirno_2 = "SE_T_S_Cirno_2";
        public static string SkillEffect_SE_T_S_Cirno_3 = "SE_T_S_Cirno_3";
        public static string SkillEffect_SE_T_S_Cirno_4 = "SE_T_S_Cirno_4";
        public static string SkillEffect_SE_T_S_Cirno_5 = "SE_T_S_Cirno_5";
        public static string SkillEffect_SE_T_S_Cirno_6 = "SE_T_S_Cirno_6";
        public static string SkillEffect_SE_T_S_Cirno_7 = "SE_T_S_Cirno_7";
        public static string SkillEffect_SE_T_S_Cirno_8 = "SE_T_S_Cirno_8";
        public static string SkillEffect_SE_T_S_Cirno_9 = "SE_T_S_Cirno_9";
        public static string SkillEffect_SE_T_S_Cirno_R_1_0 = "SE_T_S_Cirno_R_1_0";
        public static string SkillEffect_SE_T_S_Cirno_R_1_1 = "SE_T_S_Cirno_R_1_1";
        public static string SkillEffect_SE_T_S_Cirno_R_2 = "SE_T_S_Cirno_R_2";
        public static string SkillEffect_SE_T_S_Cirno_R_3 = "SE_T_S_Cirno_R_3";
        public static string SkillEffect_SE_T_S_Cirno_R_Ex = "SE_T_S_Cirno_R_Ex";
        public static string SkillEffect_SE_T_S_Cirno_R_Ex_0 = "SE_T_S_Cirno_R_Ex_0";
        public static string SkillEffect_SE_T_S_Cirno_R_Ex_1 = "SE_T_S_Cirno_R_Ex_1";
        public static string SkillEffect_SE_T_S_Cirno_R_Ex_2 = "SE_T_S_Cirno_R_Ex_2";
        public static string SkillEffect_SE_T_S_Daiyousei_0 = "SE_T_S_Daiyousei_0";
        public static string SkillEffect_SE_T_S_Daiyousei_1 = "SE_T_S_Daiyousei_1";
        public static string SkillEffect_SE_T_S_Daiyousei_3 = "SE_T_S_Daiyousei_3";
        public static string SkillEffect_SE_T_S_Daiyousei_4 = "SE_T_S_Daiyousei_4";
        public static string SkillEffect_SE_T_S_Daiyousei_5 = "SE_T_S_Daiyousei_5";
        public static string SkillEffect_SE_T_S_Daiyousei_7 = "SE_T_S_Daiyousei_7";
        public static string SkillEffect_SE_T_S_Daiyousei_8 = "SE_T_S_Daiyousei_8";
        public static string SkillEffect_SE_T_S_Daiyousei_Blue_0 = "SE_T_S_Daiyousei_Blue_0";
        public static string SkillEffect_SE_T_S_Daiyousei_Blue_1 = "SE_T_S_Daiyousei_Blue_1";
        public static string SkillEffect_SE_T_S_Daiyousei_Boss_0 = "SE_T_S_Daiyousei_Boss_0";
        public static string SkillEffect_SE_T_S_Daiyousei_Boss_1 = "SE_T_S_Daiyousei_Boss_1";
        public static string SkillEffect_SE_T_S_Daiyousei_Hope_0 = "SE_T_S_Daiyousei_Hope_0";
        public static string SkillEffect_SE_T_S_Daiyousei_Hope_P_0 = "SE_T_S_Daiyousei_Hope_P_0";
        public static string SkillEffect_SE_T_S_Daiyousei_Pink_0 = "SE_T_S_Daiyousei_Pink_0";
        public static string SkillEffect_SE_T_S_Daiyousei_Pink_1 = "SE_T_S_Daiyousei_Pink_1";
        public static string SkillEffect_SE_T_S_Daiyousei_R_2 = "SE_T_S_Daiyousei_R_2";
        public static string SkillEffect_SE_T_S_Daiyousei_R_Ex = "SE_T_S_Daiyousei_R_Ex";
        public static string SkillEffect_SE_T_S_LettyWhiterock_0 = "SE_T_S_LettyWhiterock_0";
        public static string SkillEffect_SE_T_S_LettyWhiterock_1 = "SE_T_S_LettyWhiterock_1";
        public static string SkillEffect_SE_T_S_LettyWhiterock_2 = "SE_T_S_LettyWhiterock_2";
        public static string SkillEffect_SE_T_S_LettyWhiterock_3 = "SE_T_S_LettyWhiterock_3";
        public static string SkillEffect_SE_T_S_LettyWhiterock_4 = "SE_T_S_LettyWhiterock_4";
        public static string SkillEffect_SE_T_S_LettyWhiterock_5 = "SE_T_S_LettyWhiterock_5";
        public static string SkillEffect_SE_T_S_LettyWhiterock_R_0 = "SE_T_S_LettyWhiterock_R_0";
		/// <summary>
		/// 无视防御，释放时给予所有敌人1层<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益。
		/// 2费及以上的攻击技能
		/// </summary>
        public static string SkillExtended_SkillEn_Cirno_0 = "SkillEn_Cirno_0";
		/// <summary>
		/// 该技能可在无法行动状态下使用。使用时进行1次<color=#6A5ACD>探底</color>。
		/// </summary>
        public static string SkillExtended_SkillEn_Cirno_1 = "SkillEn_Cirno_1";
		/// <summary>
		/// 当任意友军拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”增益时，恢复1点法力值。释放时对全体非濒死目标造成1点痛苦伤害，之后由大妖精对所有友军进行1次10%治疗力的治疗。
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_Daiyousei_0 = "SkillEn_Daiyousei_0";
		/// <summary>
		/// 释放时如果大妖精仍然存活，给予所有不拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”的友军1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string SkillExtended_SkillEn_Daiyousei_1 = "SkillEn_Daiyousei_1";
		/// <summary>
		/// 随机展示弃牌堆中2X个技能（不包括稀有技能），可以从中选择X个技能，将其置于牌库底（X为消耗的费用）。
		/// 1费及以上的技能
		/// </summary>
        public static string SkillExtended_SkillEn_Daiyousei_2 = "SkillEn_Daiyousei_2";
		/// <summary>
		/// 不懈探索
		/// 该技能的费用消耗降低1点。
		/// </summary>
        public static string SkillExtended_SkillExtended_Cirno_Explorer_R_3 = "SkillExtended_Cirno_Explorer_R_3";
        public static string SkillExtended_SkillExtended_Daiyousei_6 = "SkillExtended_Daiyousei_6";
		/// <summary>
		/// 急冻冷冻法
		/// 如果指向的目标拥有的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益层数不少于2层，额外施加1层‘发怒’。
		/// </summary>
        public static string Skill_S_Cirno_0 = "S_Cirno_0";
		/// <summary>
		/// 冰符「Icicle Fall」
		/// </summary>
        public static string Skill_S_Cirno_1 = "S_Cirno_1";
		/// <summary>
		/// 冰块「Cold Sprinkler」
		/// 如果该技能指向的目标是友军，恢复1点法力值，<color=#6A5ACD>探底</color>一次，并<color=#00BFFF>冻结</color>选择的技能的拥有者。
		/// </summary>
        public static string Skill_S_Cirno_2 = "S_Cirno_2";
		/// <summary>
		/// 冻符「Freeze Atmosphere」
		/// </summary>
        public static string Skill_S_Cirno_3 = "S_Cirno_3";
		/// <summary>
		/// 冰符「Sword Freezer」
		/// <color=#6A5ACD>探底</color>1次，如果选择的技能的拥有者为该技能指向的目标，解除其的<color=#00BFFF>冻结</color>。
		/// </summary>
        public static string Skill_S_Cirno_4 = "S_Cirno_4";
		/// <summary>
		/// 冷符「瞬间冷冻光线」
		/// 无视防御。
		/// 使用时如果目标拥有的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益层数不少于3层，以一半的伤害再次释放1次。
		/// </summary>
        public static string Skill_S_Cirno_5 = "S_Cirno_5";
		/// <summary>
		/// 疗愈「冰冻疗法」
		/// <color=#6A5ACD>探底</color>1次，选择的技能的拥有者于2回合内获得保护体力极限。
		/// 释放时，同时向目标右边的角色释放。
		/// 如果目标拥有痛苦减益，则随机解除1种痛苦减益。
		/// </summary>
        public static string Skill_S_Cirno_6 = "S_Cirno_6";
		/// <summary>
		/// 冰符「Icicle Machine Gun」
		/// 无视防御。
		/// 将一张1费迅速，附带放逐与1回合后弃牌的冰符「Icicle Machine Gun」置入手牌。
		/// 如果指向的目标拥有的<sprite name="CirnoAndDaiyousei_B_Cirno_0"><color=#B0E0E6>冻伤</color>减益层数不小于3层，<color=#6A5ACD>探底</color>1次。
		/// </summary>
        public static string Skill_S_Cirno_7 = "S_Cirno_7";
		/// <summary>
		/// 冻符「Minus K」
		/// <color=#6A5ACD>探底</color>1次。
		/// 如果指向的目标已经处于<color=#00BFFF>冻结</color>，解除<color=#00BFFF>冻结</color>并施加“过冷”。
		/// </summary>
        public static string Skill_S_Cirno_8 = "S_Cirno_8";
		/// <summary>
		/// 妖符「妖精的恶作剧！」
		/// 对所有敌人施加1层“发怒！”。
		/// 对除自己以外的所有友军施加1层“恶作剧！”。
		/// </summary>
        public static string Skill_S_Cirno_9 = "S_Cirno_9";
		/// <summary>
		/// 妖符「妖精的恶作剧！」
		/// 对所有敌人施加1层“发怒！”。
		/// 对除自己以外的所有友军施加1层“恶作剧！”。
		/// </summary>
        public static string Skill_S_Cirno_9_View = "S_Cirno_9_View";
		/// <summary>
		/// 探符「探测分析」
		/// 按顺序猜测牌库顶三张牌的费用，并根据正确的次数依次执行以下效果。
		/// 0次：进行1次<color=#6A5ACD>探底</color>，如果选择的技能的拥有者为自己，抽取该技能。
		/// 1次：消耗1层“<color=#1E90FF>勇气</color>”增益，抽取1个技能。
		/// 2次：消耗1层“<color=#1E90FF>勇气</color>”增益，给予指向的敌人1层“探测！”。
		/// 3次：选择牌库中一个技能，使其费用变为0并加入手牌。
		/// </summary>
        public static string Skill_S_Cirno_Explorer_1 = "S_Cirno_Explorer_1";
		/// <summary>
		/// 探符「探测分析」
		/// 按顺序猜测牌库顶三张牌的费用，并根据正确的次数依次执行以下效果。
		/// 0次：进行1次<color=#6A5ACD>探底</color>，如果选择的技能的拥有者为自己，抽取该技能。
		/// 1次：消耗1层“<color=#1E90FF>勇气</color>”增益，抽取1个技能。
		/// 2次：消耗1层“<color=#1E90FF>勇气</color>”增益，给予指向的敌人1层“探测！”。
		/// 3次：选择牌库中一个技能，使其费用变为0并加入手牌。
		/// </summary>
        public static string Skill_S_Cirno_Explorer_1_View = "S_Cirno_Explorer_1_View";
		/// <summary>
		/// 探符「不懈探索」
		/// 战斗开始时，放在牌库最上方。
		/// </summary>
        public static string Skill_S_Cirno_Explorer_R_3 = "S_Cirno_Explorer_R_3";
		/// <summary>
		/// 探符「壮绝旅途」
		/// </summary>
        public static string Skill_S_Cirno_Explorer_R_3_0 = "S_Cirno_Explorer_R_3_0";
		/// <summary>
		/// 世纪的大发现
		/// 解除「不懈探索」，将一张探符「壮绝旅途」加入手牌。查看各个调查员的稀有技能，并从中各选择1张加入手牌，使其费用变为0。
		/// </summary>
        public static string Skill_S_Cirno_Explorer_R_3_EX = "S_Cirno_Explorer_R_3_EX";
		/// <summary>
		/// 探符「不懈探索」
		/// 战斗开始时，放在牌库最上方。
		/// </summary>
        public static string Skill_S_Cirno_Explorer_R_3_View = "S_Cirno_Explorer_R_3_View";
		/// <summary>
		/// 冻青蛙！
		/// 抽取1个技能。
		/// 每有一个友军处于<color=#00BFFF>冻结</color>状态，优先抽取1个该友军的技能。
		/// </summary>
        public static string Skill_S_Cirno_Lucy1 = "S_Cirno_Lucy1";
		/// <summary>
		/// 冬憩
		/// 抽取3个技能，并<color=#00BFFF>冻结</color>抽到的技能的拥有者。
		/// </summary>
        public static string Skill_S_Cirno_Lucy2 = "S_Cirno_Lucy2";
		/// <summary>
		/// 冰符「Perfect Glacialist」
		/// <color=#6A5ACD>探底</color>1次，那之后抽取2个技能。
		/// </summary>
        public static string Skill_S_Cirno_Lucy3 = "S_Cirno_Lucy3";
		/// <summary>
		/// 霜符「Frost Columns」
		/// </summary>
        public static string Skill_S_Cirno_R_1 = "S_Cirno_R_1";
		/// <summary>
		/// 普通反击
		/// </summary>
        public static string Skill_S_Cirno_R_1_0 = "S_Cirno_R_1_0";
		/// <summary>
		/// 冰冻反击
		/// </summary>
        public static string Skill_S_Cirno_R_1_1 = "S_Cirno_R_1_1";
		/// <summary>
		/// 冻符「Perfect Freeze」
		/// </summary>
        public static string Skill_S_Cirno_R_2 = "S_Cirno_R_2";
		/// <summary>
		/// 冰王「Frost King」
		/// </summary>
        public static string Skill_S_Cirno_R_3 = "S_Cirno_R_3";
		/// <summary>
		/// 冰王「Frost King」
		/// </summary>
        public static string Skill_S_Cirno_R_3_View = "S_Cirno_R_3_View";
		/// <summary>
		/// 奥义「超⑨武神霸斩」
		/// 使用时，
		/// 将倒计时为1的[超⑨武神霸斩-饼干剑]、
		/// 倒计时为2的[超⑨武神霸斩-饼干剑]、
		/// 倒计时为3的[超⑨武神霸斩-巧克力刀]、
		/// 倒计时为4的[超⑨武神霸斩-巧克力刀]、
		/// 倒计时为5的[超⑨武神霸斩-西瓜刀]，
		/// 依次添加到倒计时栏中。
		/// </summary>
        public static string Skill_S_Cirno_R_Ex = "S_Cirno_R_Ex";
		/// <summary>
		/// 「超⑨武神霸斩-饼干剑」
		/// </summary>
        public static string Skill_S_Cirno_R_Ex_0 = "S_Cirno_R_Ex_0";
		/// <summary>
		/// 「超⑨武神霸斩-巧克力刀」
		/// </summary>
        public static string Skill_S_Cirno_R_Ex_1 = "S_Cirno_R_Ex_1";
		/// <summary>
		/// 「超⑨武神霸斩-西瓜刀」
		/// </summary>
        public static string Skill_S_Cirno_R_Ex_2 = "S_Cirno_R_Ex_2";
		/// <summary>
		/// 治愈「温婉的妖精之心」
		/// <color=#6A5ACD>再起</color>：本回合内，触发了至少3次“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Skill_S_Daiyousei_0 = "S_Daiyousei_0";
		/// <summary>
		/// 治愈「温婉的妖精之心」
		/// <color=#6A5ACD>再起</color>：本回合内，触发了至少3次“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Skill_S_Daiyousei_0_View = "S_Daiyousei_0_View";
		/// <summary>
		/// 迷雾「浓雾笼罩的湖面」
		/// 使用时对所有友军施加仅持续1回合的[浓雾笼罩]。
		/// </summary>
        public static string Skill_S_Daiyousei_1 = "S_Daiyousei_1";
		/// <summary>
		/// 无名「无名之种的萌芽」
		/// 给予所有不拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”的友军1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// <color=#6A5ACD>再起</color>：所有友军均不具有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Skill_S_Daiyousei_2 = "S_Daiyousei_2";
		/// <summary>
		/// 无名「无名之叶的生长」
		/// 随机展示弃牌库中的目标的X个技能（不包括露西技能和稀有技能），可以从中选择1个技能，将其置于牌库底（X为拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”的友军数量）。
		/// 使目标以外的友军获得1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// 现在的X值为：&a
		/// </summary>
        public static string Skill_S_Daiyousei_3 = "S_Daiyousei_3";
		/// <summary>
		/// 无名「无名之花的绽放」
		/// 给予所有拥有体力极限的友军额外1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Skill_S_Daiyousei_4 = "S_Daiyousei_4";
		/// <summary>
		/// 无名「无名之实的成熟」
		/// 本回合每消耗了1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”，重复释放1次（最多重复释放3次）。
		/// 本回合消耗的“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”的层数为：&a
		/// </summary>
        public static string Skill_S_Daiyousei_5 = "S_Daiyousei_5";
		/// <summary>
		/// 无名「无名妖精的赠礼」
		/// 仅当所有友军都拥有“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”时可以使用。
		/// 展示弃牌堆中的所有技能（不包括稀有技能），可以从中选择1个技能，将其置于牌库底。
		/// 优先抽取选择的技能的主人的1个技能（未选择则不抽取）。
		/// </summary>
        public static string Skill_S_Daiyousei_6 = "S_Daiyousei_6";
		/// <summary>
		/// 水符「雾之湖的粼粼波光」
		/// </summary>
        public static string Skill_S_Daiyousei_7 = "S_Daiyousei_7";
		/// <summary>
		/// 湖符「湖中少女的守护者」
		/// </summary>
        public static string Skill_S_Daiyousei_8 = "S_Daiyousei_8";
		/// <summary>
		/// 蓝大酱……
		/// </summary>
        public static string Skill_S_Daiyousei_Blue_0 = "S_Daiyousei_Blue_0";
		/// <summary>
		/// 蓝大酱！
		/// </summary>
        public static string Skill_S_Daiyousei_Blue_1 = "S_Daiyousei_Blue_1";
		/// <summary>
		/// 大酱……
		/// </summary>
        public static string Skill_S_Daiyousei_Boss_0 = "S_Daiyousei_Boss_0";
		/// <summary>
		/// 大酱！
		/// </summary>
        public static string Skill_S_Daiyousei_Boss_1 = "S_Daiyousei_Boss_1";
		/// <summary>
		/// 希望「灼热的希望之力」
		/// 使用时如果自身有“<color=#00FA9A>希望</color>”增益，消耗1层并连锁治疗自己&a（39%治疗力）点体力。
		/// <color=#6A5ACD>再起</color>：本回合内，自身获得的“<color=#00FA9A>希望</color>”增益层数不少于2层。
		/// </summary>
        public static string Skill_S_Daiyousei_Hope_0 = "S_Daiyousei_Hope_0";
		/// <summary>
		/// 希望「灼热的希望之力」
		/// 使用时如果自身有“<color=#00FA9A>希望</color>”增益，消耗1层并连锁治疗自己&a（39%治疗力）点体力。
		/// <color=#6A5ACD>再起</color>：本回合内，自身获得的“<color=#00FA9A>希望</color>”增益层数不少于2层。
		/// </summary>
        public static string Skill_S_Daiyousei_Hope_0_View = "S_Daiyousei_Hope_0_View";
		/// <summary>
		/// 希望反击
		/// </summary>
        public static string Skill_S_Daiyousei_Hope_P_0 = "S_Daiyousei_Hope_P_0";
		/// <summary>
		/// 希望皇「希望乡」
		/// </summary>
        public static string Skill_S_Daiyousei_Hope_R_3 = "S_Daiyousei_Hope_R_3";
		/// <summary>
		/// 希望皇「希望乡」
		/// </summary>
        public static string Skill_S_Daiyousei_Hope_R_3_View = "S_Daiyousei_Hope_R_3_View";
		/// <summary>
		/// 自然「漫天的花道」
		/// 抽取1个技能。
		/// 本回合内交换次数增加1次。
		/// <color=#6A5ACD>再起</color>：本回合至少从手中使用了7个技能。
		/// </summary>
        public static string Skill_S_Daiyousei_Lucy1 = "S_Daiyousei_Lucy1";
		/// <summary>
		/// 自然「大酱的精心照料」
		/// 抽取2个技能。
		/// 如果大妖精存活，则由大妖精给予全体友军1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// </summary>
        public static string Skill_S_Daiyousei_Lucy2 = "S_Daiyousei_Lucy2";
		/// <summary>
		/// 妖精的闲暇时光
		/// 随机展示弃牌库中指向目标的3个技能（不包括稀有技能），可以从中选择1个技能，将其置于牌库底。
		/// 随后，抽取2个技能。
		/// </summary>
        public static string Skill_S_Daiyousei_Lucy3 = "S_Daiyousei_Lucy3";
		/// <summary>
		/// 粉大酱……
		/// </summary>
        public static string Skill_S_Daiyousei_Pink_0 = "S_Daiyousei_Pink_0";
		/// <summary>
		/// 粉大酱！
		/// </summary>
        public static string Skill_S_Daiyousei_Pink_1 = "S_Daiyousei_Pink_1";
		/// <summary>
		/// 自然「四季轮回」
		/// 展示弃牌堆中的所有技能，可以从中选择1个技能，将其置于牌库底。
		/// 抽取1个技能。
		/// 给予所有友军1层“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// 将这个技能置于牌库底。
		/// <color=#6A5ACD>再起</color>：本回合内，触发了至少3次“<sprite name="CirnoAndDaiyousei_B_Daiyousei_P"><color=#00FF7F>大酱的照料</color>”。
		/// 该技能可以从牌库中<color=#6A5ACD>再起</color>。
		/// </summary>
        public static string Skill_S_Daiyousei_R_1 = "S_Daiyousei_R_1";
		/// <summary>
		/// 妖符「妖精的领域」
		/// </summary>
        public static string Skill_S_Daiyousei_R_2 = "S_Daiyousei_R_2";
		/// <summary>
		/// 无名「无名的妖精公主」
		/// </summary>
        public static string Skill_S_Daiyousei_R_3 = "S_Daiyousei_R_3";
		/// <summary>
		/// 无名「无名的妖精公主」
		/// </summary>
        public static string Skill_S_Daiyousei_R_3_View = "S_Daiyousei_R_3_View";
		/// <summary>
		/// 无名「已然忘却的妖精之乡」
		/// </summary>
        public static string Skill_S_Daiyousei_R_Ex = "S_Daiyousei_R_Ex";
		/// <summary>
		/// 寒符「Freezing Sun」
		/// 优先攻击最后一个出手的技能的角色（露西除外）。
		/// </summary>
        public static string Skill_S_LettyWhiterock_0 = "S_LettyWhiterock_0";
		/// <summary>
		/// 寒符「Cold Snap」
		/// </summary>
        public static string Skill_S_LettyWhiterock_1 = "S_LettyWhiterock_1";
		/// <summary>
		/// 冬符「Flower Wither Away」
		/// 该技能对[<color=#FFFAFA>寒气</color>]层数不小于6的目标将造成痛苦伤害。
		/// </summary>
        public static string Skill_S_LettyWhiterock_2 = "S_LettyWhiterock_2";
		/// <summary>
		/// 白符「Undulation Ray」
		/// 如果指向的目标拥有不小于6层的[<color=#FFFAFA>寒气</color>]减益，向所有敌人施加1层[<color=#FFFAFA>寒气</color>]减益。
		/// </summary>
        public static string Skill_S_LettyWhiterock_3 = "S_LettyWhiterock_3";
		/// <summary>
		/// 怪符「Table Turning」
		/// 该技能的治疗量增加X*5%。
		/// X为所有敌人拥有的[<color=#FFFAFA>寒气</color>]减益层数。
		/// </summary>
        public static string Skill_S_LettyWhiterock_4 = "S_LettyWhiterock_4";
		/// <summary>
		/// 寒符「Lingering Cold」
		/// 优先指向拥有最多[<color=#FFFAFA>寒气</color>]减益的目标。
		/// 延长目标所有减益1回合。
		/// </summary>
        public static string Skill_S_LettyWhiterock_5 = "S_LettyWhiterock_5";
		/// <summary>
		/// 冬符「Northern Winner」
		/// <color=#919191>迷失在这漫天的风雪之中吧！</color>
		/// </summary>
        public static string Skill_S_LettyWhiterock_R_0 = "S_LettyWhiterock_R_0";
        public static string UnlockWindow_Unlock_Daiyousei = "Unlock_Daiyousei";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// English:
		/// Great Fairy! Let's go home together!
		/// Japanese:
		/// 大妖精！一緒に帰ろう！
		/// Chinese:
		/// 大妖精！我们一起回去吧！
		/// Chinese-TW:
		/// 大妖精！我們一起回去吧！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoEnd1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/End1");
		/// <summary>
		/// Korean:
		/// English:
		/// Got it! Cirno-chan!
		/// Japanese:
		/// 好き！チルノちゃん！
		/// Chinese:
		/// 好！琪露诺酱！
		/// Chinese-TW:
		/// 好！琪露諾醬！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoEnd2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/End2");
		/// <summary>
		/// Korean:
		/// English:
		/// Great Fairy! I came to save you!
		/// Japanese:
		/// 大妖精！助けに来たよ！
		/// Chinese:
		/// 大妖精！我来救你啦！
		/// Chinese-TW:
		/// 大妖精！我來救你啦！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoStart1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// Ah! Cirno-chan...
		/// Japanese:
		/// ああ！チルノちゃん…
		/// Chinese:
		/// 啊！琪露诺酱……
		/// Chinese-TW:
		/// 啊！琪露諾醬……
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoStart2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// What are you doing! I won't allow you to lay a hand on our Fairy Princess!
		/// Japanese:
		/// 何をしている！私たち妖精の王女に手を出すことは許さない！
		/// Chinese:
		/// 你想做什么！不允许对我们的妖精公主动手！
		/// Chinese-TW:
		/// 你想做什麼！不允许對我們的妖精公主動手！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoStart3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// If you insist on going forward, you'll have to step over our corpses first!
		/// Japanese:
		/// どうしても先に進みたいなら、まず我々の死体を踏み越えてみなさい！
		/// Chinese:
		/// 如果你执意要前进，就先跨过我们的尸体吧！
		/// Chinese-TW:
		/// 如果你執意要前進，就先跨過我們的屍體吧！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoStart4 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// Wa-wa-wa, stop fighting!
		/// Japanese:
		/// わーわーわー、喧嘩しないで！
		/// Chinese:
		/// 哇哇哇，不要吵架啊！
		/// Chinese-TW:
		/// 哇哇哇，不要吵架啊！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseCirnoStart5 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Cirno/Start5");
		/// <summary>
		/// Korean:
		/// English:
		/// Huh... Should I not be standing here...
		/// Japanese:
		/// あれ…ここに立っているだけでいいって…
		/// Chinese:
		/// 啊……我是不是不应该站在这里……
		/// Chinese-TW:
		/// 啊……我是不是不應該站在這裡……
		/// </summary>
        public static string BattleDiaDaiyouseiHouseDaiyouseiStart1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Daiyousei/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// What! Great Fairy, you betrayed us!
		/// Japanese:
		/// どうして！大妖精、あなたは私たちを裏切った！
		/// Chinese:
		/// 什么！大妖精，你背叛了我们！
		/// Chinese-TW:
		/// 什麼！大妖精，你背叛了我們！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseDaiyouseiStart2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Daiyousei/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// Feel the wrath of the fairies!
		/// Japanese:
		/// 妖精たちの怒りを受けてみろ。
		/// Chinese:
		/// 感受一下妖精的怒火吧！
		/// Chinese-TW:
		/// 感受一下妖精的怒火吧！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseDaiyouseiStart3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Daiyousei/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// Wah-wah-wah, I'm sorry!
		/// Japanese:
		/// あわわわわ、ごめんなさい！
		/// Chinese:
		/// 哇哇哇，对不起！
		/// Chinese-TW:
		/// 哇哇哇，對不起！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseDaiyouseiStart4 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Daiyousei/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// Intruder! This is the territory of us fairies!
		/// Japanese:
		/// 侵入者め！ここは私たち妖精の領域だ。
		/// Chinese:
		/// 来者何人！这里可是我们妖精们的地盘。
		/// Chinese-TW:
		/// 來者何人！這裡可是我們妖精們的地盤。
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// We can't let the intruder get away easily!
		/// Japanese:
		/// 侵入者を簡単に逃がすわけにはいかない！
		/// Chinese:
		/// 可不能轻易地放过入侵者呢！
		/// Chinese-TW:
		/// 可不能輕易地放過入侵者呢！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// we, we shouldn't be doing this...
		/// Japanese:
		/// わたしたち、このままじゃダメだよ…
		/// Chinese:
		/// 我，我们这样不好吧……
		/// Chinese-TW:
		/// 我、我們這樣不好吧……
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// How did a fairy house get in the Land of Distortion?
		/// Japanese:
		/// 歪みの地に妖精はどうやって来たんだ?
		/// Chinese:
		/// 扭曲之地哪来的妖精小屋？
		/// Chinese-TW:
		/// 扭曲之地哪來的妖精小屋？
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart4 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// We're just passing through......
		/// Japanese:
		/// ただ通りたいだけだ......
		/// Chinese:
		/// 我们单纯只是路过而已……
		/// Chinese-TW:
		/// 我們單純只是路過而已……
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart5 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start5");
		/// <summary>
		/// Korean:
		/// English:
		/// No use talking, protect the Princess!
		/// Japanese:
		/// 話しても無駄だ、王女を守れ！
		/// Chinese:
		/// 多说无益，保护公主！
		/// Chinese-TW:
		/// 多說無益，保護公主！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart6 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start6");
		/// <summary>
		/// Korean:
		/// English:
		/// Fairies, unite!
		/// Japanese:
		/// 妖精たちよ、団結せよ！
		/// Chinese:
		/// 妖精们啊，联合起来！
		/// Chinese-TW:
		/// 妖精們啊，聯合起來！
		/// </summary>
        public static string BattleDiaDaiyouseiHouseNormalStart7 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DaiyouseiHouse/Normal/Start7");
		/// <summary>
		/// Korean:
		/// 보물찾기 : 덱의 맨 위에 놓을 스킬을 선택하세요.
		/// English:
		/// 海底探査:デッキの一番上に置くスキルを選択する
		/// Japanese:
		/// 海底探査:デッキの一番上に置くスキルを選択する
		/// Chinese:
		/// 探底：请选择置于牌库顶的技能。
		/// Chinese-TW:
		/// 探底：可以將 1 個技能置於牌庫頂。
		/// </summary>
        public static string BattleDiaDredgeDes => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes");
		/// <summary>
		/// Korean:
		/// English:
		/// The blizzard howls, winter stagnates forever. This is——
		/// Japanese:
		/// 風雪が唸り、冬が永遠に停滞する。 これは——
		/// Chinese:
		/// 风雪呼啸，冬天永滞。这就是——
		/// Chinese-TW:
		/// 風雪呼嘯，冬天永滯。這就是——
		/// </summary>
        public static string BattleDiaLettyWhiterockNormalChange1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Normal/Change1");
		/// <summary>
		/// Korean:
		/// English:
		/// The Eternal Winter Incident!
		/// Japanese:
		/// 永遠の冬の異変！
		/// Chinese:
		/// 永 冬 异 变！
		/// Chinese-TW:
		/// 永 冬 異 變！
		/// </summary>
        public static string BattleDiaLettyWhiterockNormalChange2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Normal/Change2");
		/// <summary>
		/// Korean:
		/// English:
		/// Are you the ones trying to ruin this heavy snow!
		/// Japanese:
		/// あなた達はこの大雪を台無しにしたいの？
		/// Chinese:
		/// 想要破坏这场大雪的就是你们吗！
		/// Chinese-TW:
		/// 想要破壞這場大雪的就是你們嗎！
		/// </summary>
        public static string BattleDiaLettyWhiterockNormalStart1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Normal/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// M-Master? Why are you in a place like this...
		/// Japanese:
		/// し、師匠？なんでこんなところに…
		/// Chinese:
		/// 师，师傅？你为什么会在这种地方……
		/// Chinese-TW:
		/// 師、師傅？你為什麼會在這種地方……
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start1");
		/// <summary>
		/// Korean:
		/// English:
		/// Huh? Since when did Cirno-chan become Letty's disciple?
		/// Japanese:
		/// ねえ？チルノちゃんはいつからレティお姉ちゃんの弟子になったの？
		/// Chinese:
		/// 欸？琪露诺酱什么时候拜蕾蒂小姐为师了？
		/// Chinese-TW:
		/// 欸？琪露諾醬什麼時候拜蕾蒂小姐為師了？
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start2");
		/// <summary>
		/// Korean:
		/// English:
		/// This never-ending snow, this silver-veiled garden... it's so hard to leave.......
		/// Japanese:
		/// この永遠に続く雪、この銀幕の園を離れるのは、とても辛いわ……。
		/// Chinese:
		/// 这场永不停歇的雪，这片银装素裹的公园，真是不舍啊……
		/// Chinese-TW:
		/// 這場永不停歇的雪，這片銀裝素裹的公園，真是不捨啊……
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start3");
		/// <summary>
		/// Korean:
		/// English:
		/// It's a pity there's not much time left.
		/// Japanese:
		/// 時間があまり残っていないのが残念ね。
		/// Chinese:
		/// 可惜已经没多少时间了呢。
		/// Chinese-TW:
		/// 可惜已經沒多少時間了呢。
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart4 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start4");
		/// <summary>
		/// Korean:
		/// English:
		/// M-Master?
		/// Japanese:
		/// し、師匠？
		/// Chinese:
		/// 师，师傅？
		/// Chinese-TW:
		/// 師、師傅？
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart5 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start5");
		/// <summary>
		/// Korean:
		/// English:
		/// Sorry, this is the last lesson I can teach you.
		/// Japanese:
		/// ごめんなさい、これがあなたに教えられる最後のレッスンよ。
		/// Chinese:
		/// 抱歉，这是我能教你们的最后一课。
		/// Chinese-TW:
		/// 抱歉，這是我能教你們的最後一課。
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart6 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start6");
		/// <summary>
		/// Korean:
		/// English:
		/// Try to stop me with all your might!
		/// Japanese:
		/// 全力で私を止めてみなさい！
		/// Chinese:
		/// 拼劲全力，来试着阻止我吧！
		/// Chinese-TW:
		/// 拼盡全力，來試著阻止我吧！
		/// </summary>
        public static string BattleDiaLettyWhiterockSpecialStart7 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/LettyWhiterock/Special/Start7");
		/// <summary>
		/// Korean:
		/// 회수 : 덱 맨 밑으로 배치 할 스킬을 선택하세요.
		/// English:
		/// 回収:デッキの一番下に置くス킬を選択する
		/// Japanese:
		/// 回収:デッキの一番下に置くスキルを選択する
		/// Chinese:
		/// 回收：请选择置于牌库底的技能。
		/// Chinese-TW:
		/// 回收：請選擇置於牌库底的技能。
		/// </summary>
        public static string BattleDiaSunkedSkillDes => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes");
		/// <summary>
		/// Korean:
		/// 턴 시작 시, 카드를 뽑기전<color=#6A5ACD>보물찾기</color>를 시전합니다. <color=#6A5ACD>지하 탐험</color>을 시전 할 때 마다"<color=#1E90FF>용기</color>”버프를 1중첩 자신에게 부여합니다.
		/// English:
		/// At the start of the turn, before drawing cards, perform <color=#6A5ACD>Dredge</color> once. 
		/// Each time <color=#6A5ACD>Dredge</color> is performed, grant yourself 1 stack of "<color=#1E90FF>Courage</color>".
		/// Japanese:
		/// 毎ターン、スキルを引く前に<color=#6A5ACD>海底探査</color>を1度発動する。<color=#6A5ACD>海底探査</color>を発動するたび、自身に<color=#1E90FF>勇気</color>を1ストック与える。
		/// Chinese:
		/// 每回合抽牌前，进行一次<color=#6A5ACD>探底</color>。每次<color=#6A5ACD>探底</color>时，给予自身1层“<color=#1E90FF>勇气</color>”增益。
		/// Chinese-TW:
		/// 每回合抽牌前，<color=#6A5ACD>探底</color> 1 次。
		/// 每次<color=#6A5ACD>探底</color>時，獲得 1 層“<color=#1E90FF>勇气</color>”增益。
		/// </summary>
        public static string CharacterCirno_Explorer_PassiveDes => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveDes");
		/// <summary>
		/// Korean:
		/// 응집된 용기의 힘
		/// English:
		/// The Power of Converging Courage
		/// Japanese:
		/// 集結する勇気
		/// Chinese:
		/// 凝聚的勇气之力
		/// Chinese-TW:
		/// 凝聚的勇氣之力
		/// </summary>
        public static string CharacterCirno_Explorer_PassiveName => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
		/// <summary>
		/// Korean:
		/// 패시브 '호수 위의 빙정' 이 '응집된 용기의 힘'으로 변경됩니다.
		/// English:
		/// Passive 'Ice Fairy of the Lake' is replaced by 'The Power of Converging Courage'.
		/// Japanese:
		/// パッシブ能力の「湖上の氷精」が「集結する勇気」に置き換えられる。
		/// Chinese:
		/// 替换被动“湖上的冰精”为“凝聚的勇气之力”。
		/// Chinese-TW:
		/// 替換被動「湖上的冰精」為「凝聚的勇氣之力」。
		/// </summary>
        public static string CharacterCirno_Explorer_SkinChange1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange1");
		/// <summary>
		/// Korean:
		/// 희귀스킬 "빙왕「프로스트 킹(Frost King)」"이 "「끝없는 탐험」"으로 변경됩니다.
		/// English:
		/// Rare Skill ""Ice King ""Frost King"""" is replaced by """"Perpetual Exploration""""."
		/// Japanese:
		/// レアスキル「氷王-フロストキング」が「探符-らすとりさーち」に置き換えられる。
		/// Chinese:
		/// 替换稀有技能“冰王「Frost King」”为“探符「不懈探索」”。
		/// Chinese-TW:
		/// 替換稀有技能「冰王「Frost King」」為「探符「不懈探索」」。
		/// </summary>
        public static string CharacterCirno_Explorer_SkinChange2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange2");
		/// <summary>
		/// Korean:
		/// 일반스킬 "요부「요정의  장난!」"이 "탐부「탐측분석」"으로 변경됩니다.
		/// English:
		/// Normal Skill ""Youma Sign ""Fairy's Prank!"""" is replaced by """"Probe Sign ""Probing Analysis""""."
		/// Japanese:
		/// 専用スキル「氷符-アイシクルフォール」が「探符-だうじんぐとあならいず」に置き換えられる。
		/// Chinese:
		/// 替换普通技能“妖符「妖精的恶作剧！」”为“探符「探测分析」”。
		/// Chinese-TW:
		/// 替換普通技能「妖符「妖精的惡作劇！」」為「探符「探测分析」」。
		/// </summary>
        public static string CharacterCirno_Explorer_SkinChange3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange3");
		/// <summary>
		/// Korean:
		/// 으응..아냐…！
		/// English:
		/// Ugh.. No…!
		/// Japanese:
		/// うそー......！
		/// Chinese:
		/// 不是吧……！
		/// Chinese-TW:
		/// 不是吧……！
		/// </summary>
        public static string CharacterCirno_Text_Battle_AllyND_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_AllyND_0");
		/// <summary>
		/// Korean:
		/// 하하, 잡았다~
		/// English:
		/// Haha, gotcha~
		/// Japanese:
		/// ふふーん、使っちゃうよ！
		/// Chinese:
		/// 呵呵，抓住你了~
		/// Chinese-TW:
		/// 呵呵，抓住你了～
		/// </summary>
        public static string CharacterCirno_Text_Battle_Cri_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Cri_0");
		/// <summary>
		/// Korean:
		/// 그럼 이건 어때！
		/// English:
		/// Then how about this!
		/// Japanese:
		/// この一撃ならどうだ！
		/// Chinese:
		/// 这一击又如何呢！
		/// Chinese-TW:
		/// 這一擊又如何呢！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Cri_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Cri_1");
		/// <summary>
		/// Korean:
		/// 얼리지도 못하는 주제에
		/// 잘난 척하지 말라고!
		/// English:
		/// Don't act all high and mighty when you can't even freeze me!
		/// Japanese:
		/// これでも食らえ！
		/// Chinese:
		/// 吃我这一招吧！
		/// Chinese-TW:
		/// 吃我這一招吧！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Cri_2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Cri_2");
		/// <summary>
		/// Korean:
		/// 나는 지지않아！최강인걸！
		/// English:
		/// I won't lose! I'm the strongest!
		/// Japanese:
		/// あたいは負けないぞ！
		/// Chinese:
		/// 我可不会认输的哦！
		/// Chinese-TW:
		/// 我可不會認輸的哦！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Healed_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Healed_0");
		/// <summary>
		/// Korean:
		/// 나 지금 진지해！
		/// English:
		/// I'm serious now!
		/// Japanese:
		/// 本気で行くよ！
		/// Chinese:
		/// 我要认真起来了！
		/// Chinese-TW:
		/// 我要認真起來了！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Healed_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Healed_1");
		/// <summary>
		/// Korean:
		/// 무엇을 얼려볼까나~
		/// English:
		/// What should I freeze~
		/// Japanese:
		/// 何を凍らせればいいの。
		/// Chinese:
		/// 要把什么东西冻上好呢~
		/// Chinese-TW:
		/// 要把什麼東西凍上好呢～
		/// </summary>
        public static string CharacterCirno_Text_Battle_Idle_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Idle_0");
		/// <summary>
		/// Korean:
		/// 당연한거야~
		/// English:
		/// Only natural~
		/// Japanese:
		/// 当然の結果！
		/// Chinese:
		/// 理所应当~
		/// Chinese-TW:
		/// 理所應當～
		/// </summary>
        public static string CharacterCirno_Text_Battle_Kill_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Kill_0");
		/// <summary>
		/// Korean:
		/// 약하네~
		/// 준비운동의 준비도 안 돼!
		/// English:
		/// Too weak~ Not even a warm-up!
		/// Japanese:
		/// 楽勝楽勝。
		/// Chinese:
		/// 轻轻松松~
		/// Chinese-TW:
		/// 輕輕鬆鬆～
		/// </summary>
        public static string CharacterCirno_Text_Battle_Kill_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Kill_1");
		/// <summary>
		/// Korean:
		/// 아파..,
		/// English:
		/// Ouch..
		/// Japanese:
		/// いててててて......。
		/// Chinese:
		/// 疼疼疼……
		/// Chinese-TW:
		/// 疼疼疼……
		/// </summary>
        public static string CharacterCirno_Text_Battle_ND_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_ND_0");
		/// <summary>
		/// Korean:
		/// 녹아버릴 것 같아...
		/// English:
		/// I think I'm melting...
		/// Japanese:
		/// 溶けちゃいそう......。
		/// Chinese:
		/// 要融化了……
		/// Chinese-TW:
		/// 要融化了……
		/// </summary>
        public static string CharacterCirno_Text_Battle_ND_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_ND_1");
		/// <summary>
		/// Korean:
		/// 환상향 요정의 힘 맛보라구！
		/// English:
		/// Taste the power of a Gensokyo fairy!
		/// Japanese:
		/// 幻想郷の妖精の力、見せてやるんだから！
		/// Chinese:
		/// 见识一下幻想乡妖精的力量吧！
		/// Chinese-TW:
		/// 見識一下幻想鄉妖精的力量吧！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Start_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Start_0");
		/// <summary>
		/// Korean:
		/// 이기는건 나야！
		/// English:
		/// I'm the one who'll win!
		/// Japanese:
		/// 最後に勝つのはあたい！
		/// Chinese:
		/// 最后会胜出的，是我！
		/// Chinese-TW:
		/// 最後會勝出的，是我！
		/// </summary>
        public static string CharacterCirno_Text_Battle_Start_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Battle_Start_1");
		/// <summary>
		/// Korean:
		/// 이거, 얼려버려도 될까나~
		/// English:
		/// I wonder if I can freeze this~
		/// Japanese:
		/// これ凍らせてもいい？
		/// Chinese:
		/// 我能把这个东西冻上吗~
		/// Chinese-TW:
		/// 我能把這個東西凍住嗎～
		/// </summary>
        public static string CharacterCirno_Text_Field_GetItem_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Field_GetItem_0");
		/// <summary>
		/// Korean:
		/// 빙수, 같이 먹을래？
		/// English:
		/// Shaved ice, want to eat together?
		/// Japanese:
		/// かき氷、一緒に食べる？
		/// Chinese:
		/// 刨冰，一起吃吗？
		/// Chinese-TW:
		/// 刨冰，一起吃嗎？
		/// </summary>
        public static string CharacterCirno_Text_Field_Idle_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Field_Idle_0");
		/// <summary>
		/// Korean:
		/// 헤헤, 군고구마 맛있어~
		/// English:
		/// Hehe, roasted sweet potatoes are delicious~
		/// Japanese:
		/// えへへ、焼き芋っておいしいよねー。
		/// Chinese:
		/// 嘿嘿嘿，烤红薯真好吃啊~
		/// Chinese-TW:
		/// 嘿嘿嘿，烤红薯真好吃啊～
		/// </summary>
        public static string CharacterCirno_Text_Field_Potion_P_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_Field_Potion_P_0");
		/// <summary>
		/// Korean:
		/// 이 몸, 최강！
		/// English:
		/// I'm the strongest!
		/// Japanese:
		/// あたい最強！
		/// Chinese:
		/// 我是最强的！
		/// Chinese-TW:
		/// 我是最強的！
		/// </summary>
        public static string CharacterCirno_Text_PharosLeader_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_PharosLeader_0");
		/// <summary>
		/// Korean:
		/// 감기 걸리지 마！
		/// English:
		/// Don't catch a cold!
		/// Japanese:
		/// 風邪なんてひくなよ！
		/// Chinese:
		/// 可不要感冒了哦！
		/// Chinese-TW:
		/// 可不要感冒了哦！
		/// </summary>
        public static string CharacterCirno_Text_PharosLeader_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_PharosLeader_1");
		/// <summary>
		/// Korean:
		/// 나는 최강이네 !
		/// English:
		/// This is my power!
		/// Japanese:
		/// これがあたいの力！
		/// Chinese:
		/// 这就是我的力量！
		/// Chinese-TW:
		/// 這就是我的力量！
		/// </summary>
        public static string CharacterCirno_Text_PharosLeader_2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Cirno_Text_PharosLeader_2");
		/// <summary>
		/// Korean:
		/// 적이 아군을 대상으로 삼을 때마다 해당 아군에게 “<color=#00FF7F>다이쨩의지원</color>”이 있으면 1중첩을 소모하고 <b>적이 행동을 취하기 전에 공격</b>하여 (39% + 자신의"<color=#00FA9A>희망</color>" 중첩 * 공격력 10%)의 피해량으로 반격하고, 자신에게 "<color=#00FA9A>희망</color>" 을 1중첩 부여합니다.
		/// English:
		/// Whenever an enemy targets an ally, if that ally has "<color=#00FF7F>Daiyousei's Support</color>", consume 1 stack and <b>attack before the enemy acts</b>, countering for (39% + 10% of ATK per stack of self's "<color=#00FA9A>Hope</color>") damage, and grant self 1 stack of "<color=#00FA9A>Hope</color>".
		/// Japanese:
		/// 敵が味方を対象とするたび、その味方が<color=#00FF7F>大妖精の加護</color>を持つ場合、1ストック消費してそれに<b>先制</b>して（39%+自身が持つ<color=#00FA9A>希望</color>のストック数*攻撃力の10%）のダメージで反撃を行い、自身に<color=#00FA9A>希望</color>を1ストック与える。
		/// Chinese:
		/// 每当敌人瞄准友军时，如果其有“<color=#00FF7F>大酱的照料</color>”，消耗1层并<b>抢先在敌人行动前</b>攻击，对其进行（39%+自身“<color=#00FA9A>希望</color>”层数*10%攻击力）点伤害的反击，并给予自己1层“<color=#00FA9A>希望</color>”增益。
		/// Chinese-TW:
		/// 每當敵人瞄準友軍時，若該友軍有“<color=#00FF7F>大醬的照料</color>”，則減少 1 層，並使大妖精<b>搶先在敵人行動前</b>反擊：，造成（攻擊力的（39%+10%*自身“<color=#00FA9A>希望</color>”層數））點傷害，並獲得 1 層“<color=#00FA9A>希望</color>”增益。
		/// </summary>
        public static string CharacterDaiyousei_Hope_PassiveDes => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveDes");
		/// <summary>
		/// Korean:
		/// 퍼져나가는 희망의 힘
		/// English:
		/// The Power of Overflowing Hope
		/// Japanese:
		/// 溢れ出る希望
		/// Chinese:
		/// 爆发的希望之力
		/// Chinese-TW:
		/// 爆發的希望之力
		/// </summary>
        public static string CharacterDaiyousei_Hope_PassiveName => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
		/// <summary>
		/// Korean:
		/// 패시브 '자연의요정'이 '퍼져나가는 희망의 힘'으로 변경됩니다.
		/// English:
		/// Passive 'Nature Fairy' is replaced by 'The Power of Overflowing Hope'.
		/// Japanese:
		/// パッシブ能力の「自然の妖精」が「溢れ出る希望」に置き換えられる。
		/// Chinese:
		/// 替换被动“自然的妖精”为“爆发的希望之力”。
		/// Chinese-TW:
		/// 替換被動「自然的妖精」為「爆發的希望之力」。
		/// </summary>
        public static string CharacterDaiyousei_Hope_SkinChange1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange1");
		/// <summary>
		/// Korean:
		/// 희귀스킬 "무명「무명의요정공주」"가 "희망황「희망향」"으로 변경됩니다.
		/// English:
		/// Rare Skill "Nameless 「Nameless Fairy Princess」" is replaced by "Hope Emperor 「Hope Land」".
		/// Japanese:
		/// 専用スキル「無名-名も無き妖精の王女」が「希望皇-希望郷」に置き換えられる。
		/// Chinese:
		/// 替换稀有技能“无名「无名的妖精公主」”为“希望皇「希望乡」。
		/// Chinese-TW:
		/// 替換稀有技能「無名「無名的妖精公主」」為「希望皇「希望鄉」」。
		/// </summary>
        public static string CharacterDaiyousei_Hope_SkinChange2 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange2");
		/// <summary>
		/// Korean:
		/// 일반스킬 "치유「온화한 요정의 마음」"이 "희망「불타는 희망의 힘」"으로 변경됩니다.
		/// English:
		/// Normal Skill "Healing 「Gentle Fairy's Heart」" is replaced by "Hope 「Burning Power of Hope」".
		/// Japanese:
		/// 専用スキル「治癒-優しき妖精の心」が「希望-燃える希望の力」に置き換えられる。
		/// Chinese:
		/// 替换普通技能“治愈「温婉的妖精之心」”为“希望「灼热的希望之力」”。
		/// Chinese-TW:
		/// 替換普通技能「治癒「溫婉的妖精之心」」為「希望「灼熱的希望之力」」。
		/// </summary>
        public static string CharacterDaiyousei_Hope_SkinChange3 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange3");
		/// <summary>
		/// Korean:
		/// 이건 어떠신가요！
		/// English:
		/// How about this!
		/// Japanese:
		/// これはどうですか！
		/// Chinese:
		/// 这样如何！
		/// Chinese-TW:
		/// 這樣如何！
		/// </summary>
        public static string CharacterDaiyousei_Text_Battle_Cri_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Battle_Cri_0");
		/// <summary>
		/// Korean:
		/// 음.. 적이 있는거 같아요！
		/// English:
		/// Hm.. I think there are still enemies!
		/// Japanese:
		/// えーと、まだまだいるみたいですね！
		/// Chinese:
		/// 嗯……好像还有敌人啊！
		/// Chinese-TW:
		/// 嗯……好像還有敵人啊！
		/// </summary>
        public static string CharacterDaiyousei_Text_Battle_Idle_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Battle_Idle_0");
		/// <summary>
		/// Korean:
		/// 도망가지 못하게 할게요！
		/// English:
		/// I won't let you escape!
		/// Japanese:
		/// 逃がしませんよ！
		/// Chinese:
		/// 不会让你逃走的哦！
		/// Chinese-TW:
		/// 不會讓你逃走的哦！
		/// </summary>
        public static string CharacterDaiyousei_Text_Battle_Kill_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Battle_Kill_0");
		/// <summary>
		/// Korean:
		/// 여러분，죄송합니다....조금만..쉴..게요。
		/// English:
		/// Everyone, I'm sorry...... Let me rest for a bit...
		/// Japanese:
		/// みんな、ごめんなさい…一回休みです。
		/// Chinese:
		/// 大家，对不起......让我先休息一会。
		/// Chinese-TW:
		/// 大家，對不起......讓我先休息一會。
		/// </summary>
        public static string CharacterDaiyousei_Text_Battle_ND_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Battle_ND_0");
		/// <summary>
		/// Korean:
		/// 우와앗，길을 막으면 안되요!!  비켜주세요！
		/// English:
		/// Whoa, don't block the way!! Please move aside!
		/// Japanese:
		/// わー、邪魔しないで。どいてください！
		/// Chinese:
		/// 哇哇，别挡路~。快让开！
		/// Chinese-TW:
		/// 哇哇，别擋路～快讓開！
		/// </summary>
        public static string CharacterDaiyousei_Text_Battle_Start_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Battle_Start_0");
		/// <summary>
		/// Korean:
		/// 이것이 바로 자연의 은혜라는걸까요？
		/// English:
		/// Is this what they call nature's bounty?
		/// Japanese:
		/// これは自然の恵みでしょうか？
		/// Chinese:
		/// 这就是所谓的自然的恩惠吗？
		/// Chinese-TW:
		/// 這就是所謂的自然的恩惠嗎？
		/// </summary>
        public static string CharacterDaiyousei_Text_Field_GetItem_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Field_GetItem_0");
		/// <summary>
		/// Korean:
		/// 이렇게 여유로운 시간을 보낼 수 있다니.. 행복한 하루네요。
		/// English:
		/// Spending time leisurely like this is quite enjoyable.
		/// Japanese:
		/// こうしてのんびり過ごす楽しいですよ。
		/// Chinese:
		/// 像这样悠闲度日也是挺愉快的。
		/// Chinese-TW:
		/// 像這樣悠閒度日也是挺愉快的。
		/// </summary>
        public static string CharacterDaiyousei_Text_Field_Idle_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Field_Idle_0");
		/// <summary>
		/// Korean:
		/// 후우......뭔가 달콤한게 먹고 싶네요~
		/// English:
		/// Phew...... I want to eat something sweet~
		/// Japanese:
		/// ふぅ、何か甘いものが食べたいなあ。
		/// Chinese:
		/// 呼......好想吃什么甜的东西啊~
		/// Chinese-TW:
		/// 呼......好想吃什麼甜的東西啊～
		/// </summary>
        public static string CharacterDaiyousei_Text_Field_Potion_P_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_Field_Potion_P_0");
		/// <summary>
		/// Korean:
		/// 뭔가 힘이 솟는 것 같아요！
		/// English:
		/// I feel power welling up!
		/// Japanese:
		/// なんだか力が湧いてくる！
		/// Chinese:
		/// 总感觉有力量涌出来了！
		/// Chinese-TW:
		/// 總感覺有力量湧出來了！
		/// </summary>
        public static string CharacterDaiyousei_Text_PharosLeader_0 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_PharosLeader_0");
		/// <summary>
		/// Korean:
		/// 흑..흐윽，제가 부족해서.. 여러분의 짐이 되어버렸어요......죄송해요..죄송해요..
		/// English:
		/// Sniff.. Sob, because I'm lacking.. I've become a burden to everyone...... I'm sorry.. I'm sorry..
		/// Japanese:
		/// 足を引っ張ってしまったでしょうか......。ごめんなさい。
		/// Chinese:
		/// 呜呜，我是不是拖后腿了......对不起。
		/// Chinese-TW:
		/// 嗚嗚……我是不是拖後腿了？對不起……
		/// </summary>
        public static string CharacterDaiyousei_Text_PharosLeader_1 => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Daiyousei_Text_PharosLeader_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Use Cirno and Daiyousei to meet the special victory condition in the battle against Letty White Rock.
		/// Japanese:
		/// チルノと大妖精を使用して、レティ・ホワイトロック戦で特殊勝利条件を満たす。
		/// Chinese:
		/// 使用琪露诺与大妖精，和蕾蒂战斗中达成特殊条件后解锁。
		/// Chinese-TW:
		/// 使用琪露諾與大妖精，在與蕾蒂的戰鬥中達成特殊條件以解鎖。
		/// </summary>
        public static string CharacterSkin_Unlock => ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("Character/Skin_Unlock");

    }
}