using ChronoArkMod;
namespace Koakuma
{
    public static class ModItemKeys
    {
        public static string BattleMaps_BattleMap_Koakuma = "BattleMap_Koakuma";
		/// <summary>
		/// 魔力聚焦
		/// 每当敌人瞄准友军时，如果该友军拥有体力极限，<color=#ED8B9A>魔力2</color>：<b>抢先在敌人行动前进行治疗</b>，恢复被指向的友军&a（60%治疗力）点体力值。
		/// </summary>
        public static string Buff_B_Koakuma_4 = "B_Koakuma_4";
		/// <summary>
		/// 绯红的月夜
		/// 施加减益时，有&a%（&user治疗力的2倍）的概率额外施加1层。
		/// </summary>
        public static string Buff_B_Koakuma_4_0 = "B_Koakuma_4_0";
		/// <summary>
		/// 小恶魔的支援
		/// 生成该角色的技能到手牌中时，解除1层该增益并给予那个技能随机强化。
		/// </summary>
        public static string Buff_B_Koakuma_5 = "B_Koakuma_5";
		/// <summary>
		/// 眩目疼痛
		/// </summary>
        public static string Buff_B_Koakuma_7 = "B_Koakuma_7";
		/// <summary>
		/// 另一个世界的魔盒
		/// 从以下效果中随机生效&a个效果，每回合开始时重新随机：&b
		/// 自身每损失25%的生命值，额外生效1个随机效果。
		/// </summary>
        public static string Buff_B_Koakuma_Boss_0 = "B_Koakuma_Boss_0";
		/// <summary>
		/// 以书护体
		/// 在&a个倒计时内，自身受到的所有伤害变为0并恢复相当于伤害量的生命值。
		/// </summary>
        public static string Buff_B_Koakuma_Boss_0_Heal = "B_Koakuma_Boss_0_Heal";
		/// <summary>
		/// 另一个世界的魔盒
		/// </summary>
        public static string Buff_B_Koakuma_Boss_0_Lucy = "B_Koakuma_Boss_0_Lucy";
		/// <summary>
		/// 重伤
		/// 受到治疗后减少1层。
		/// </summary>
        public static string Buff_B_Koakuma_Boss_4 = "B_Koakuma_Boss_4";
		/// <summary>
		/// 恶魔的代偿
		/// 造成伤害后，对&a以伤害量的15%进行治疗。
		/// 回合结束时解除。
		/// </summary>
        public static string Buff_B_Koakuma_Boss_7 = "B_Koakuma_Boss_7";
		/// <summary>
		/// 标记
		/// 代表着buff拥有者已经被魔导「岩融转化魔动炸裂」击中过了
		/// </summary>
        public static string Buff_B_Koakuma_Boss_8 = "B_Koakuma_Boss_8";
		/// <summary>
		/// 逼近的威胁
		/// 准备计算溢出奶量
		/// </summary>
        public static string Buff_B_Koakuma_Boss_9 = "B_Koakuma_Boss_9";
		/// <summary>
		/// 幻想图书馆
		/// </summary>
        public static string Buff_B_Koakuma_Boss_Library = "B_Koakuma_Boss_Library";
		/// <summary>
		/// 迅捷剑技
		/// 每抽取8个技能，追加释放1次倒计时为1的「谜之魔法书」行动。
		/// 自身每有1次行动，受到的伤害降低15%。
		/// <Hard>血量降至49%后，立刻触发1次“另一个世界的魔盒”的重新抽取。
		/// 随后在2个倒计时内，自身受到的所有伤害变为0，并恢复相当于伤害量的生命值。
		/// 最多可以触发（存活的亡灵之书的数量+1）的次数，当前已触发&a次。</Hard>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P = "B_Koakuma_Boss_P";
		/// <summary>
		/// 翡翠的排挤原理
		/// <color=#919191>发着黯淡绿光的翡翠石。
		/// <i>自泯于悲剧，又怎见得希望。</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_0 = "B_Koakuma_Boss_P_0";
		/// <summary>
		/// 红宝石的天作之合
		/// 受到下一次伤害后，恢复相当于伤害量2倍的生命值，然后解除该增益。
		/// <color=#919191>发着虚假红光的红宝石。
		/// <i>即使是虚假的宝石，也能给人们带来属于自己的价值。</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_1 = "B_Koakuma_Boss_P_1";
		/// <summary>
		/// 蓝宝石的存在证明
		/// 造成的治疗效果增加20%。
		/// <color=#919191>发着微弱蓝光的蓝宝石。
		/// <i>即使被所有人所忽视，蓝宝石依旧散发着自己的光芒。</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_2 = "B_Koakuma_Boss_P_2";
		/// <summary>
		/// 紫水晶的怪异传说
		/// 闪避下1次攻击。
		/// 触发后解除。
		/// <color=#919191>发着幽幽紫光的紫水晶。
		/// <i>我本可以忍受黑暗，如果我不曾见过光明。</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_3 = "B_Koakuma_Boss_P_3";
		/// <summary>
		/// 磷灰石的怠惰现象
		/// 抽取技能时，如果该增益的层数等于3层，则丢弃抽取的技能并解除此增益（视为通过交换丢弃）。
		/// <color=#919191>发着怠惰绿光的磷灰石。
		/// <i>你所经历的平平无奇的日常，可能是别人梦寐以求的每一天。</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_4 = "B_Koakuma_Boss_P_4";
		/// <summary>
		/// 芙蓉石的长年隔绝
		/// 受到攻击后，治疗自身&a（&b%攻击力）点生命值。
		/// 攻击命中目标时，向目标施加该增益。
		/// 调查员身上的该增益只提供三分之一的属性与治疗，同时额外拥有&c点（该增益持有者的50%攻击力）每回合伤害。
		/// <color=#919191>发着猩红光芒的芙蓉石。
		/// <i>你的血……好香啊……</i></color>
		/// </summary>
        public static string Buff_B_Koakuma_Boss_P_5 = "B_Koakuma_Boss_P_5";
        public static string Buff_B_Koakuma_Boss_Speak = "B_Koakuma_Boss_Speak";
		/// <summary>
		/// 亡灵之书
		/// 下一个使用的技能伤害量、恢复量增加30%。
		/// </summary>
        public static string Buff_B_Koakuma_GhostBook = "B_Koakuma_GhostBook";
		/// <summary>
		/// 亡灵之书
		/// </summary>
        public static string Buff_B_Koakuma_GhostBook_Ally_P = "B_Koakuma_GhostBook_Ally_P";
		/// <summary>
		/// 亡灵之书
		/// 每回合开始时，从以下效果中随机抽取1个生效：&a
		/// 每次行动后，使小恶魔剑士的随机1种属性增加6%。
		/// </summary>
        public static string Buff_B_Koakuma_GhostBook_P = "B_Koakuma_GhostBook_P";
		/// <summary>
		/// 谦卑
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_0 = "B_Koakuma_Knight_0_0";
		/// <summary>
		/// 诚实
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_1 = "B_Koakuma_Knight_0_1";
		/// <summary>
		/// 怜悯
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_2 = "B_Koakuma_Knight_0_2";
		/// <summary>
		/// 英勇
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_3 = "B_Koakuma_Knight_0_3";
		/// <summary>
		/// 公正
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_4 = "B_Koakuma_Knight_0_4";
		/// <summary>
		/// 牺牲
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_5 = "B_Koakuma_Knight_0_5";
		/// <summary>
		/// 灵魂
		/// 自身获得的减益效果的持续时间减少 1 回合。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_6 = "B_Koakuma_Knight_0_6";
		/// <summary>
		/// 荣誉
		/// 自身获得的增益效果的持续时间延长 1 回合。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_0_7 = "B_Koakuma_Knight_0_7";
		/// <summary>
		/// 原初之希望
		/// 使用固定能力时，解除此增益并恢复1点费用。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_1 = "B_Koakuma_Knight_1";
		/// <summary>
		/// <color=#87CEFA>协奏</color>
		/// 部分技能会消耗<color=#87CEFA>[协奏]</color>增益触发额外效果。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P = "B_Koakuma_Knight_P";
		/// <summary>
		/// 交响共振
		/// 友军身上的该减益会在回合结束时解除。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P_Music_3 = "B_Koakuma_Knight_P_Music_3";
		/// <summary>
		/// 魔元充盈
		/// 自身释放<color=#FF4500>剑技技能</color>时，消耗 1 层该增益并使其造成的伤害提升100%并获得 2 点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P_Sword_4 = "B_Koakuma_Knight_P_Sword_4";
		/// <summary>
		/// 移转
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P_Sword_4_0 = "B_Koakuma_Knight_P_Sword_4_0";
		/// <summary>
		/// 短兵相接
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P_Sword_5 = "B_Koakuma_Knight_P_Sword_5";
		/// <summary>
		/// <color=#ED8B9A>魔力</color>
		/// 部分技能会消耗<color=#ED8B9A>魔力</color>触发额外效果。
		/// 当前<color=#ED8B9A>魔力</color>：&a。
		/// </summary>
        public static string Buff_B_Koakuma_P = "B_Koakuma_P";
		/// <summary>
		/// 翡翠的加护
		/// </summary>
        public static string Buff_B_Koakuma_P_0_0 = "B_Koakuma_P_0_0";
		/// <summary>
		/// 翡翠的排挤原理
		/// 每当使用手中自己的技能时受到&a点（4%最大体力值）痛苦伤害。
		/// </summary>
        public static string Buff_B_Koakuma_P_0_1 = "B_Koakuma_P_0_1";
		/// <summary>
		/// 缟玛瑙的加护
		/// </summary>
        public static string Buff_B_Koakuma_P_11_0 = "B_Koakuma_P_11_0";
		/// <summary>
		/// 缟玛瑙的不在证明
		/// 每次该减益被解除时，对自身再次施加该减益，并使该减益的所有数值增大3%。
		/// </summary>
        public static string Buff_B_Koakuma_P_11_1 = "B_Koakuma_P_11_1";
		/// <summary>
		/// 红宝石的天作之合
		/// 所有属性均变为拥有该增益的友军的对应属性最高值。
		/// </summary>
        public static string Buff_B_Koakuma_P_1_1 = "B_Koakuma_P_1_1";
		/// <summary>
		/// 蓝宝石的加护
		/// 造成的治疗效果增加20%。
		/// </summary>
        public static string Buff_B_Koakuma_P_2_0 = "B_Koakuma_P_2_0";
		/// <summary>
		/// 蓝宝石的存在证明
		/// 造成的治疗效果增加&a%。
		/// 对友军进行治疗后，强化该增益。
		/// &b
		/// <color=#919191>蓝宝石散发着&c光芒。</color>
		/// </summary>
        public static string Buff_B_Koakuma_P_2_1 = "B_Koakuma_P_2_1";
		/// <summary>
		/// 紫水晶的加护
		/// 闪避下一次攻击。
		/// 触发后解除。
		/// </summary>
        public static string Buff_B_Koakuma_P_3_0 = "B_Koakuma_P_3_0";
		/// <summary>
		/// 紫水晶的怪异传说
		/// 闪避所有攻击。
		/// 受到来自&a以外的伤害与治疗效果减半。
		/// </summary>
        public static string Buff_B_Koakuma_P_3_1 = "B_Koakuma_P_3_1";
		/// <summary>
		/// 幽灵虚弱
		/// 对&a以外的目标造成的伤害与治疗效果减半。
		/// 受到来自&a的&b次治疗后，解除该减益，并将自身学习的所有技能洗入抽牌库。
		/// </summary>
        public static string Buff_B_Koakuma_P_3_1_0 = "B_Koakuma_P_3_1_0";
		/// <summary>
		/// 磷灰石的怠惰现象
		/// 无法行动，受到伤害后解除。
		/// 解除时，优先抽取自身的2个技能，附带费用消耗减少1点。
		/// </summary>
        public static string Buff_B_Koakuma_P_4_1 = "B_Koakuma_P_4_1";
		/// <summary>
		/// 芙蓉石的加护
		/// 攻击时造成伤害的15%转化为体力值。
		/// </summary>
        public static string Buff_B_Koakuma_P_5_0 = "B_Koakuma_P_5_0";
		/// <summary>
		/// 芙蓉石的长年隔绝
		/// 攻击时造成伤害的&a%转化为体力值。
		/// 自身的所有技能可以在无法行动状态下使用。
		/// 攻击命中目标时，向目标施加该增益。
		/// 敌人身上的该增益只提供一半的属性与吸血，同时额外拥有&b点（该增益持有者的100%攻击力）每回合伤害。
		/// </summary>
        public static string Buff_B_Koakuma_P_5_1 = "B_Koakuma_P_5_1";
		/// <summary>
		/// 芙蓉石的终焉轮回
		/// 攻击时造成伤害的30%转化为体力值。
		/// 自身的所有技能可以在无法行动状态下使用。
		/// 每回合开始时，如果自身血量大于0，将自身的血量降低为0。
		/// </summary>
        public static string Buff_B_Koakuma_P_5_2 = "B_Koakuma_P_5_2";
		/// <summary>
		/// 黑珍珠的加护
		/// 重复释放自身下1个出手的技能。
		/// 触发后解除。
		/// </summary>
        public static string Buff_B_Koakuma_P_6_0 = "B_Koakuma_P_6_0";
		/// <summary>
		/// 黑珍珠的求爱信号
		/// 重复释放自身出手的技能。
		/// 每次重复释放时，有概率释放失败并解除该增益。
		/// 初始概率为0%，每次重复释放都会使这个概率增加14%。
		/// 当前概率：&a%。
		/// </summary>
        public static string Buff_B_Koakuma_P_6_1 = "B_Koakuma_P_6_1";
		/// <summary>
		/// 萤石的时空残影
		/// 回合结束后，获得1个额外回合。
		/// </summary>
        public static string Buff_B_Koakuma_P_7_1 = "B_Koakuma_P_7_1";
		/// <summary>
		/// 青金石的幻想图书馆
		/// 揭露所有进入手中的<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>的真名。
		/// </summary>
        public static string Buff_B_Koakuma_P_R_0 = "B_Koakuma_P_R_0";
		/// <summary>
		/// 无名的恶魔
		/// 每次<color=#46E178>阅读</color>后，如果选择放回牌库的技能附带放逐，改为将其释放。
		/// </summary>
        public static string Buff_B_Koakuma_R_0 = "B_Koakuma_R_0";
		/// <summary>
		/// 魔法狂欢！
		/// 友军使用固定能力时，<color=#ED8B9A>魔力2</color>：释放1次指向所有敌人，没有倒计时的魔法「杰克爆弹」。
		/// </summary>
        public static string Buff_B_Koakuma_R_2 = "B_Koakuma_R_2";
		/// <summary>
		/// 使魔契约
		/// 自身或魔女受到伤害时，获得1点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Buff_B_Koakuma_R_P_0_0 = "B_Koakuma_R_P_0_0";
		/// <summary>
		/// 魔女契约
		/// 获得可以解除的干扰减益时，如果使魔不处于无法行动状态，解除自身的干扰减益，并将其施加给使魔。
		/// 自身使用费用消耗为0的技能后，尝试消耗使魔2点<color=#ED8B9A>魔力</color>，恢复1点法力值。
		/// </summary>
        public static string Buff_B_Koakuma_R_P_0_1 = "B_Koakuma_R_P_0_1";
		/// <summary>
		/// 司书契约
		/// 如果在<color=#46E178>阅读</color>中，抽取了自身的技能，获得1点<color=#ED8B9A>魔力</color>。
		/// 如果在<color=#46E178>阅读</color>中，选择将自身的技能置入牌库底，获得1次等待次数。
		/// </summary>
        public static string Buff_B_Koakuma_R_P_1 = "B_Koakuma_R_P_1";
		/// <summary>
		/// 怨灵之书
		/// </summary>
        public static string Enemy_Enemy_Koakuma_GhostBook = "Enemy_Koakuma_GhostBook";
		/// <summary>
		/// 帕秋莉魔法少女
		/// </summary>
        public static string Enemy_Enemy_Koakuma_PatchouliGhost = "Enemy_Koakuma_PatchouliGhost";
		/// <summary>
		/// 亡灵之书
		/// 每回合开始时，<color=#ED8B9A>魔力1</color>：自身下一个使用的技能伤害量、恢复量增加30%。
		/// 战斗开始时获得3点<color=#ED8B9A>魔力</color>，敌人死亡时获得1点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Item_Equip_Equip_Koakuma_GhostBook = "Equip_Koakuma_GhostBook";
		/// <summary>
		/// 普通的魔法书
		/// 每回合结束时，<color=#ED8B9A>魔力1</color>：连锁治疗自身&a（75%治疗力）点体力值。战斗开始时获得2点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Item_Equip_Equip_Koakuma_MagicBook = "Equip_Koakuma_MagicBook";
		/// <summary>
		/// 七曜元素之书
		/// 战斗开始时获得7点<color=#ED8B9A>魔力</color>，每有7个技能进入放逐牌库，获得7点<color=#ED8B9A>魔力</color>。
		/// 回合结束时，<color=#ED8B9A>魔力7</color>：使该装备的属性增加7%。（战斗结束后恢复）
		/// </summary>
        public static string Item_Equip_Equip_Koakuma_SevenMagicBook = "Equip_Koakuma_SevenMagicBook";
		/// <summary>
		/// 小恶魔之剑
		/// 进行等待或使用自身的攻击技能后获得1点<color=#ED8B9A>魔力</color>。
		/// 抽取技能后，<color=#ED8B9A>魔力1</color>：向随机敌人释放倒计时为1的“迅捷剑技”（26%攻击力）。
		/// </summary>
        public static string Item_Equip_Equip_Koakuma_Sword = "Equip_Koakuma_Sword";
		/// <summary>
		/// 亡灵之书
		/// 下一个使用的技能伤害量、恢复量增加30%。
		/// </summary>
        public static string SkillExtended_Ex_Koakuma_GhostBook = "Ex_Koakuma_GhostBook";
		/// <summary>
		/// 磷灰石
		/// 每回合开始时，获得1次等待次数和交换次数。
		/// <color=#919191>不知道为什么，你的身上有一颗似曾相识的宝石……</color>
		/// </summary>
        public static string Item_Passive_Item_Koakuma_Apatite = "Item_Koakuma_Apatite";
		/// <summary>
		/// 普普通通的魔法书
		/// 使用后，获得遗物“磷灰石”。
		/// 下次战斗将会遭遇一场<size=30><b><color=red>极其艰难</size></b></color>的战斗。
		/// </summary>
        public static string Item_Consume_Item_Koakuma_Book = "Item_Koakuma_Book";
		/// <summary>
		/// 七曜精粹
		/// 使用时可在下列道具中选择一项获得：
		/// ·七曜元素之书
		/// ·磷灰石
		/// ·虚拟数据
		/// ·黄金技能书
		/// ·无限技能书*3
		/// <color=#919191>-在图书馆中随手拣的发光石头，拿在手上能感觉到魔力的流动。
		/// -未使用时可以保存至下一次调查。</color>
		/// </summary>
        public static string Item_Consume_Item_Koakuma_SevenMagicStone = "Item_Koakuma_SevenMagicStone";
		/// <summary>
		/// 小恶魔
		/// Passive:
		/// 每回合抽牌前，进行1次<color=#7A7AFF>魔法书收集</color>；每回合抽牌后，进行1次<color=#46E178>阅读</color>。
		/// 放逐牌库中的技能每被移除1张，获得1点<color=#ED8B9A>魔力</color>。
		/// 升到4级时，从小恶魔契约和司书契约中，选择并学习1条契约。
		/// <b><sprite name="Koakuma_MagicBook"><color=#7A7AFF>魔法书收集</color></b> - 从放逐牌库中随机展示7个技能，从中移除最多3个技能。展示移除数量的<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，从中选择1本<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>并将其洗入抽牌堆中。
		/// 如果没有技能可以移除或者没有选择移除技能，改为洗入1本「谜之魔法书」。
		/// <b><color=#46E178>阅读</color></b> - 按顺序展示抽牌堆顶的3个技能，可以选择其中1个技能，将其抽取到手中。
		/// 随后，如果选择了技能抽取，则将手中的1个技能置入抽牌堆底。
		/// </summary>
        public static string Character_Koakuma = "Koakuma";
		/// <summary>
		/// 小恶魔剑士
		/// </summary>
        public static string Enemy_Koakuma_Boss = "Koakuma_Boss";
		/// <summary>
		/// 亡灵之书
		/// Passive:
		/// </summary>
        public static string Character_Koakuma_GhostBook_Ally = "Koakuma_GhostBook_Ally";
		/// <summary>
		/// 小恶魔剑士
		/// Passive:
		/// 其他友军使用固定技能时，获得<color=#87CEFA>[协奏]</color>增益并以倒计时 2 释放“剑技「迅捷剑技」”。
		/// 战斗开始时，在己方场上召唤 1 个「亡灵之书」，升到 4 级后，额外召唤 1 个 「亡灵之书」。
		/// 「亡灵之书」会继承小恶魔剑士 66% 的最大体力值、攻击力与治疗力。场上最多只能存在“小恶魔剑士等级 + 1 ”的「亡灵之书」。
		/// 每有 1 个技能进入放逐牌库，获得 1 点<color=#ED8B9A>魔力</color>。
		/// 小恶魔剑士拥有特殊的技能学习机制。
		/// 小恶魔剑士升至 3 级时，可以从“<color=#90EE90>乐曲</color>”、“<color=#8A2BE2>魔符</color>”、“<color=#FF4500>剑技</color>”、“<color=#800080>魔导</color>”、“<color=#FFD700>仿魔</color>”中选择 1 种作为本次调查中的技能风格，并获得对应的特殊技能。
		/// 升至 5 级后，从剩下的风格中再选择 1 种。
		/// </summary>
        public static string Character_Koakuma_Knight = "Koakuma_Knight";
		/// <summary>
		/// <color=#87CEFA>协奏</color>
		/// 使用时，消耗自身的<color=#87CEFA>[协奏]</color>增益以触发后续中的额外效果。（没有<color=#87CEFA>协奏</color>增益时不生效）
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_Concerto = "Koakuma_Knight_Concerto";
		/// <summary>
		/// <color=#FF4500>仿魔技能</color>
		/// 此类技能擅长实现各种奇思妙想的效果，还会消耗<color=#87CEFA>[协奏]</color>增益进一步强化技能。
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_P_FakeMagic = "Koakuma_Knight_P_FakeMagic";
		/// <summary>
		/// <color=#8A2BE2>魔符技能</color>
		/// 此类技能擅长与「亡灵之书」协同作战，被放逐时还会产生额外的效果。
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_P_MagicCard = "Koakuma_Knight_P_MagicCard";
		/// <summary>
		/// <color=#8A2BE2>魔导技能</color>
		/// 此类技能擅长强力地输出与削弱敌人，还会消耗<color=#ED8B9A>魔力</color>与<color=#87CEFA>[协奏]</color>增益造成更高的伤害。
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_P_MagicDevice = "Koakuma_Knight_P_MagicDevice";
		/// <summary>
		/// <color=#90EE90>乐曲技能</color>
		/// 此类技能擅长治疗和辅助队伍，还会获得额外的<color=#87CEFA>[协奏]</color>增益。
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_P_Music = "Koakuma_Knight_P_Music";
		/// <summary>
		/// <color=#FF4500>剑技技能</color>
		/// 此类技能擅长调度放逐牌库中的技能并连段输出，还会消耗<color=#ED8B9A>魔力</color>获得额外的效果。
		/// </summary>
        public static string SkillKeyword_Koakuma_Knight_P_Sword = "Koakuma_Knight_P_Sword";
        public static string Character_Skin_Koakuma_Librarian = "Koakuma_Librarian";
        public static string Character_Skin_Koakuma_Library = "Koakuma_Library";
		/// <summary>
		/// <color=#ED8B9A>魔力X</color>
		/// 使用时，消耗X点<color=#ED8B9A>魔力</color>以触发后续中的额外效果。（<color=#ED8B9A>魔力</color>不足则不生效）
		/// </summary>
        public static string SkillKeyword_Koakuma_Magic = "Koakuma_Magic";
		/// <summary>
		/// <sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>
		/// 拥有特殊效果的一类技能。
		/// 知晓了它的真名后，可以展现出更强大的力量。
		/// </summary>
        public static string SkillKeyword_Koakuma_MagicBook = "Koakuma_MagicBook";
		/// <summary>
		/// <color=#7A7AFF>魔法书收集</color>
		/// 从放逐牌库中随机展示7个技能，从中移除最多3个技能。展示移除数量的<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，从中选择1本<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>并将其洗入抽牌堆中。
		/// 如果没有技能可以移除或者没有选择移除技能，改为洗入1本「谜之魔法书」。
		/// </summary>
        public static string SkillKeyword_Koakuma_MagicBook_Collect = "Koakuma_MagicBook_Collect";
        public static string Character_Skin_Koakuma_Maid = "Koakuma_Maid";
        public static string Character_Skin_Koakuma_Mikuji = "Koakuma_Mikuji";
        public static string EnemyQueue_Koakuma_Queue = "Koakuma_Queue";
		/// <summary>
		/// <color=#46E178>阅读</color>
		/// 按顺序展示抽牌堆顶的3个技能，可以选择其中1个技能，将其抽取到手中。
		/// 随后，如果选择了技能抽取，则将手中的1个技能置入抽牌堆底。
		/// </summary>
        public static string SkillKeyword_Koakuma_Read = "Koakuma_Read";
		/// <summary>
		/// <color=#1E8C62>解读</color>
		/// 这个技能通过“<color=#46E178>阅读</color>”而进入手牌时，将触发的额外效果。
		/// </summary>
        public static string SkillKeyword_Koakuma_Readed = "Koakuma_Readed";
        public static string Character_Skin_Koakuma_Swim = "Koakuma_Swim";
		/// <summary>
		/// 使用后，根据消耗的费用，使小恶魔获得两倍的<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string SkillExtended_SE_Koakuma_0 = "SE_Koakuma_0";
		/// <summary>
		/// 进行1次<color=#46E178>阅读</color>。
		/// </summary>
        public static string SkillExtended_SE_Koakuma_1 = "SE_Koakuma_1";
        public static string SkillExtended_SE_Koakuma_Boss_0 = "SE_Koakuma_Boss_0";
        public static string SkillExtended_SE_Koakuma_Boss_1 = "SE_Koakuma_Boss_1";
        public static string SkillExtended_SE_Koakuma_Except = "SE_Koakuma_Except";
        public static string SkillExtended_SE_Koakuma_P_5_2 = "SE_Koakuma_P_5_2";
        public static string SkillExtended_SE_Koakuma_R_1 = "SE_Koakuma_R_1";
        public static string SkillEffect_SE_S_S_Koakuma_4 = "SE_S_S_Koakuma_4";
        public static string SkillEffect_SE_S_S_Koakuma_4_0 = "SE_S_S_Koakuma_4_0";
        public static string SkillEffect_SE_S_S_Koakuma_Boss_P_2 = "SE_S_S_Koakuma_Boss_P_2";
        public static string SkillEffect_SE_S_S_Koakuma_Boss_P_4 = "SE_S_S_Koakuma_Boss_P_4";
        public static string SkillEffect_SE_S_S_Koakuma_Boss_P_5 = "SE_S_S_Koakuma_Boss_P_5";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_0 = "SE_S_S_Koakuma_Knight_0";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Music_1 = "SE_S_S_Koakuma_Knight_P_Music_1";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Music_2 = "SE_S_S_Koakuma_Knight_P_Music_2";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Music_3 = "SE_S_S_Koakuma_Knight_P_Music_3";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Music_4 = "SE_S_S_Koakuma_Knight_P_Music_4";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Music_5 = "SE_S_S_Koakuma_Knight_P_Music_5";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Sword_4 = "SE_S_S_Koakuma_Knight_P_Sword_4";
        public static string SkillEffect_SE_S_S_Koakuma_Knight_P_Sword_5 = "SE_S_S_Koakuma_Knight_P_Sword_5";
        public static string SkillEffect_SE_S_S_Koakuma_P_1_1 = "SE_S_S_Koakuma_P_1_1";
        public static string SkillEffect_SE_S_S_Koakuma_P_2_0 = "SE_S_S_Koakuma_P_2_0";
        public static string SkillEffect_SE_S_S_Koakuma_P_2_1 = "SE_S_S_Koakuma_P_2_1";
        public static string SkillEffect_SE_S_S_Koakuma_P_7_1 = "SE_S_S_Koakuma_P_7_1";
        public static string SkillEffect_SE_S_S_Koakuma_P_R_0 = "SE_S_S_Koakuma_P_R_0";
        public static string SkillEffect_SE_S_S_Koakuma_R_0 = "SE_S_S_Koakuma_R_0";
        public static string SkillEffect_SE_S_S_Koakuma_R_P_0 = "SE_S_S_Koakuma_R_P_0";
        public static string SkillEffect_SE_S_S_Koakuma_R_P_1 = "SE_S_S_Koakuma_R_P_1";
        public static string SkillEffect_SE_S_S_Koakuma_R_P_2 = "SE_S_S_Koakuma_R_P_2";
        public static string SkillEffect_SE_Tick_B_Koakuma_7 = "SE_Tick_B_Koakuma_7";
        public static string SkillEffect_SE_T_S_Koakuma_0 = "SE_T_S_Koakuma_0";
        public static string SkillEffect_SE_T_S_Koakuma_1 = "SE_T_S_Koakuma_1";
        public static string SkillEffect_SE_T_S_Koakuma_2 = "SE_T_S_Koakuma_2";
        public static string SkillEffect_SE_T_S_Koakuma_4 = "SE_T_S_Koakuma_4";
        public static string SkillEffect_SE_T_S_Koakuma_4_0 = "SE_T_S_Koakuma_4_0";
        public static string SkillEffect_SE_T_S_Koakuma_5 = "SE_T_S_Koakuma_5";
        public static string SkillEffect_SE_T_S_Koakuma_7 = "SE_T_S_Koakuma_7";
        public static string SkillEffect_SE_T_S_Koakuma_8 = "SE_T_S_Koakuma_8";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_1 = "SE_T_S_Koakuma_Boss_1";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_10 = "SE_T_S_Koakuma_Boss_10";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_11 = "SE_T_S_Koakuma_Boss_11";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_12 = "SE_T_S_Koakuma_Boss_12";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_2 = "SE_T_S_Koakuma_Boss_2";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_3 = "SE_T_S_Koakuma_Boss_3";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_4 = "SE_T_S_Koakuma_Boss_4";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_6 = "SE_T_S_Koakuma_Boss_6";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_6_0 = "SE_T_S_Koakuma_Boss_6_0";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_7 = "SE_T_S_Koakuma_Boss_7";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_8 = "SE_T_S_Koakuma_Boss_8";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_9 = "SE_T_S_Koakuma_Boss_9";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_0 = "SE_T_S_Koakuma_Boss_P_0";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_1 = "SE_T_S_Koakuma_Boss_P_1";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_10 = "SE_T_S_Koakuma_Boss_P_10";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_11 = "SE_T_S_Koakuma_Boss_P_11";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_12 = "SE_T_S_Koakuma_Boss_P_12";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_2 = "SE_T_S_Koakuma_Boss_P_2";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_3 = "SE_T_S_Koakuma_Boss_P_3";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_4 = "SE_T_S_Koakuma_Boss_P_4";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_5 = "SE_T_S_Koakuma_Boss_P_5";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_5_0 = "SE_T_S_Koakuma_Boss_P_5_0";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_7 = "SE_T_S_Koakuma_Boss_P_7";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_7_0 = "SE_T_S_Koakuma_Boss_P_7_0";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_8 = "SE_T_S_Koakuma_Boss_P_8";
        public static string SkillEffect_SE_T_S_Koakuma_Boss_P_9 = "SE_T_S_Koakuma_Boss_P_9";
        public static string SkillEffect_SE_T_S_Koakuma_Equip = "SE_T_S_Koakuma_Equip";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Music_2 = "SE_T_S_Koakuma_Knight_P_Music_2";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Music_3 = "SE_T_S_Koakuma_Knight_P_Music_3";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Music_4 = "SE_T_S_Koakuma_Knight_P_Music_4";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Music_5 = "SE_T_S_Koakuma_Knight_P_Music_5";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Sword_1 = "SE_T_S_Koakuma_Knight_P_Sword_1";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Sword_2 = "SE_T_S_Koakuma_Knight_P_Sword_2";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Sword_3 = "SE_T_S_Koakuma_Knight_P_Sword_3";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Sword_4 = "SE_T_S_Koakuma_Knight_P_Sword_4";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_Sword_5 = "SE_T_S_Koakuma_Knight_P_Sword_5";
        public static string SkillEffect_SE_T_S_Koakuma_P_0_0 = "SE_T_S_Koakuma_P_0_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_0_1 = "SE_T_S_Koakuma_P_0_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_11_0 = "SE_T_S_Koakuma_P_11_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_11_1 = "SE_T_S_Koakuma_P_11_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_1_1 = "SE_T_S_Koakuma_P_1_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_2_0 = "SE_T_S_Koakuma_P_2_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_2_1 = "SE_T_S_Koakuma_P_2_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_3_0 = "SE_T_S_Koakuma_P_3_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_3_1 = "SE_T_S_Koakuma_P_3_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_4_1 = "SE_T_S_Koakuma_P_4_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_5_0 = "SE_T_S_Koakuma_P_5_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_5_1 = "SE_T_S_Koakuma_P_5_1";
        public static string SkillEffect_SE_T_S_Koakuma_P_5_2 = "SE_T_S_Koakuma_P_5_2";
        public static string SkillEffect_SE_T_S_Koakuma_P_6_0 = "SE_T_S_Koakuma_P_6_0";
        public static string SkillEffect_SE_T_S_Koakuma_P_6_1 = "SE_T_S_Koakuma_P_6_1";
        public static string SkillEffect_SE_T_S_Koakuma_R_2 = "SE_T_S_Koakuma_R_2";
        public static string SkillEffect_SE_T_S_Koakuma_R_P_0 = "SE_T_S_Koakuma_R_P_0";
        public static string SkillEffect_SE_T_S_Koakuma_R_P_2 = "SE_T_S_Koakuma_R_P_2";
		/// <summary>
		/// 书符「魔法书整理」
		/// 如果抽牌堆中存在<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，将其中的1本置于牌库顶。
		/// 进行1次<color=#46E178>阅读</color>。
		/// <color=#1E8C62>解读</color>：使用后，随机解除目标的2个减益。
		/// </summary>
        public static string Skill_S_Koakuma_0 = "S_Koakuma_0";
		/// <summary>
		/// 书符「魔法书收集」
		/// 进行1次<color=#7A7AFF>魔法书收集</color>。
		/// <color=#ED8B9A>魔力2</color>：抽取1个技能。
		/// <color=#1E8C62>解读</color>：使用时，随机生成1个小恶魔的书符技能，附带2回合后弃牌与放逐。
		/// </summary>
        public static string Skill_S_Koakuma_1 = "S_Koakuma_1";
		/// <summary>
		/// 书符「魔法书搬运」
		/// 进行1次<color=#7A7AFF>魔法书收集</color>。
		/// <color=#1E8C62>解读</color>：使用后，从放逐牌库中，随机展示3个拥有者为自己的非稀有技能（不足则少展示，没有则不生效），选择其中1个拿回手中。
		/// </summary>
        public static string Skill_S_Koakuma_2 = "S_Koakuma_2";
		/// <summary>
		/// 书符「魔法书暴走」
		/// 如果牌库中存在<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，随机将其中1本置入手中，并激活其的<color=#1E8C62>解读</color>。
		/// <color=#1E8C62>解读</color>：使用前，如果牌库中存在<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，随机复制其中1本，置入手中并激活其的<color=#1E8C62>解读</color>。
		/// </summary>
        public static string Skill_S_Koakuma_3 = "S_Koakuma_3";
		/// <summary>
		/// 魔符「月夜的轮回」
		/// 该技能被抽取时，<color=#ED8B9A>魔力8</color>：放逐该技能，将一张魔符「月下的舞踏」加入手中。
		/// <color=#1E8C62>解读</color>：获得4点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Skill_S_Koakuma_4 = "S_Koakuma_4";
		/// <summary>
		/// 魔符「月下的舞踏」
		/// 如果指向的其它友军拥有体力极限，同样给予[绯红的月夜]增益。
		/// <color=#1E8C62>解读</color>：<color=#ED8B9A>魔力1</color>：再次<color=#46E178>阅读</color>一次。
		/// </summary>
        public static string Skill_S_Koakuma_4_0 = "S_Koakuma_4_0";
		/// <summary>
		/// 使魔「小恶魔支援」
		/// <color=#ED8B9A>魔力1</color>：额外给予目标2层小恶魔的支援。
		/// </summary>
        public static string Skill_S_Koakuma_5 = "S_Koakuma_5";
        public static string VFXSkill_S_Koakuma_5_Maid = "S_Koakuma_5_Maid";
        public static string VFXSkill_S_Koakuma_5_Swim = "S_Koakuma_5_Swim";
		/// <summary>
		/// 恶意「Trick or Treat」
		/// 进行1次特殊的<color=#46E178>阅读</color>，在这次阅读中：
		/// 如果选择的技能的拥有者不是自己，额外进行1次<color=#46E178>阅读</color>并对自己造成&a（30%治疗力）点痛苦伤害；
		/// 如果选择的技能的拥有者是自己，获得1点<color=#ED8B9A>魔力</color>并进行1次<color=#7A7AFF>魔法书收集</color>。
		/// </summary>
        public static string Skill_S_Koakuma_6 = "S_Koakuma_6";
		/// <summary>
		/// 魔法「杰克爆弹」
		/// 倒计时期间，每使用一个费用消耗为0的技能，<color=#ED8B9A>魔力1</color>：立即向随机敌人释放该技能的复制。
		/// </summary>
        public static string Skill_S_Koakuma_7 = "S_Koakuma_7";
		/// <summary>
		/// 魔法「杰克爆弹」
		/// </summary>
        public static string Skill_S_Koakuma_7_0 = "S_Koakuma_7_0";
		/// <summary>
		/// 「万圣节的烟火恶戏」
		/// <color=#ED8B9A>魔力3</color>：以一半的倍率重复释放1次。
		/// 如果<color=#ED8B9A>魔力</color>不足3点，放逐这个技能。
		/// </summary>
        public static string Skill_S_Koakuma_8 = "S_Koakuma_8";
		/// <summary>
		/// 封里「另一个世界的魔盒」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_0 = "S_Koakuma_Boss_0";
		/// <summary>
		/// 魔符「焰源地狱魔女」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_1 = "S_Koakuma_Boss_1";
		/// <summary>
		/// 魔导「魔界辐射波动机构」
		/// 优先指向最右侧的目标。
		/// 这个技能会直接造成生命值变化，但不会使目标的体力值降低至1以下，溢出的伤害会向左依次分配给其他调查员。
		/// 若使所有调查员体力降低至1，剩余的伤害将会治疗自身，并使所有调查员分摊剩余的痛苦伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_10 = "S_Koakuma_Boss_10";
		/// <summary>
		/// 「不止的尾声」
		/// 该技能将对对友军造成治疗，而对敌人造成50%的痛苦伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_11 = "S_Koakuma_Boss_11";
		/// <summary>
		/// 「击落苍天的附页」
		/// 使用后将我方全体的血量变为一半。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_12 = "S_Koakuma_Boss_12";
		/// <summary>
		/// 「紧急撤离」
		/// 仅当所有调查员处于濒死状态时可以使用。
		/// 获得战斗的胜利（？），不会获得特殊奖励。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_13 = "S_Koakuma_Boss_13";
		/// <summary>
		/// 魔导「百万出力战争之剑」
		/// 优先攻击防御位角色，如果队伍中不存在防御位角色则无视防御，必定命中，必定暴击。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_2 = "S_Koakuma_Boss_2";
		/// <summary>
		/// 魔符「傲寒摧蜉蝣」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_3 = "S_Koakuma_Boss_3";
		/// <summary>
		/// 魔导「足下致猝裂隙打击」
		/// 优先攻击治疗位角色，如果队伍中不存在治疗位角色则对所有敌人施加2层“重伤”。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_4 = "S_Koakuma_Boss_4";
		/// <summary>
		/// 魔符「怒风号令」
		/// 其他的所有友军追加释放1次倒计时为2的「谜之魔法书」，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_5 = "S_Koakuma_Boss_5";
		/// <summary>
		/// 魔导「极阻对空制退构筑」
		/// 优先攻击输出位角色，如果队伍中不存在输出位角色则对所有敌人释放。
		/// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_6 = "S_Koakuma_Boss_6";
		/// <summary>
		/// 魔导「极阻对空制退构筑」
		/// 优先攻击输出位角色，如果队伍中不存在输出位角色则对所有敌人释放。
		/// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_6_0 = "S_Koakuma_Boss_6_0";
		/// <summary>
		/// 魔符「笑面的魔鬼」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_7 = "S_Koakuma_Boss_7";
		/// <summary>
		/// 魔导「岩融转化魔动炸裂」
		/// 优先攻击最左侧的目标，这个技能必定命中。
		/// 如果攻击后目标没有陷入濒死，重复向右释放并额外造成50%的伤害，每个敌人最多受到1次攻击；反之，治疗自身造成伤害量的100%。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_8 = "S_Koakuma_Boss_8";
		/// <summary>
		/// 魔符「逼近的一线」
		/// 对调查员进行治疗时，超过体力极限的部分将会以等额的数值治疗自身。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_9 = "S_Koakuma_Boss_9";
		/// <summary>
		/// 「谜之魔法书」
		/// 恢复1点法力值（不会超过最大法力值上限），在自身最后1个行动后，追加释放倒计时2的随机魔法书行动。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P = "S_Koakuma_Boss_P";
		/// <summary>
		/// 「翡翠的排挤原理」
		/// 同时对小恶魔剑士释放。
		/// <color=#919191>为守护众人厌恶排挤的少女，主人公奋起了。
		/// 他向一人孤独流泪的少女伸出了手，
		/// 好啦，怀着激情反抗吧。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_0 = "S_Koakuma_Boss_P_0";
		/// <summary>
		/// 「红宝石的天作之合」
		/// 同时对小恶魔剑士释放。
		/// <color=#919191>没有察觉的感情，
		/// 和避免看到般移开目光的重要之物。
		/// 红宝石的光芒，
		/// 或许会把那样的什么连在一起。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_1 = "S_Koakuma_Boss_P_1";
		/// <summary>
		/// 「■■■的因■■■」
		/// <color=#919191>这本书已经残破不堪了……
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_10 = "S_Koakuma_Boss_P_10";
		/// <summary>
		/// 「缟玛瑙的不在证明」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_11 = "S_Koakuma_Boss_P_11";
		/// <summary>
		/// 「璀璨的紫翠玉」
		/// 将牌库顶的3个技能置入弃牌库。
		/// 其中每有1个目标的技能，再额外将2个技能置入弃牌库。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_12 = "S_Koakuma_Boss_P_12";
		/// <summary>
		/// 「蓝宝石的存在证明」
		/// <color=#919191>哪怕亲生父母忘记了自己，哪怕好友忘记了自己，
		/// 哪怕有人忘记了自己的什么——
		/// ——少女也确实有过想贯彻的恋慕。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_2 = "S_Koakuma_Boss_P_2";
		/// <summary>
		/// 「紫水晶的怪异传说」
		/// 同时对小恶魔剑士释放。
		/// <color=#919191>想要填补欠缺的东西，却什么都没有填补。
		/// 然而时间慢慢逝去，日常在继续。
		/// 在灰色的故事中自称彼方色，
		/// 然后幻想图书馆慢慢添加新的色彩。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_3 = "S_Koakuma_Boss_P_3";
		/// <summary>
		/// 「磷灰石的怠惰现象」
		/// 优先丢弃目标的1个技能（视为通过交换丢弃）。
		/// 如果手中不存在可以丢弃的技能，额外获得2层“磷灰石的怠惰现象”。
		/// <color=#919191>不是魔法之书，而是普通的日记本。
		/// XXX遗留的书，只不过是日记本。
		/// 那是带来契机的书，指导众人到达怀念昔日。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_4 = "S_Koakuma_Boss_P_4";
		/// <summary>
		/// 「芙蓉石的长年隔绝」
		/// 如果命中的目标拥有“芙蓉石的长年隔绝”增益，以倒计时1的形式追加释放「芙蓉石的终焉轮回」。
		/// <color=#919191>长年隔绝于孤独的吸血鬼——
		/// 宝石的光芒，
		/// 照出她隔绝的恋慕。
		/// 可那也是吸血鬼的悲恋故事。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_5 = "S_Koakuma_Boss_P_5";
		/// <summary>
		/// 「芙蓉石的终焉轮回」
		/// <color=#919191>这是，孤独的吸血鬼，求而不得的悲恋故事。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_5_0 = "S_Koakuma_Boss_P_5_0";
		/// <summary>
		/// 「黑珍珠的求爱信号」
		/// 若指向的目标本回合有行动，复制其中1个行动并于最后1次行动的2个倒计时之后追加释放，否则于2个倒计时之后释放「谜之魔法书」。
		/// <color=#919191>顺从心愿而生的二重身——
		/// 所带来的是希望？
		/// 亦或是绝望？</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_6 = "S_Koakuma_Boss_P_6";
		/// <summary>
		/// 「萤石的时空残影」
		/// 消耗1点法力值，如果队伍的法力值不足2点，以倒计时2的形式追加释放「萤石的怠惰现象」。
		/// <color=#919191>这里是故事的间章——
		/// 因此无需焦虑，
		/// 只要感受这片刻的宁静就好。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_7 = "S_Koakuma_Boss_P_7";
		/// <summary>
		/// 「萤石的怠惰现象」
		/// 不会以不拥有体力极限的调查员为对象。
		/// 立刻结束当前回合。
		/// <color=#919191>追寻虚幻之物，
		/// 最终获得的，也只是虚幻。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_7_0 = "S_Koakuma_Boss_P_7_0";
		/// <summary>
		/// 「白珍珠的泡沫爱慕」
		/// 展示手中的所有技能，选择其中1个放逐。
		/// <color=#919191>这里是，如泡沫一般的梦幻世界
		/// 但因此也一戳就破。</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_8 = "S_Koakuma_Boss_P_8";
		/// <summary>
		/// 「绿幽灵水晶的命运连锁」
		/// 随机放逐手中的1个非露西技能，随后展示随机3个同类型的通用技能，从中选择1个置入手中。
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_9 = "S_Koakuma_Boss_P_9";
		/// <summary>
		/// 「贤者之石的幻想图书馆」
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_R = "S_Koakuma_Boss_P_R";
		/// <summary>
		/// 扉页「第七人的开始」
		/// 现在，让我们重新开始踏上旅途吧——
		/// <color=#919191>因为我，你已经被囚禁了太久太久……
		/// 现在，去找到属于你自己的方向，踏上属于你自己的道路吧……</color>
		/// </summary>
        public static string Skill_S_Koakuma_Boss_P_R_0 = "S_Koakuma_Boss_P_R_0";
		/// <summary>
		/// 迅捷剑技
		/// </summary>
        public static string Skill_S_Koakuma_Equip = "S_Koakuma_Equip";
		/// <summary>
		/// 「谜之魔法书」·改
		/// 随机展示3本<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，选择其中1本置入牌库中。
		/// 向放逐牌库中加入1个“「谜之魔法书」”。
		/// </summary>
        public static string Skill_S_Koakuma_GhostBook_Ally_P = "S_Koakuma_GhostBook_Ally_P";
		/// <summary>
		/// 决心
		/// 获得7点<color=#ED8B9A>魔力</color>。
		/// <color=#87CEFA>协奏</color>：使所有效果的持续时间延长至7回合。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_0 = "S_Koakuma_Knight_0";
		/// <summary>
		/// 原初之希望
		/// 刷新所有友军的固定能力。
		/// <color=#ED8B9A>魔力4</color>：额外使所有友军获得“释放下 1 个固定能力时，回复 1 点费用”。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_1 = "S_Koakuma_Knight_1";
		/// <summary>
		/// 仿魔技能
		/// 此类技能擅长实现各种奇思妙想的效果，还会消耗<color=#87CEFA>[协奏]</color>增益进一步强化技能。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_FakeMagic = "S_Koakuma_Knight_P_FakeMagic";
		/// <summary>
		/// 仿魔技能
		/// 随机将1张仿魔技能加入手中，附带虚无和2回合后弃牌。
		/// <color=#ED8B9A>魔力2</color>：改为随机展示3张仿魔技能，从中选择1个加入手中，附带虚无和2回合后弃牌。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_FakeMagic_0 = "S_Koakuma_Knight_P_FakeMagic_0";
		/// <summary>
		/// 魔符技能
		/// 此类技能擅长与「亡灵之书」协同作战，被放逐时还会产生额外的效果。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard = "S_Koakuma_Knight_P_MagicCard";
		/// <summary>
		/// 魔符「快速咏唱」
		/// 随机将1张魔符技能加入手中，附带虚无和2回合后弃牌。
		/// 如果队伍中「亡灵之书」队友的数量大于1，改为随机展示「亡灵之书」的数量魔符技能，从中选择1个加入手中，附带虚无和2回合后弃牌。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_0 = "S_Koakuma_Knight_P_MagicCard_0";
		/// <summary>
		/// 魔符「焰源地狱魔女」
		/// 每有1个「亡灵之书」队友，额外施加1层[痛苦的灼烧]。
		/// 这个技能被放逐时，对所有敌人施加2层[痛苦的灼烧]。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_1 = "S_Koakuma_Knight_P_MagicCard_1";
		/// <summary>
		/// 魔符「傲寒摧蜉蝣」
		/// 每有1个「亡灵之书」队友，使用后恢复1点费用。
		/// 这个技能被放逐时，根据「亡灵之书」队友的数量，恢复相应数量的费用。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_2 = "S_Koakuma_Knight_P_MagicCard_2";
		/// <summary>
		/// 魔符「怒风号令」
		/// 令所有友军追加释放1次倒计时为2的「谜之魔法书·改」，抽取1个技能。
		/// 这个技能被放逐时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_3 = "S_Koakuma_Knight_P_MagicCard_3";
		/// <summary>
		/// 魔符「笑面的魔鬼」
		/// 令所有友军追加释放1次倒计时为2的「谜之魔法书·改」，抽取1个技能。
		/// 这个技能被放逐时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_4 = "S_Koakuma_Knight_P_MagicCard_4";
		/// <summary>
		/// 魔符「逼近的一线」
		/// 每有1个「亡灵之书」队友，额外造成&a点(攻击力的40%)伤害。
		/// 这个技能被放逐时，向随机目标释放。
		/// 这个技能进入放逐牌库后，移除自身并向弃牌库中置入“魔符「逼近的一线」”。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicCard_5 = "S_Koakuma_Knight_P_MagicCard_5";
		/// <summary>
		/// 魔导技能
		/// 此类技能擅长强力地输出与削弱敌人，还会消耗<color=#ED8B9A>魔力</color>与<color=#87CEFA>[协奏]</color>增益造成更高的伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicDevice = "S_Koakuma_Knight_P_MagicDevice";
		/// <summary>
		/// 魔导「魔力回流」
		/// 随机将1张魔导技能加入手中，附带虚无和2回合后弃牌。
		/// <color=#ED8B9A>魔力2</color>：改为随机展示3张魔导技能，从中选择1个加入手中，附带虚无和2回合后弃牌。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_MagicDevice_0 = "S_Koakuma_Knight_P_MagicDevice_0";
		/// <summary>
		/// 乐曲技能
		/// 此类技能擅长治疗和辅助队伍，还会获得额外的<color=#87CEFA>[协奏]</color>增益。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music = "S_Koakuma_Knight_P_Music";
		/// <summary>
		/// 开幕曲「小提琴独奏」
		/// 随机将1张乐曲技能加入手中，附带虚无和2回合后弃牌。
		/// <color=#ED8B9A>魔力2</color>：改为随机展示3张乐曲技能，从中选择1个加入手中，附带虚无和2回合后弃牌。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_0 = "S_Koakuma_Knight_P_Music_0";
		/// <summary>
		/// 碑鸣「天琴座镇魂曲」
		/// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_1 = "S_Koakuma_Knight_P_Music_1";
		/// <summary>
		/// 红魔「悲怆第∅乐章」
		/// 每指向 1 个「亡灵之书」，恢复 1 点法力值。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_2 = "S_Koakuma_Knight_P_Music_2";
		/// <summary>
		/// 交响「山魔王的宫殿」
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_3 = "S_Koakuma_Knight_P_Music_3";
		/// <summary>
		/// 间奏「伏瓦鲁魔法图书馆」
		/// 这个技能会额外指向所有「亡灵之书」。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_4 = "S_Koakuma_Knight_P_Music_4";
		/// <summary>
		/// 谢幕曲「不止的尾声」
		/// 该技能将对对友军造成治疗，而对敌人造成66%的痛苦伤害。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Music_5 = "S_Koakuma_Knight_P_Music_5";
		/// <summary>
		/// 剑技技能
		/// 此类技能擅长调度放逐牌库中的技能并连段输出，还会消耗<color=#ED8B9A>魔力</color>获得额外的效果。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword = "S_Koakuma_Knight_P_Sword";
		/// <summary>
		/// 剑技「起势动作」
		/// 随机将1张剑技技能加入手中，附带虚无和2回合后弃牌。
		/// <color=#ED8B9A>魔力2</color>：改为随机展示3张剑技技能，从中选择1个加入手中，附带虚无和2回合后弃牌。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_0 = "S_Koakuma_Knight_P_Sword_0";
		/// <summary>
		/// 剑技「迅捷剑技」
		/// 非「亡灵之书」使用的该技能命中时，<color=#ED8B9A>魔力2</color>：使所有的「亡灵之书」也对目标释放1次剑技「迅捷剑技」。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_1 = "S_Koakuma_Knight_P_Sword_1";
		/// <summary>
		/// 剑技「绞剑迅击」
		/// 这个技能会以目标左边的敌人为对象再次释放，重复 3 次。若再次释放的目标等于当前的目标，只会造成77%的伤害。
		/// <color=#ED8B9A>魔力5</color>：每次再次释放后，使该技能的伤害增加37%。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_2 = "S_Koakuma_Knight_P_Sword_2";
		/// <summary>
		/// 剑技「曾被称为■■■的剑舞」
		/// 可以从放逐牌库中选择 1 个技能，将其放回弃牌库。
		/// <color=#ED8B9A>魔力3</color>：生成 1 个“剑技「曾被称为■■■的剑舞」”，附带放逐、费用消耗降低2点。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_3 = "S_Koakuma_Knight_P_Sword_3";
		/// <summary>
		/// 剑技「魔剑·交剑」
		/// 使用时，如果<color=#ED8B9A>魔力</color>不足 6 点，放逐这个技能。
		/// 这个技能进入放逐牌库时，移除自身并向弃牌库中置入“剑技「魔剑·短兵相接」”。
		/// <color=#ED8B9A>魔力6</color>：追加释放 1 次“剑技「魔剑·短兵相接」”。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_4 = "S_Koakuma_Knight_P_Sword_4";
		/// <summary>
		/// 剑技「魔剑·短兵相接」
		/// 使用时，如果<color=#ED8B9A>魔力</color>不足 4 点，放逐这个技能。
		/// 这个技能进入放逐牌库时，移除自身并向弃牌库中置入“剑技「魔剑·交剑」”。
		/// <color=#ED8B9A>魔力4</color>：从放逐牌库中选择 1 个技能拿回手中。
		/// </summary>
        public static string Skill_S_Koakuma_Knight_P_Sword_5 = "S_Koakuma_Knight_P_Sword_5";
		/// <summary>
		/// 红魔「小恶魔的休憩」
		/// 放逐指向的技能，抽取2个技能，使小恶魔获得2点<color=#ED8B9A>魔力</color>。
		/// 如果放逐了战斗开始时不在牌库中的技能，额外恢复2点法力值并使小恶魔获得2点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Skill_S_Koakuma_Lucy_0 = "S_Koakuma_Lucy_0";
		/// <summary>
		/// 「小恶魔」
		/// 抽取2个技能。
		/// 如果小恶魔存活，进行1次<color=#7A7AFF>魔法书收集</color>，随后进行1次<color=#46E178>阅读</color>。
		/// <color=#1E8C62>解读</color>：使用时，额外抽取1个技能。
		/// <i><color=#919191>我的名字？呵呵，我的名字就是小恶魔呀~</color></i>
		/// </summary>
        public static string Skill_S_Koakuma_Lucy_1 = "S_Koakuma_Lucy_1";
		/// <summary>
		/// 「谜之魔法书」
		/// 生成1本随机的<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>。
		/// <color=#1E8C62>解读</color>：放逐该技能，随机展示3本<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，选择其中1本生成。
		/// </summary>
        public static string Skill_S_Koakuma_P = "S_Koakuma_P";
		/// <summary>
		/// 「翡翠」——治疗
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_0 = "S_Koakuma_P_0";
		/// <summary>
		/// 「翡翠之书」
		/// 释放时，同时对目标右边的角色释放。
		/// </summary>
        public static string Skill_S_Koakuma_P_0_0 = "S_Koakuma_P_0_0";
		/// <summary>
		/// 「翡翠的排挤原理」
		/// 释放时，同时对目标右边的角色释放。
		/// <color=#919191>为守护众人厌恶排挤的少女，主人公奋起了。
		/// 他向一人孤独流泪的少女伸出了手，
		/// 好啦，怀着激情反抗吧。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_0_1 = "S_Koakuma_P_0_1";
		/// <summary>
		/// 「红宝石」——治疗
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_1 = "S_Koakuma_P_1";
		/// <summary>
		/// 「黑曜石」
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_10 = "S_Koakuma_P_10";
		/// <summary>
		/// 「黑曜石之书」
		/// 只能指向<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>，解放指向<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>的真名。
		/// </summary>
        public static string Skill_S_Koakuma_P_10_0 = "S_Koakuma_P_10_0";
		/// <summary>
		/// 「黑曜石的因果目录」
		/// 解放手中所有<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>的真名。
		/// </summary>
        public static string Skill_S_Koakuma_P_10_1 = "S_Koakuma_P_10_1";
		/// <summary>
		/// 「缟玛瑙」——减益
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_11 = "S_Koakuma_P_11";
		/// <summary>
		/// 「缟玛瑙之书」
		/// </summary>
        public static string Skill_S_Koakuma_P_11_0 = "S_Koakuma_P_11_0";
		/// <summary>
		/// 「缟玛瑙的不在证明」
		/// </summary>
        public static string Skill_S_Koakuma_P_11_1 = "S_Koakuma_P_11_1";
		/// <summary>
		/// 「紫翠玉」——回收
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_12 = "S_Koakuma_P_12";
		/// <summary>
		/// 「紫翠玉之书」
		/// 随机展示弃牌库3个技能，选择其中1个抽入手牌，并将剩余的技能洗入抽牌库。
		/// </summary>
        public static string Skill_S_Koakuma_P_12_0 = "S_Koakuma_P_12_0";
		/// <summary>
		/// 「璀璨的紫翠玉」
		/// 随机将弃牌库中的5个技能洗入抽牌库（优先选择指向友军的技能），优先抽取指向友军的2个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_12_1 = "S_Koakuma_P_12_1";
		/// <summary>
		/// 「红宝石之书」
		/// 恢复自身与指向友军的体力极限。
		/// </summary>
        public static string Skill_S_Koakuma_P_1_0 = "S_Koakuma_P_1_0";
		/// <summary>
		/// 「红宝石的天作之合」
		/// 恢复自身与指向友军的体力极限。
		/// <color=#919191>没有察觉的感情，
		/// 和避免看到般移开目光的重要之物。
		/// 红宝石的光芒，
		/// 或许会把那样的什么连在一起。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_1_1 = "S_Koakuma_P_1_1";
		/// <summary>
		/// 「蓝宝石」——解除减益
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_2 = "S_Koakuma_P_2";
		/// <summary>
		/// 「蓝宝石之书」
		/// 使用后，随机解除目标的1个减益。
		/// </summary>
        public static string Skill_S_Koakuma_P_2_0 = "S_Koakuma_P_2_0";
		/// <summary>
		/// 「蓝宝石的存在证明」
		/// 使用后，随机解除目标的2个减益。
		/// <color=#919191>哪怕亲生父母忘记了自己，哪怕好友忘记了自己，
		/// 哪怕有人忘记了自己的什么——
		/// ——少女也确实有过想贯彻的恋慕。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_2_1 = "S_Koakuma_P_2_1";
		/// <summary>
		/// 「紫水晶」——闪避
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_3 = "S_Koakuma_P_3";
		/// <summary>
		/// 「紫水晶之书」
		/// </summary>
        public static string Skill_S_Koakuma_P_3_0 = "S_Koakuma_P_3_0";
		/// <summary>
		/// 「紫水晶的怪异传说」
		/// 可以选择无法战斗的友军。
		/// 选择存活的友军时，展示其的所有专属技能，选择其中1个加入手中，附带放逐。
		/// 选择无法战斗的友军时，解除其的无法战斗状态并恢复所有生命值，给予其幽灵虚弱减益。
		/// <color=#919191>想要填补欠缺的东西，却什么都没有填补。
		/// 然而时间慢慢逝去，日常在继续。
		/// 在灰色的故事中自称彼方色，
		/// 然后幻想图书馆慢慢添加新的色彩。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_3_1 = "S_Koakuma_P_3_1";
		/// <summary>
		/// 「磷灰石」——过牌
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_4 = "S_Koakuma_P_4";
		/// <summary>
		/// 「磷灰石之书」
		/// 优先抽取指向友军的1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_4_0 = "S_Koakuma_P_4_0";
		/// <summary>
		/// 「磷灰石的怠惰现象」
		/// <color=#919191>不是魔法之书，而是普通的日记本。
		/// XXX遗留的书，只不过是日记本。
		/// 那是带来契机的书，指导众人到达怀念昔日。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_4_1 = "S_Koakuma_P_4_1";
		/// <summary>
		/// 「芙蓉石」——增益
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_5 = "S_Koakuma_P_5";
		/// <summary>
		/// 「芙蓉石之书」
		/// </summary>
        public static string Skill_S_Koakuma_P_5_0 = "S_Koakuma_P_5_0";
		/// <summary>
		/// 「芙蓉石的长年隔绝」
		/// <color=#919191>长年隔绝于孤独的吸血鬼——
		/// 宝石的光芒，
		/// 照出她隔绝的恋慕。
		/// 可那也是吸血鬼的悲恋故事。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_5_1 = "S_Koakuma_P_5_1";
		/// <summary>
		/// 「芙蓉石的终焉轮回」
		/// <color=#919191>仅当场上有友军死亡时才会出现。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_5_2 = "S_Koakuma_P_5_2";
		/// <summary>
		/// 「黑珍珠」——双发
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_6 = "S_Koakuma_P_6";
		/// <summary>
		/// 「黑珍珠之书」
		/// </summary>
        public static string Skill_S_Koakuma_P_6_0 = "S_Koakuma_P_6_0";
		/// <summary>
		/// 「黑珍珠的求爱信号」
		/// </summary>
        public static string Skill_S_Koakuma_P_6_1 = "S_Koakuma_P_6_1";
		/// <summary>
		/// 「萤石」——回费
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_7 = "S_Koakuma_P_7";
		/// <summary>
		/// 「萤石之书」
		/// 恢复2点费用。
		/// </summary>
        public static string Skill_S_Koakuma_P_7_0 = "S_Koakuma_P_7_0";
		/// <summary>
		/// 「萤石的时空残影」
		/// 立刻结束当前回合。
		/// </summary>
        public static string Skill_S_Koakuma_P_7_1 = "S_Koakuma_P_7_1";
		/// <summary>
		/// 「萤石的怠惰现象」
		/// </summary>
        public static string Skill_S_Koakuma_P_7_2 = "S_Koakuma_P_7_2";
		/// <summary>
		/// 「白珍珠」——回收
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_8 = "S_Koakuma_P_8";
		/// <summary>
		/// 「白珍珠之书」
		/// 从放逐牌库中，随机展示指向友军的三个技能（不足则少展示，没有则不生效，不包括「白珍珠之书」），选择其中1个拿回手中。
		/// </summary>
        public static string Skill_S_Koakuma_P_8_0 = "S_Koakuma_P_8_0";
		/// <summary>
		/// 「白珍珠的泡沫爱慕」
		/// 向放逐牌库中生成目标的随机专属技能直到满足4个。
		/// 从放逐牌库中，随机展示指向友军的4个技能（不包括「白珍珠之书」），选择其中2个拿回手中。
		/// </summary>
        public static string Skill_S_Koakuma_P_8_1 = "S_Koakuma_P_8_1";
		/// <summary>
		/// 「绿幽灵水晶」——生成
		/// 选择
		/// &List
		/// <color=#1E8C62>解读</color>：使用时，抽取1个技能。
		/// </summary>
        public static string Skill_S_Koakuma_P_9 = "S_Koakuma_P_9";
		/// <summary>
		/// 「绿幽灵水晶之书」
		/// 不能指向露西的技能。
		/// 放逐指向的技能，从所有队伍成员（不包括指向技能的拥有者）的技能中，检索所有同类型的技能（攻击技能，治疗技能，其他）。
		/// 随机展示其中的4个（不足4个则同时从通用技能中检索），从中选择2个生成（持有者为放逐技能的持有者）。
		/// </summary>
        public static string Skill_S_Koakuma_P_9_0 = "S_Koakuma_P_9_0";
		/// <summary>
		/// 「绿幽灵水晶的命运连锁」
		/// 不能指向露西的技能。
		/// 放逐指向的技能，从所有队伍成员（不包括指向技能的拥有者）的技能中，检索所有同类型的技能（攻击技能，治疗技能，其他）。
		/// 随机展示其中的5个（不足5个则同时从通用技能中检索），从中选择3个生成（持有者为放逐技能的持有者），附带随机强化。
		/// </summary>
        public static string Skill_S_Koakuma_P_9_1 = "S_Koakuma_P_9_1";
		/// <summary>
		/// 「青金石之书」
		/// 无法使用。
		/// 这个技能在手中时，揭露所有进入手中的<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>的真名，并使X回合后弃牌的回合计数减少1。
		/// &a
		/// </summary>
        public static string Skill_S_Koakuma_P_R = "S_Koakuma_P_R";
		/// <summary>
		/// 「青金石的幻想图书馆」
		/// <color=#919191>“——书中所记载的内容会再现现实。无论是怎样的内容都一样。”
		/// 假如是青涩的恋爱佳话，你会体验一场奇迹般的邂逅。
		/// 假如是惊人的科幻小说，明天吸血鬼就会出现在你眼前。
		/// 假如是有一点儿吓人的恐怖故事，幽灵会在你的身后向你招手。
		/// 那种书在现实开启故事。
		/// “这就是《魔法之书》。”
		/// 请阅览在清新跃动的青春，和苦闷难过的感情中起伏的，小小图书馆的故事。
		/// 领略游行寺夜子的逞强。
		/// 目睹月社妃的可爱。
		/// 见识伏见理央的坚强。
		/// 感受日向彼方的光芒。
		/// 好啦——让我们来谈一场纸上之恋吧。</color>
		/// </summary>
        public static string Skill_S_Koakuma_P_R_0 = "S_Koakuma_P_R_0";
		/// <summary>
		/// 「无名的恶魔」
		/// 战斗开始时置于牌库顶。
		/// </summary>
        public static string Skill_S_Koakuma_R_0 = "S_Koakuma_R_0";
		/// <summary>
		/// 术符「强制术式介入」
		/// 触发指向技能的<color=#1E8C62>解读</color>。
		/// 如果指向的技能为<sprite name="Koakuma_MagicBook"><color=#4876FF>魔法书</color>并且已经触发了<color=#1E8C62>解读</color>，则解放其的真名。
		/// <color=#ED8B9A>魔力1</color>：将1张费用消耗为1的术符「强制术式介入」置入手中，附带1回合后弃牌与放逐。
		/// </summary>
        public static string Skill_S_Koakuma_R_1 = "S_Koakuma_R_1";
		/// <summary>
		/// 「午夜魔法狂欢节」
		/// <color=#ED8B9A>魔力3</color>：释放1次指向所有敌人的魔法「杰克爆弹」。重复进行直至<color=#ED8B9A>魔力</color>不够消耗。
		/// 若只有一个目标，追加释放的魔法「杰克爆弹」将以暴击形式命中。
		/// </summary>
        public static string Skill_S_Koakuma_R_2 = "S_Koakuma_R_2";
		/// <summary>
		/// 契约「小恶魔契约」
		/// 战斗开始时置于牌库顶。
		/// 只有小恶魔能使用本技能。
		/// 放逐指向的技能，优先抽取指向的技能的拥有者的一个技能。给予放逐技能的拥有者[魔女契约]增益。
		/// 如果放逐的技能的拥有者为自身，则只给予自身[使魔契约]增益。
		/// </summary>
        public static string Skill_S_Koakuma_R_P_0 = "S_Koakuma_R_P_0";
		/// <summary>
		/// 契约「司书契约」
		/// 战斗开始时置于牌库顶。
		/// 只有小恶魔能使用本技能。
		/// 放逐指向的技能，优先抽取指向的技能的拥有者的1个技能。
		/// 将1本「青金石之书」置入手中。
		/// </summary>
        public static string Skill_S_Koakuma_R_P_1 = "S_Koakuma_R_P_1";
		/// <summary>
		/// 契约「使魔与魔女」
		/// 战斗开始时置于牌库顶。
		/// 只有小恶魔能使用本技能，只能指向持有者为帕秋莉的技能。
		/// 放逐指向的技能，优先抽取1个帕秋莉的技能，给予帕秋莉[魔女契约]增益。
		/// 将1本「青金石之书」置入手中。
		/// <i><color=#919191>啊啦~小恶魔，你想干什么啊~</color></i>
		/// </summary>
        public static string Skill_S_Koakuma_R_P_2 = "S_Koakuma_R_P_2";
		/// <summary>
		/// 特效技能
		/// 无伤害。
		/// </summary>
        public static string Skill_S_Koakuma_TempSkill_0 = "S_Koakuma_TempSkill_0";
        public static string SkillEffect_SE_T_S_Koakuma_Knight_P_MagicCard_1 = "SE_T_S_Koakuma_Knight_P_MagicCard_1";
		/// <summary>
		/// 魔力烧灼
		/// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
		/// </summary>
        public static string Buff_B_Koakuma_Knight_P_MagicCard_1 = "B_Koakuma_Knight_P_MagicCard_1";
        public static string SkillEffect_SE_Tick_B_Koakuma_Knight_P_MagicCard_1 = "SE_Tick_B_Koakuma_Knight_P_MagicCard_1";

    }

    public static class ModLocalization
    {
		/// <summary>
		/// Korean:
		/// English:
		/// 1. All skills in hand gain Countdown 1; using Quick skills also advances countdown.
		/// Japanese:
		/// Chinese:
		/// 1、手中的所有技能获得倒计时1，使用迅速技能时也会推进倒计时。
		/// Chinese-TW:
		/// 1、手中的所有技能獲得倒計時1，使用迅速技能時也會推進倒計時。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_0");
		/// <summary>
		/// Korean:
		/// English:
		/// 2. All investigators' healing gauge cannot exceed 4 points.
		/// Japanese:
		/// Chinese:
		/// 2、所有调查员拥有的体力极限不会超过4点。
		/// Chinese-TW:
		/// 2、所有調查員擁有的體力極限不會超過4點。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_1");
		/// <summary>
		/// Korean:
		/// English:
		/// 3. After using an Overload skill, reduce Overload by 1 layer, but no shuffling occurs this turn.
		/// Japanese:
		/// Chinese:
		/// 3、使用过载技能后降低1层过载，但是本回合内不会触发洗牌。
		/// Chinese-TW:
		/// 3、使用過載技能後降低1層過載，但是本回合內不會觸發洗牌。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_2");
		/// <summary>
		/// Korean:
		/// English:
		/// 4. This turn, after taking damage, heal yourself for 33% of damage taken.
		/// Japanese:
		/// Chinese:
		/// 4、本回合内，受到伤害后，治疗自身受到伤害量的1/3。
		/// Chinese-TW:
		/// 4、本回合內，受到傷害後，治療自身受到傷害量的1/3。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_3");
		/// <summary>
		/// Korean:
		/// English:
		/// 5. All enemies additionally release Countdown 2 'Mysterious Magic Book' once, drawing 1 skill.
		/// Japanese:
		/// Chinese:
		/// 5、所有的敌人追加释放1次倒计时为2的「谜之魔法书」，抽取1个技能。
		/// Chinese-TW:
		/// 5、所有的敵人追加釋放1次倒計時爲2的「謎之魔法書」，抽取1個技能。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_4");
		/// <summary>
		/// Korean:
		/// English:
		/// 6. All attacks cannot trigger Critical or Dodge.
		/// Japanese:
		/// Chinese:
		/// 6、所有的攻击均不会触发暴击与闪避。
		/// Chinese-TW:
		/// 6、所有的攻擊均不會觸發暴擊與閃避。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_5 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_5");
		/// <summary>
		/// Korean:
		/// English:
		/// 7. All skills gain 'Discard after 7 turns'; after using a skill in hand, reduce the turn count of 'Discard after X turns' for all skills by 1.
		/// Japanese:
		/// Chinese:
		/// 7、所有技能获得7回合后弃牌，使用手中的技能后，所有技能的X回合后弃牌的回合计数将减少1。
		/// Chinese-TW:
		/// 7、所有技能獲得7回合後棄牌，使用手中的技能後，所有技能的X回合後棄牌的回合計數將減少1。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_6 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_6");
		/// <summary>
		/// Korean:
		/// English:
		/// 8. This turn, all attribute effects of buffs and debuffs held by all units are reduced by 50%.
		/// Japanese:
		/// Chinese:
		/// 8、本回合内，所有单位持有的所有增益和减益的属性效果减少50%。
		/// Chinese-TW:
		/// 8、本回合內，所有單位持有的所有增益和減益的屬性效果減少50%。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_Boss_0_7 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_Boss_0_7");
		/// <summary>
		/// Korean:
		/// English:
		/// When taking damage, deal 15% of damage taken as Agony damage to the damage source.
		/// Japanese:
		/// Chinese:
		/// 受到伤害时，对伤害来源造成伤害量15%的痛苦伤害。
		/// Chinese-TW:
		/// 受到傷害時，對傷害來源造成傷害量15%的痛苦傷害。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_GhostBook_P_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_GhostBook_P_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Most attribute effects on self increase by 20%.
		/// Japanese:
		/// Chinese:
		/// 自身的大部分属性效果增加20%。
		/// Chinese-TW:
		/// 自身的大部分屬性效果增加20%。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_GhostBook_P_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_GhostBook_P_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Dim
		/// Japanese:
		/// 薄暗い
		/// Chinese:
		/// 暗淡的
		/// Chinese-TW:
		/// 暗淡的
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Faint
		/// Japanese:
		/// 微弱な
		/// Chinese:
		/// 微弱的
		/// Chinese-TW:
		/// 微弱的
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Dazzling
		/// Japanese:
		/// 眩しい
		/// Chinese:
		/// 耀眼的
		/// Chinese-TW:
		/// 耀眼的
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Brilliant
		/// Japanese:
		/// 素晴らしい
		/// Chinese:
		/// 璀璨的
		/// Chinese-TW:
		/// 璀璨的
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Whenever an enemy targets an ally, heal the targeted ally before that enemy acts.
		/// Japanese:
		/// 敵が味方を対象にしたとき、その敵が行動する前に対象にされた味方を回復する。
		/// Chinese:
		/// 每当敌人瞄准友军时，抢先在敌人行动前进行治疗，恢复被指向的友军
		/// Chinese-TW:
		/// 每當敵人瞄準友軍時，搶先在敵人行動前進行治療，恢復被指向的友軍
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_4");
		/// <summary>
		/// Korean:
		/// English:
		/// (50% of Healing Power) HP.
		/// Japanese:
		/// (治癒力の50%)回復する。
		/// Chinese:
		/// （50%治疗力）点体力值。
		/// Chinese-TW:
		/// （50%治療力）點體力值。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_5 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_5");
		/// <summary>
		/// Korean:
		/// English:
		/// (80% of Healing Power) HP.
		/// At turn end, <color=#ED8B9A>Magic 6</color>: Extend this duration by 1 turn.
		/// Japanese:
		/// (治癒力の80%)回復する。
		/// ターン終了時、<color=#ED8B9A>魔力6</color>：この持続時間を1ターン延長する。
		/// Chinese:
		/// （80%治疗力）点体力值。
		/// 回合结束时，<color=#ED8B9A>魔力6</color>：延长该增益1回合。
		/// Chinese-TW:
		/// （80%治療力）點體力值。
		/// 回合結束時，<color=#ED8B9A>魔力6</color>：延長該增益1回合。
		/// </summary>
        public static string BattleDescriptionB_Koakuma_P_2_1_6 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/B_Koakuma_P_2_1_6");
		/// <summary>
		/// Korean:
		/// English:
		/// Choose 1 Magic Book and add it to your hand.
		/// Japanese:
		/// 魔法書を1つ選んで手札に加える。
		/// Chinese:
		/// 选择1本魔法书，将其加入手中。
		/// Chinese-TW:
		/// 選擇1本魔法書，將其加入手中。
		/// </summary>
        public static string BattleDescriptionKoakuma_MagicBook_Add => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_MagicBook_Add");
		/// <summary>
		/// Korean:
		/// English:
		/// Choose 1 Magic Book and add it to your deck.
		/// Japanese:
		/// 魔法書を1つ選んでデッキに加える。
		/// Chinese:
		/// 选择1本魔法书，将其加入牌库中。
		/// Chinese-TW:
		/// 選擇1本魔法書，將其加入牌庫中。
		/// </summary>
        public static string BattleDescriptionKoakuma_MagicBook_AddDeck => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_MagicBook_AddDeck");
		/// <summary>
		/// Korean:
		/// English:
		/// Magic Book Collection: View 7 random skills from Exile deck, select and remove up to 3 of them.
		/// Japanese:
		/// 魔法書収集：除外デッキにあるランダムなスキルを7枚提示し、最大3枚まで選んで削除する。
		/// Chinese:
		/// 魔法书收集：查看放逐牌库随机7张牌，可以选择并移除其中3张。
		/// Chinese-TW:
		/// 魔法書收集：查看放逐牌庫隨機7張牌，可以選擇並移除其中3張。
		/// </summary>
        public static string BattleDescriptionKoakuma_MagicBook_Collect => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_MagicBook_Collect");
		/// <summary>
		/// Korean:
		/// English:
		/// Magic Book Collection - Follow-up: Choose 1 Magic Book, shuffle it into draw deck.
		/// Japanese:
		/// 魔法書収集-後半：魔法書を1つ選んでデッキに加えシャッフルする。
		/// Chinese:
		/// 魔法书收集-后续：选择1本魔法书，将其洗入抽牌库中。
		/// Chinese-TW:
		/// 魔法書收集-後續：選擇1本魔法書，將其洗入抽牌庫中。
		/// </summary>
        public static string BattleDescriptionKoakuma_MagicBook_Collect_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_MagicBook_Collect_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Reading: View top 3 skills of deck, choose to add 1 to hand.(You can on choose !)
		/// Japanese:
		/// 閲覧：デッキの上から3枚のスキルを提示し、その中から1つ選んで手札に加えるかを選ぶ。
		/// Chinese:
		/// 阅读：查看牌库上方3张牌，可以选择并抽取1张。（可以选择不抽取）
		/// Chinese-TW:
		/// 閱讀：查看牌庫上方3張牌，可以選擇並抽取1張。（可以選擇不抽取）
		/// </summary>
        public static string BattleDescriptionKoakuma_Read => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_Read");
		/// <summary>
		/// Korean:
		/// English:
		/// Reading - Follow-up: Choose 1 skill in hand, place it at bottom of draw deck.
		/// Japanese:
		/// 閲覧-後半：手札のスキルを1枚選んでデッキの一番下に戻す。
		/// Chinese:
		/// 阅读-后续：选择手中的1张牌，将其置入抽牌库底。
		/// Chinese-TW:
		/// 閱讀-後續：選擇手中的1張牌，將其置入抽牌庫底。
		/// </summary>
        public static string BattleDescriptionKoakuma_Read_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/Koakuma_Read_0");
		/// <summary>
		/// Korean:
		/// English:
		/// This is the Fantasy Library; black fog neither exists nor is needed here.
		/// Japanese:
		/// Chinese:
		/// 这里是幻想图书馆，这里不存在也不需要黑雾。
		/// Chinese-TW:
		/// 這裏是幻想圖書館，這裏不存在也不需要黑霧。
		/// </summary>
        public static string BattleDescriptionLibraryTurn_Des => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/LibraryTurn_Des");
		/// <summary>
		/// Korean:
		/// English:
		/// Choose a Contract
		/// Japanese:
		/// 契約を選ぶ
		/// Chinese:
		/// 选择一项契约
		/// Chinese-TW:
		/// 選擇一項契約
		/// </summary>
        public static string BattleDescriptionP_Koakuma => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/P_Koakuma");
		/// <summary>
		/// Korean:
		/// English:
		/// <color=#919191>This book rejected you.</color>
		/// Japanese:
		/// <color=#919191>この魔法書はあなたを拒絶しました。</color>
		/// Chinese:
		/// <color=#919191>这本书拒绝了你。</color>
		/// Chinese-TW:
		/// <color=#919191>這本書拒絕了你。</color>
		/// </summary>
        public static string BattleDescriptionS_Koakuma_P_R => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/S_Koakuma_P_R");
		/// <summary>
		/// Korean:
		/// English:
		/// <color=#919191>The pages emit a strange glow... What was this book called?</color>
		/// Japanese:
		/// Chinese:
		/// <color=#919191>书页发出来奇异的光芒……这本书叫什么来着？</color>
		/// Chinese-TW:
		/// <color=#919191>書頁發出來奇異的光芒……這本書叫什麼來著？</color>
		/// </summary>
        public static string BattleDescriptionS_Koakuma_P_R_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Description/S_Koakuma_P_R_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		/// <color=#90EE90>乐曲技能</color>
		/// Chinese-TW:
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Music => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Music");
		/// <summary>
		/// Korean:
		/// 90EE90FF
		/// English:
		/// 90EE90FF
		/// Japanese:
		/// 90EE90FF
		/// Chinese:
		/// 90EE90FF
		/// Chinese-TW:
		/// 90EE90FF
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Music_Color => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Music_Color");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		/// 此类技能擅长治疗和辅助队伍，还会获得额外的<color=#87CEFA>[协奏]</color>增益。
		/// Chinese-TW:
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Music_Desc => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Music_Desc");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		/// <color=#FF4500>剑技技能</color>
		/// Chinese-TW:
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Sword => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Sword");
		/// <summary>
		/// Korean:
		/// FF4500FF
		/// English:
		/// FF4500FF
		/// Japanese:
		/// FF4500FF
		/// Chinese:
		/// FF4500FF
		/// Chinese-TW:
		/// FF4500FF
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Sword_Color => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Sword_Color");
		/// <summary>
		/// Korean:
		/// English:
		/// Japanese:
		/// Chinese:
		/// 此类技能擅长调度放逐牌库中的技能并连段输出，还会消耗<color=#ED8B9A>魔力</color>获得额外的效果。
		/// Chinese-TW:
		/// </summary>
        public static string BattleKeywordKoakuma_Knight_P_Sword_Desc => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_Knight_P_Sword_Desc");
		/// <summary>
		/// Korean:
		/// <color=#4876FF>마법서</color>
		/// English:
		/// <color=#4876FF>MagicBook</color>
		/// Japanese:
		/// <color=#4876FF>魔法の本</color>
		/// Chinese:
		/// <color=#4876FF>魔法书</color>
		/// Chinese-TW:
		/// <color=#4876FF>魔法書</color>
		/// </summary>
        public static string BattleKeywordKoakuma_MagicBook => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_MagicBook");
		/// <summary>
		/// Korean:
		/// 4876FFFF
		/// English:
		/// 4876FFFF
		/// Japanese:
		/// 4876FFFF
		/// Chinese:
		/// 4876FFFF
		/// Chinese-TW:
		/// 4876FFFF
		/// </summary>
        public static string BattleKeywordKoakuma_MagicBook_Color => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_MagicBook_Color");
		/// <summary>
		/// Korean:
		/// 특수 효과가 있는 스킬 종류입니다.
		/// 그 본명을 알게 되면 더 강한 힘을 보여줄 수 있다.
		/// English:
		/// A type of skill with special effects.
		/// Learning its true name unlocks greater power.
		/// Japanese:
		/// 特殊な効果を持つスキルの一種。
		/// 真名を知ることで、より強力な力を発揮する。
		/// Chinese:
		/// 拥有特殊效果的一类技能。
		/// 知晓了它的真名后，可以展现出更强大的力量。
		/// Chinese-TW:
		/// 擁有特殊效果的一類技能。
		/// 知曉了它的真名後，可以展現出更强大的力量。
		/// </summary>
        public static string BattleKeywordKoakuma_MagicBook_Desc => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/Keyword/Koakuma_MagicBook_Desc");
		/// <summary>
		/// Korean:
		/// English:
		/// Discard &a additional skills.
		/// Japanese:
		/// Chinese:
		/// 额外丢弃&a个技能。
		/// Chinese-TW:
		/// 額外丟棄&a個技能。
		/// </summary>
        public static string BattleS_Koakuma_Boss_P_12Waste => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("Battle/S_Koakuma_Boss_P_12/Waste");
		/// <summary>
		/// Korean:
		/// English:
		/// Why are you still resisting……
		/// Japanese:
		/// Chinese:
		/// 为什么还要反抗呢……
		/// Chinese-TW:
		/// 爲什麼還要反抗呢……
		/// </summary>
        public static string BattleDiaKoakumaModeFogDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/FogDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Just obediently hand everything over to me!
		/// Japanese:
		/// Chinese:
		/// 乖乖地把你的一切都交给我就好了！
		/// Chinese-TW:
		/// 乖乖地把你的一切都交給我好了！
		/// </summary>
        public static string BattleDiaKoakumaModeFogDia_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/FogDia_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Careful, she seems corrupted by magic books!
		/// Japanese:
		/// Chinese:
		/// 小心，她看起来像是被魔法书侵蚀了！
		/// Chinese-TW:
		/// 小心，她看起來像是被魔法書侵蝕了！
		/// </summary>
        public static string BattleDiaKoakumaModeFogDia_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/FogDia_2");
		/// <summary>
		/// Korean:
		/// English:
		/// End this quickly!
		/// Japanese:
		/// Chinese:
		/// 速战速决！
		/// Chinese-TW:
		/// 速戰速決！
		/// </summary>
        public static string BattleDiaKoakumaModeFogDia_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/FogDia_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Ah... it's 'me' from another cycle.
		/// Japanese:
		/// Chinese:
		/// 啊……是另一个循环的“我”呢。
		/// Chinese-TW:
		/// 啊……是另一個循環的「我」呢。
		/// </summary>
        public static string BattleDiaKoakumaModeStart_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_0");
		/// <summary>
		/// Korean:
		/// English:
		/// In your timeline, Lady Patchouli is still alive...
		/// Japanese:
		/// Chinese:
		/// 在你的时间线，帕秋莉大人还活着吧……
		/// Chinese-TW:
		/// 在你的時間線，帕秋莉大人還活着吧……
		/// </summary>
        public static string BattleDiaKoakumaModeStart_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_1");
		/// <summary>
		/// Korean:
		/// English:
		/// ——! What does this mean, could it be...
		/// Japanese:
		/// Chinese:
		/// ——！这是什么意思，难道……
		/// Chinese-TW:
		/// ——！這是什麼意思，難道……
		/// </summary>
        public static string BattleDiaKoakumaModeStart_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_2");
		/// <summary>
		/// Korean:
		/// English:
		/// I'm so jealous... jealous enough to go mad...!
		/// Japanese:
		/// Chinese:
		/// 真羡慕你啊……羡慕得简直让人发疯……！
		/// Chinese-TW:
		/// 真羨慕你啊……羨慕得簡直讓人發瘋……！
		/// </summary>
        public static string BattleDiaKoakumaModeStart_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_3");
		/// <summary>
		/// Korean:
		/// English:
		/// ...I'll kill you, replace you, and go to that person's side...!
		/// Japanese:
		/// Chinese:
		/// ……我要杀了你、然后代替你、去那位大人身边……！
		/// Chinese-TW:
		/// ……我要殺了你、然後代替你、去那位大人身邊……！
		/// </summary>
        public static string BattleDiaKoakumaModeStart_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_4");
		/// <summary>
		/// Korean:
		/// English:
		/// Ugh...?!
		/// Japanese:
		/// Chinese:
		/// 咕……？！
		/// Chinese-TW:
		/// 咕……？！
		/// </summary>
        public static string BattleDiaKoakumaModeStart_5 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/KoakumaMode/Start_5");
		/// <summary>
		/// Korean:
		/// English:
		/// No choice... we must retreat now!
		/// Japanese:
		/// Chinese:
		/// 没办法了……现在只能逃了！
		/// Chinese-TW:
		/// 沒辦法了……現在只能逃了！
		/// </summary>
        public static string BattleDiaNormalModeEndDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/EndDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Why are you still here...
		/// Japanese:
		/// Chinese:
		/// 为什么你们还在这里……
		/// Chinese-TW:
		/// 爲什麼你們還在這裡……
		/// </summary>
        public static string BattleDiaNormalModeFogDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/FogDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Get out of my library!
		/// Japanese:
		/// Chinese:
		/// 滚出我的图书馆！
		/// Chinese-TW:
		/// 滾出我的圖書館！
		/// </summary>
        public static string BattleDiaNormalModeFogDia_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/FogDia_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Careful, her condition is clearly abnormal!
		/// Japanese:
		/// Chinese:
		/// 小心，她的状态明显不太对劲！
		/// Chinese-TW:
		/// 小心，她的狀態明顯不太對勁！
		/// </summary>
        public static string BattleDiaNormalModeFogDia_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/FogDia_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Let's end this quickly!
		/// Japanese:
		/// Chinese:
		/// 速战速决吧！
		/// Chinese-TW:
		/// 速戰速決吧！
		/// </summary>
        public static string BattleDiaNormalModeFogDia_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/FogDia_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Now, it ends!
		/// Japanese:
		/// Chinese:
		/// 这下，就要结束了！
		/// Chinese-TW:
		/// 這下，就要結束了！
		/// </summary>
        public static string BattleDiaNormalModeLastHitDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/LastHitDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// ...Humans.
		/// Japanese:
		/// Chinese:
		/// ……是人类啊。
		/// Chinese-TW:
		/// ……是人類啊。
		/// </summary>
        public static string BattleDiaNormalModeStart_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start_0");
		/// <summary>
		/// Korean:
		/// English:
		/// How long has it been since anyone came to this library...
		/// Japanese:
		/// Chinese:
		/// 已经有多久没有人来到过这座图书馆了呢？
		/// Chinese-TW:
		/// 已經有多久沒有人來到過這座圖書館了呢？
		/// </summary>
        public static string BattleDiaNormalModeStart_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start_1");
		/// <summary>
		/// Korean:
		/// English:
		/// I could make tea and entertain you...
		/// Japanese:
		/// Chinese:
		/// 虽然也可以泡杯茶、好好招待招待你们……
		/// Chinese-TW:
		/// 雖然也可以泡杯茶、好好招待招待你們……
		/// </summary>
        public static string BattleDiaNormalModeStart_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start_2");
		/// <summary>
		/// Korean:
		/// English:
		/// ...But sadly, I lost that mood after that person left.
		/// Japanese:
		/// Chinese:
		/// ……但很遗憾，那位大人离开之后我就没有那种心情了。
		/// Chinese-TW:
		/// ……但很遺憾，那位大人離開之後我就沒有那種心情了。
		/// </summary>
        public static string BattleDiaNormalModeStart_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Get out. Don't dirty that person's library...
		/// Japanese:
		/// Chinese:
		/// 快滚吧。不要弄脏那位大人的图书馆……
		/// Chinese-TW:
		/// 快滾吧。不要弄髒那位大人的圖書館……
		/// </summary>
        public static string BattleDiaNormalModeStart_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start_4");
		/// <summary>
		/// Korean:
		/// English:
		/// Why are you still resisting...
		/// Japanese:
		/// Chinese:
		/// 为什么还要反抗呢……
		/// Chinese-TW:
		/// 爲什麼還要反抗呢……
		/// </summary>
        public static string BattleDiaPatchouliModeFogDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/FogDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Stay here obediently and accompany me forever!
		/// Japanese:
		/// Chinese:
		/// 乖乖地留着这里，永远地陪伴着我吧！
		/// Chinese-TW:
		/// 乖乖地留著這裏，永遠地陪伴著我吧！
		/// </summary>
        public static string BattleDiaPatchouliModeFogDia_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/FogDia_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Are you satisfied drowning in false past and non-existent hope forever?
		/// Japanese:
		/// Chinese:
		/// 沉溺于虚假的过去，永远醉倒在不存在的希望之中，这样你就能满足了么？
		/// Chinese-TW:
		/// 沉溺於虛假的過去，永遠醉倒在不存在希望之中，這樣你就能滿足了麼？
		/// </summary>
        public static string BattleDiaPatchouliModeFogDia_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/FogDia_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Though I'm not 'her'... she would surely do the same.
		/// Japanese:
		/// Chinese:
		/// 尽管我不是「她」……但她一定会做同样的事。
		/// Chinese-TW:
		/// 儘管我不是「她」……但她一定會做同樣的事。
		/// </summary>
        public static string BattleDiaPatchouliModeFogDia_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/FogDia_3");
		/// <summary>
		/// Korean:
		/// English:
		/// I'll pull you out of that library! By any means necessary!
		/// Japanese:
		/// Chinese:
		/// 我要把你从那座图书馆里拉出来！不论任何手段！
		/// Chinese-TW:
		/// 我要把你從那座圖書館裏拉出來！不論任何手段！
		/// </summary>
        public static string BattleDiaPatchouliModeFogDia_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/FogDia_4");
		/// <summary>
		/// Korean:
		/// English:
		/// Pa, Patchouli-sama?!... I see, so it's Patchouli-sama from another cycle.
		/// Japanese:
		/// Chinese:
		/// 帕、帕秋莉大人？！……原来如此，是另一个循环的帕秋莉大人吗。
		/// Chinese-TW:
		/// 帕、帕秋莉大人？！……原來如此，是另一個循環的帕秋莉大人嗎。
		/// </summary>
        public static string BattleDiaPatchouliModeStart_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Hm...? What's this 'alien' magical sensation... who are you?
		/// Japanese:
		/// Chinese:
		/// 嗯……？怎么回事，这种“异质”的魔力感……你是谁？
		/// Chinese-TW:
		/// 嗯……？怎麼回事，這種「異質」的魔力感……你是誰？
		/// </summary>
        public static string BattleDiaPatchouliModeStart_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_1");
		/// <summary>
		/// Korean:
		/// English:
		/// In that case... I'll personally make you stay here forever!
		/// Japanese:
		/// Chinese:
		/// 既然如此……那我就只能亲自动手，将您永远留在这里了！
		/// Chinese-TW:
		/// 既然如此……那我就只能親自動手，將您永遠留在這裏了！
		/// </summary>
        public static string BattleDiaPatchouliModeStart_10 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_10");
		/// <summary>
		/// Korean:
		/// English:
		/// Ah, who I am doesn't matter... Lady Patchouli, see, your library, I clean it spotless every day.
		/// Japanese:
		/// Chinese:
		/// 啊啊，我是谁并不重要……帕秋莉大人，看啊，您的图书馆，我每天都打扫得干干净净呢。
		/// Chinese-TW:
		/// 啊啊，我是誰並不重要……帕秋莉大人，看啊，您的圖書館，我每天都打掃得乾乾淨淨呢。
		/// </summary>
        public static string BattleDiaPatchouliModeStart_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_2");
		/// <summary>
		/// Korean:
		/// English:
		/// These magic books are precious like gems to me, I treat them carefully as if serving you...
		/// Japanese:
		/// Chinese:
		/// 这些魔法书对我来说就像宝石一样珍贵，我就像侍奉您一样，仔细地对待她们……
		/// Chinese-TW:
		/// 這些魔法書對我來說就像寶石一樣珍貴，我就像侍奉您一樣，仔細地對待她們……
		/// </summary>
        public static string BattleDiaPatchouliModeStart_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Hmm...
		/// Japanese:
		/// Chinese:
		/// 哼嗯……
		/// Chinese-TW:
		/// 哼嗯……
		/// </summary>
        public static string BattleDiaPatchouliModeStart_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_4");
		/// <summary>
		/// Korean:
		/// English:
		/// ...But this library lacks only the most brilliant, dazzling gem.
		/// Japanese:
		/// Chinese:
		/// ……但是呢，这座图书馆，唯独缺少了最璀璨、最耀眼的那颗宝石。
		/// Chinese-TW:
		/// ……但是呢，這座圖書館，唯獨缺少了最璀璨、最耀眼的那顆寶石。
		/// </summary>
        public static string BattleDiaPatchouliModeStart_5 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_5");
		/// <summary>
		/// Korean:
		/// English:
		/// That's you! Lady Patchouli! Quick, return to this library, forever, stay here with me forever...
		/// Japanese:
		/// Chinese:
		/// 那就是您啊！帕秋莉大人！快，回到这座图书馆吧，永远、永远地和我一起待在这里……
		/// Chinese-TW:
		/// 那就是您啊！帕秋莉大人！快，回到這座圖書館吧，永遠、永遠地和我一起待在這裏……
		/// </summary>
        public static string BattleDiaPatchouliModeStart_6 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_6");
		/// <summary>
		/// Korean:
		/// English:
		/// ...Truly broken. Have you been immersed in these magic books' magic too long? 'Little Demon'
		/// Japanese:
		/// Chinese:
		/// ……果然是坏掉了呢。是浸染在这些魔法书中的魔力太久了吗？「小恶魔」
		/// Chinese-TW:
		/// ……果然是壞掉了呢。是浸染在這些魔法書中的魔力太久了吗？「小惡魔」
		/// </summary>
        public static string BattleDiaPatchouliModeStart_7 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_7");
		/// <summary>
		/// Korean:
		/// English:
		/// Sadly, I cannot linger here again. I choose to advance until reaching knowledge's end.
		/// Japanese:
		/// Chinese:
		/// 很遗憾，我不可能再驻足于此。我会选择前进，直到前往知识的尽头为止。
		/// Chinese-TW:
		/// ……很遺憾，我不可能再駐足於此。我會選擇前進，直到前往知識的盡頭爲止。
		/// </summary>
        public static string BattleDiaPatchouliModeStart_8 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_8");
		/// <summary>
		/// Korean:
		/// English:
		/// Ah, as I thought, as I thought...
		/// Japanese:
		/// Chinese:
		/// 啊啊，果然如此、果然如此……
		/// Chinese-TW:
		/// 啊啊，果然如此、果然如此……
		/// </summary>
        public static string BattleDiaPatchouliModeStart_9 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/PatchouliMode/Start_9");
		/// <summary>
		/// Korean:
		/// English:
		/// Go quickly... as you've sensed, this library is about to collapse...
		/// Japanese:
		/// Chinese:
		/// 快走吧……你们也感觉到了吧，这座图书馆，已经快要倒塌了……
		/// Chinese-TW:
		/// 快走吧……你們也感覺到了吧，這座圖書館，已經快要倒塌了……
		/// </summary>
        public static string BattleDiaTrueEndModeFogDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/FogDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// When the books fall, I will die...
		/// Japanese:
		/// Chinese:
		/// 繁书倒下之时，我就会死……
		/// Chinese-TW:
		/// 繁書倒下之時，我就會死……
		/// </summary>
        public static string BattleDiaTrueEndModeFogDia_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/FogDia_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Lady Patchouli, I... what should we do...
		/// Japanese:
		/// Chinese:
		/// 帕秋莉大人，我……我们该怎么办……
		/// Chinese-TW:
		/// 帕秋莉大人，我……我們該怎麼辦……
		/// </summary>
        public static string BattleDiaTrueEndModeFogDia_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/FogDia_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Take this... you're the key to saving everything!
		/// Japanese:
		/// Chinese:
		/// 拿着这个……你才是能拯救这一切的关键！
		/// Chinese-TW:
		/// 拿著這個……你纔是能拯救這一切的關鍵！
		/// </summary>
        public static string BattleDiaTrueEndModeFogDia_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/FogDia_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Lucy, hold on! Buy enough time for Little Devil!
		/// Japanese:
		/// Chinese:
		/// 露西，坚持住！给小恶魔拖延足够久的时间！
		/// Chinese-TW:
		/// 露西，堅持住！給小惡魔拖延足夠久的時間！
		/// </summary>
        public static string BattleDiaTrueEndModeFogDia_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/FogDia_4");
		/// <summary>
		/// Korean:
		/// English:
		/// Now, is it really ending...
		/// Japanese:
		/// Chinese:
		/// 这下，真的要结束了吗……
		/// Chinese-TW:
		/// 這下，真的要結束了嗎……
		/// </summary>
        public static string BattleDiaTrueEndModeLastHitDia_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/LastHitDia_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Don't give up, 'Little Demon'!
		/// Japanese:
		/// Chinese:
		/// 不要放弃啊，「小恶魔」！
		/// Chinese-TW:
		/// 不要放棄啊，「小惡魔」！
		/// </summary>
        public static string BattleDiaTrueEndModeLastHitDia_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/LastHitDia_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Just a little more... endure this attack, Lucy!
		/// Japanese:
		/// Chinese:
		/// 还差一点点……撑过这次攻击，露西！
		/// Chinese-TW:
		/// 還差一點點……撐過這次攻擊，露西！
		/// </summary>
        public static string BattleDiaTrueEndModeLastHitDia_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/LastHitDia_2");
		/// <summary>
		/// Korean:
		/// English:
		/// Lady Patchouli! Be careful!
		/// Japanese:
		/// Chinese:
		/// 帕秋莉大人！小心！
		/// Chinese-TW:
		/// 帕秋莉大人！小心！
		/// </summary>
        public static string BattleDiaTrueEndModeStart_0 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_0");
		/// <summary>
		/// Korean:
		/// English:
		/// Hmm... are you alright, Little Demon?
		/// Japanese:
		/// Chinese:
		/// 哼嗯……没事吗，小恶魔？
		/// Chinese-TW:
		/// 哼嗯……沒事嗎，小惡魔？
		/// </summary>
        public static string BattleDiaTrueEndModeStart_1 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_1");
		/// <summary>
		/// Korean:
		/// English:
		/// Do you know how I... sob... wuuu...
		/// Japanese:
		/// Chinese:
		/// 您知道吗，我……呜……呜呜呜……
		/// Chinese-TW:
		/// 您知道嗎，我……嗚……嗚嗚嗚……
		/// </summary>
        public static string BattleDiaTrueEndModeStart_10 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_10");
		/// <summary>
		/// Korean:
		/// English:
		/// ...Ah, well...
		/// Japanese:
		/// Chinese:
		/// ……啊，那个……
		/// Chinese-TW:
		/// ……啊，那個……
		/// </summary>
        public static string BattleDiaTrueEndModeStart_11 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_11");
		/// <summary>
		/// Korean:
		/// English:
		/// ...Little Demon, Lady Patchouli. I'm trapped in this library.
		/// Japanese:
		/// Chinese:
		/// ……小恶魔，帕秋莉大人。我被这座图书馆困住了。
		/// Chinese-TW:
		/// ……小惡魔，帕秋莉大人。我被這座圖書館困住了。
		/// </summary>
        public static string BattleDiaTrueEndModeStart_12 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_12");
		/// <summary>
		/// Korean:
		/// English:
		/// Please, kill me. Let me go to my Lady...
		/// Japanese:
		/// Chinese:
		/// 求求你们，请杀了我吧。请让我前往我的那位大人身边……
		/// Chinese-TW:
		/// 求求你們，請殺了我吧。請讓我前往我的那位大人身邊……
		/// </summary>
        public static string BattleDiaTrueEndModeStart_13 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_13");
		/// <summary>
		/// Korean:
		/// English:
		/// I'm fine... but what is this...?
		/// Japanese:
		/// Chinese:
		/// 我没事……但是，这到底是……？
		/// Chinese-TW:
		/// 我沒事……但是，這到底是……？
		/// </summary>
        public static string BattleDiaTrueEndModeStart_2 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_2");
		/// <summary>
		/// Korean:
		/// English:
		/// ...Once, that Lady and I were as close as you two.
		/// Japanese:
		/// Chinese:
		/// ……曾几何时，我和那位大人也像你们一样亲密无间。
		/// Chinese-TW:
		/// ……曾幾何時，我和那位大人也像你們一樣親密無間。
		/// </summary>
        public static string BattleDiaTrueEndModeStart_3 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_3");
		/// <summary>
		/// Korean:
		/// English:
		/// Eh?! 'Me'?!
		/// Japanese:
		/// Chinese:
		/// 欸？！是“我”？！
		/// Chinese-TW:
		/// 欸？！是「我」？！
		/// </summary>
        public static string BattleDiaTrueEndModeStart_4 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_4");
		/// <summary>
		/// Korean:
		/// English:
		/// She's already corrupted by black fog. Probably another cycle's you, like 'that Narhan'.
		/// Japanese:
		/// Chinese:
		/// 她已经被黑雾侵蚀了。恐怕是另一个循环的你吧，就像“那个纳尔汗”一样。
		/// Chinese-TW:
		/// 她已經被黑霧侵蝕了。恐怕是另一個循環的你吧，就像「那個納爾汗」一樣。
		/// </summary>
        public static string BattleDiaTrueEndModeStart_5 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_5");
		/// <summary>
		/// Korean:
		/// English:
		/// Probably... after I unfortunately died in that timeline, she kept absorbing magic from this library's books, becoming an 'alien entity'.
		/// Japanese:
		/// Chinese:
		/// 恐怕……在那个时间线的我不幸离世之后，一直在吸收这座图书馆中魔法书的魔力，成为了“异质的存在”吧。
		/// Chinese-TW:
		/// 恐怕……在那個時間線的我不幸離世之後，一直在吸收這座圖書館中魔法書的魔力，成爲了「異質的存在」吧。
		/// </summary>
        public static string BattleDiaTrueEndModeStart_6 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_6");
		/// <summary>
		/// Korean:
		/// English:
		/// Hahaha... as expected of Lady Patchouli whom I admire, you saw through everything.
		/// Japanese:
		/// Chinese:
		/// 哈哈哈……不愧是我所敬仰的帕秋莉大人，全部都被您看出来了呐。
		/// Chinese-TW:
		/// 哈哈哈……不愧是我所敬仰的帕秋莉大人，全部都被您看出來了吶。
		/// </summary>
        public static string BattleDiaTrueEndModeStart_7 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_7");
		/// <summary>
		/// Korean:
		/// English:
		/// Do you know how many nights I dreamed of you alive like before, only to wake to emptiness and tears...
		/// Japanese:
		/// Chinese:
		/// 您知道吗，多少个夜晚，我梦见您像从前一样活着，醒来后却徒剩空虚和泪水……
		/// Chinese-TW:
		/// 您知道嗎，多少個夜晚，我夢見您像從前一樣活着，醒來後卻徒剩空虛和淚水……
		/// </summary>
        public static string BattleDiaTrueEndModeStart_8 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_8");
		/// <summary>
		/// Korean:
		/// English:
		/// Do you know how many days and nights I carefully cleaned these magic books like before, waiting for someone who wouldn't return...
		/// Japanese:
		/// Chinese:
		/// 您知道吗，多少个日夜，我都像从前一样，仔细地清理着这些魔法书，等待着不存在的人回来……
		/// Chinese-TW:
		/// 您知道嗎，多少個日夜，我都像從前一樣，仔細地清理着這些魔法書，等待着不存在的人回來……
		/// </summary>
        public static string BattleDiaTrueEndModeStart_9 => ModManager.getModInfo("Koakuma").localizationInfo.SystemLocalizationUpdate("BattleDia/TrueEndMode/Start_9");

    }
}