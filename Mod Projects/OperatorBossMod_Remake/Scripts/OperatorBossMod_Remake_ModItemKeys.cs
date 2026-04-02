using ChronoArkMod;
namespace OperatorBossMod_Remake
{
    public static class ModItemKeys
    {
        public static string EnemyQueue_Operator_Queue = "Operator_Queue";
        public static string EnemyQueue_Operator_Queue_Phase3Ex = "Operator_Queue_Phase3Ex";
		/// <summary>
		/// 操纵者
		/// </summary>
        public static string Enemy_Boss_Operator = "Boss_Operator";
		/// <summary>
		/// 封闭空间
		/// 正在操纵者内部进行战斗，不会受到其他角色的治疗效果, 只能对惩罚系统造成伤害。
		/// 每回合使用第一个技能时，返还其消耗的费用。
		/// 当前状态：&a
		/// </summary>
        public static string Buff_B_Operator_Phase3 = "B_Operator_Phase3";
		/// <summary>
		/// 击杀奖励：最大法力值增加
		/// 击杀奖励：本次战斗期间最大法力值增加1点。
		/// </summary>
        public static string Buff_B_Operator_TimeCore_0 = "B_Operator_TimeCore_0";
		/// <summary>
		/// 击杀奖励：摧毁核心技能
		/// 击杀奖励：摧毁核心技能。
		/// </summary>
        public static string Buff_B_Operator_TimeCore_1 = "B_Operator_TimeCore_1";
		/// <summary>
		/// 增加最大法力值
		/// 每回合可用最大法力值增加。
		/// </summary>
        public static string Buff_B_Operator_TimeCore_Lucy = "B_Operator_TimeCore_Lucy";
		/// <summary>
		/// 计算五阶段死了的时空核心。
		/// 五阶段击杀计数
		/// </summary>
        public static string Buff_B_Operator_TimeCore_Lucy_1 = "B_Operator_TimeCore_Lucy_1";
		/// <summary>
		/// 机械共生体
		/// 优先攻击生命最高的角色。
		/// 死亡时对生命最高的角色造成50点痛苦伤害，回复3点法力值，从3个临时遗物中选择1个获得。
		/// 造成伤害时，目标每持有一个病毒状态，造成的伤害减少50%。
		/// （当前目标为：&target）
		/// </summary>
        public static string Buff_B_Operator_TimeCore_P = "B_Operator_TimeCore_P";
		/// <summary>
		/// 殊死搏斗
		/// 所有角色、怪物的攻击力提升20%。
		/// </summary>
        public static string Buff_B_Operator_Turbulence_1 = "B_Operator_Turbulence_1";
		/// <summary>
		/// 攻击力上升
		/// </summary>
        public static string Buff_B_Operator_Turbulence_1_0 = "B_Operator_Turbulence_1_0";
		/// <summary>
		/// 时间膨胀
		/// 时间停滞减益变为使用3次等待机会后解除。
		/// </summary>
        public static string Buff_B_Operator_Turbulence_2 = "B_Operator_Turbulence_2";
		/// <summary>
		/// 同心合力
		/// 所有角色、怪物无法闪避。
		/// 点击该增益时，按顺序查看牌库中剩余的所有技能。
		/// </summary>
        public static string Buff_B_Operator_Turbulence_3 = "B_Operator_Turbulence_3";
		/// <summary>
		/// 直面未来
		/// 每回合等待、交换次数+1。
		/// </summary>
        public static string Buff_B_Operator_Turbulence_4 = "B_Operator_Turbulence_4";
		/// <summary>
		/// 机械生命体-惩罚系统
		/// </summary>
        public static string Enemy_Operator_Phase3Ex_Inside = "Operator_Phase3Ex_Inside";
		/// <summary>
		/// 机械生命体-狩猎系统
		/// </summary>
        public static string Enemy_Operator_Phase3Ex_Outside = "Operator_Phase3Ex_Outside";
		/// <summary>
		/// 封闭空间
		/// 受到来自封闭空间外的角色的物理伤害时，使其减少至0。
		/// 自身离场时，解除封闭空间状态。
		/// 封闭空间内的角色无法战斗时自毁。
		/// </summary>
        public static string Buff_P_Operator_Phase3Ex = "P_Operator_Phase3Ex";
		/// <summary>
		/// 机械生命体
		/// 回合结束时增加20%攻击力，并吸取封闭空间内角色5点生命值
		/// </summary>
        public static string Buff_B_Operator_Phase3Ex_Inside = "B_Operator_Phase3Ex_Inside";
		/// <summary>
		/// 机械生命体
		/// 回合结束时增加20%攻击力，并吸取每个封闭空间外的角色5点生命值
		/// </summary>
        public static string Buff_B_Operator_Phase3Ex_Outside = "B_Operator_Phase3Ex_Outside";
		/// <summary>
		/// 操纵者右前支撑柱
		/// </summary>
        public static string Enemy_Operator_Pillar_0 = "Operator_Pillar_0";
		/// <summary>
		/// 操纵者左前支撑柱
		/// </summary>
        public static string Enemy_Operator_Pillar_1 = "Operator_Pillar_1";
		/// <summary>
		/// 操纵者左后支撑柱
		/// </summary>
        public static string Enemy_Operator_Pillar_2 = "Operator_Pillar_2";
		/// <summary>
		/// 操纵者右后支撑柱
		/// </summary>
        public static string Enemy_Operator_Pillar_3 = "Operator_Pillar_3";
		/// <summary>
		/// 时空核心
		/// </summary>
        public static string Enemy_Operator_TimeCore = "Operator_TimeCore";
		/// <summary>
		/// 时间跳跃
		/// 每当同一个角色连续从手中打出非0费技能时，增加1层时间停止模块。
		/// 每层提升中枢10%防御力。达到6层时，对所有角色添加一个无法抵抗的时间停滞并解除时间停止模块。
		/// 每回合开始时，该状态增加1层。
		/// </summary>
        public static string Buff_P_Operator_0 = "P_Operator_0";
		/// <summary>
		/// 时间停止模块
		/// 达到6层时，对所有角色添加一个无法抵抗的时间停滞并解除时间停止模块。
		/// </summary>
        public static string Buff_B_Operator_P_0_Boss = "B_Operator_P_0_Boss";
		/// <summary>
		/// 时间跳跃
		/// 打出非0费技能时增加1层时间停止模块。
		/// </summary>
        public static string Buff_B_Operator_P_0_Hint = "B_Operator_P_0_Hint";
		/// <summary>
		/// 时间停滞
		/// 无法行动。
		/// 使用2次等待机会后解除。还需要使用&a次
		/// </summary>
        public static string Buff_B_Operator_P_0_Control = "B_Operator_P_0_Control";
		/// <summary>
		/// 清算
		/// 每回合开始时，清算病毒。
		/// </summary>
        public static string Buff_P_Operator_1 = "P_Operator_1";
		/// <summary>
		/// α病毒
		/// 回合结束时将该状态复制至最后从手中打出技能的角色: &target。 
		/// </summary>
        public static string Buff_B_Operator_P_1_Alpha_Boss = "B_Operator_P_1_Alpha_Boss";
		/// <summary>
		/// α病毒
		/// 回合开始时将被清算。
		/// </summary>
        public static string Buff_B_Operator_P_1_Alpha = "B_Operator_P_1_Alpha";
		/// <summary>
		/// α病毒（未激活）
		/// 回合结束时将获得α病毒。
		/// </summary>
        public static string Buff_B_Operator_P_1_Alpha_Ally = "B_Operator_P_1_Alpha_Ally";
		/// <summary>
		/// β病毒
		/// 回合结束时将该状态复制至手牌在最底部的角色: &target。 
		/// </summary>
        public static string Buff_B_Operator_P_1_Beta_Boss = "B_Operator_P_1_Beta_Boss";
		/// <summary>
		/// β病毒
		/// 回合开始时将被清算。
		/// </summary>
        public static string Buff_B_Operator_P_1_Beta = "B_Operator_P_1_Beta";
		/// <summary>
		/// β病毒（未激活）
		/// 回合结束时将获得β病毒。
		/// </summary>
        public static string Buff_B_Operator_P_1_Beta_Ally = "B_Operator_P_1_Beta_Ally";
		/// <summary>
		/// γ病毒
		/// 回合结束时将该状态复制至本回合最先打出手中技能最多的角色：
		/// &target
		/// </summary>
        public static string Buff_B_Operator_P_1_Gamma_Boss = "B_Operator_P_1_Gamma_Boss";
		/// <summary>
		/// γ病毒
		/// 回合开始时将被清算。
		/// </summary>
        public static string Buff_B_Operator_P_1_Gamma = "B_Operator_P_1_Gamma";
		/// <summary>
		/// γ病毒（未激活）
		/// 回合结束时将获得γ病毒。
		/// </summary>
        public static string Buff_B_Operator_P_1_Gamma_Ally = "B_Operator_P_1_Gamma_Ally";
		/// <summary>
		/// 最后的审判
		/// 所有的病毒都不会消失。（仍然可被杀毒消除）
		/// </summary>
        public static string Buff_P_Operator_2 = "P_Operator_2";
		/// <summary>
		/// 限制解除
		/// 每回合开始，操纵者对一个未拥有时间停止状态的角色释放时间停止。
		/// </summary>
        public static string Buff_P_Operator_3 = "P_Operator_3";
		/// <summary>
		/// 机械共生体
		/// 当其他支撑柱存在时无敌。
		/// 支撑柱被施加干扰减益后，同时向操纵者施加该减益。
		/// </summary>
        public static string Buff_P_Operator_Pillar_main = "P_Operator_Pillar_main";
		/// <summary>
		/// 机械共生体
		/// 死亡后会返回操纵者主体。
		/// 回合结束时受到痛苦伤害，伤害量等于自身持有的减益的每回合伤害量。
		/// </summary>
        public static string Buff_P_Operator_Pillar_0 = "P_Operator_Pillar_0";
		/// <summary>
		/// 机械共生体
		/// 右前支撑柱存在时无敌且无法被选为技能目标，死亡后会返回操纵者主体。
		/// 回合结束时受到痛苦伤害，伤害量等于自身持有的减益的每回合伤害量。
		/// </summary>
        public static string Buff_P_Operator_Pillar_1 = "P_Operator_Pillar_1";
		/// <summary>
		/// 机械共生体
		/// 左前支撑柱存在时无敌且无法被选为技能目标，死亡后会返回操纵者主体。
		/// 回合结束时受到痛苦伤害，伤害量等于自身持有的减益的每回合伤害量。
		/// </summary>
        public static string Buff_P_Operator_Pillar_2 = "P_Operator_Pillar_2";
		/// <summary>
		/// 机械共生体
		/// 左后支撑柱存在时无敌且无法被选为技能目标，死亡后会返回操纵者主体。
		/// 回合结束时受到痛苦伤害，伤害量等于自身持有的减益的每回合伤害量。
		/// </summary>
        public static string Buff_P_Operator_Pillar_3 = "P_Operator_Pillar_3";
		/// <summary>
		/// 时间停止
		/// </summary>
        public static string Skill_S_Operator_FinalControl = "S_Operator_FinalControl";
        public static string SkillEffect_SE_Operator_FinalControl = "SE_Operator_FinalControl";
		/// <summary>
		/// 时间停止
		/// 无法行动
		/// </summary>
        public static string Buff_B_Operator_FinalControl = "B_Operator_FinalControl";
		/// <summary>
		/// 杀毒
		/// 清除所选目标的所有αβγ病毒。
		/// 回合开始时，从弃牌堆、抽牌堆抽取此技能。
		/// 还能使用&a次
		/// </summary>
        public static string Skill_S_Operator_Lucy_0 = "S_Operator_Lucy_0";
		/// <summary>
		/// 夺取控制权
		/// 必定成功，使机械中枢进入代码错误状态直到回合结束。
		/// <color=#919191>我来阻止它。</color>
		/// </summary>
        public static string Skill_S_Operator_Lucy_1 = "S_Operator_Lucy_1";
		/// <summary>
		/// 代码错误
		/// 无法行动。
		/// 回合结束时解除。
		/// </summary>
        public static string Buff_B_Operator_Lucy_1 = "B_Operator_Lucy_1";
		/// <summary>
		/// 入侵核心
		/// 场上有时空核心、狩猎系统或惩罚系统存在时无法使用。
		/// 每回合开始时，从弃牌堆、抽牌堆抽取此技能。
		/// 使用时召唤1个时空核心。
		/// 击杀奖励：本次战斗期间最大法力值增加1点。
		/// 只要该技能存在于弃牌堆、抽牌堆或手牌中，每回合结束时，黑雾回合额外推进1回合。
		/// <color=#919191>阻止黑雾到来，拖延时间模块的启动速度。</color>
		/// </summary>
        public static string Skill_S_Operator_Lucy_TimeCore_0 = "S_Operator_Lucy_TimeCore_0";
		/// <summary>
		/// 入侵核心
		/// 场上有时空核心、狩猎系统或惩罚系统存在时无法使用。
		/// 每回合开始时，从弃牌堆、抽牌堆抽取此技能。
		/// 使用时召唤2个时空核心。
		/// 击杀奖励：摧毁核心技能。
		/// 只要该技能存在于弃牌堆、抽牌堆或手牌中，每回合结束时，黑雾回合额外推进1回合。
		/// <color=#919191>这是重要的核心部分，破坏掉它们。</color>
		/// </summary>
        public static string Skill_S_Operator_Lucy_TimeCore_1 = "S_Operator_Lucy_TimeCore_1";
		/// <summary>
		/// 死亡射线
		/// </summary>
        public static string Skill_S_Operator_Phase1_0 = "S_Operator_Phase1_0";
        public static string SkillEffect_SE_Operator_Phase1_0 = "SE_Operator_Phase1_0";
		/// <summary>
		/// 惧怕射线
		/// </summary>
        public static string Buff_B_Operator_Phase1_0 = "B_Operator_Phase1_0";
		/// <summary>
		/// 死亡射线
		/// </summary>
        public static string Skill_S_Operator_Phase1_0_Double = "S_Operator_Phase1_0_Double";
		/// <summary>
		/// 死亡射线
		/// </summary>
        public static string Skill_S_Operator_TimeCore_0 = "S_Operator_TimeCore_0";
		/// <summary>
		/// 时空审判
		/// </summary>
        public static string Skill_S_Operator_Phase1_1 = "S_Operator_Phase1_1";
        public static string SkillEffect_SE_Operator_Phase1_1 = "SE_Operator_Phase1_1";
		/// <summary>
		/// 时空审判
		/// </summary>
        public static string Skill_S_Operator_TimeCore_1 = "S_Operator_TimeCore_1";
		/// <summary>
		/// 吸入主体
		/// </summary>
        public static string Skill_S_Operator_Phase3 = "S_Operator_Phase3";
		/// <summary>
		/// 生成2个该角色的技能，该角色进入封闭空间
		/// </summary>
        public static string Skill_S_Operator_Phase3_Choice = "S_Operator_Phase3_Choice";
		/// <summary>
		/// 劈砍
		/// </summary>
        public static string Skill_S_Operator_Phase3Ex_Inside = "S_Operator_Phase3Ex_Inside";
        public static string SkillEffect_SE_Operator_Phase3Ex_Inside = "SE_Operator_Phase3Ex_Inside";
		/// <summary>
		/// 横扫
		/// </summary>
        public static string Skill_S_Operator_Phase3Ex_Outside = "S_Operator_Phase3Ex_Outside";
        public static string SkillEffect_SE_Operator_Phase3Ex_Outside = "SE_Operator_Phase3Ex_Outside";
		/// <summary>
		/// 划痕
		/// </summary>
        public static string Buff_B_Operator_Phase3Ex_T = "B_Operator_Phase3Ex_T";
		/// <summary>
		/// 时空潜行
		/// </summary>
        public static string Skill_S_Operator_Phase5Half = "S_Operator_Phase5Half";
        public static string SkillEffect_SE_Operator_Phase5Half = "SE_Operator_Phase5Half";
		/// <summary>
		/// 时空潜行
		/// 无法行动。
		/// 使用10次等待机会后解除。还需要使用&a次
		/// </summary>
        public static string Buff_B_Operator_Phase5Half = "B_Operator_Phase5Half";
		/// <summary>
		/// 时空震动
		/// </summary>
        public static string Skill_S_Operator_PhaseChange = "S_Operator_PhaseChange";
        public static string SkillEffect_SE_Operator_PhaseChange = "SE_Operator_PhaseChange";
		/// <summary>
		/// 模块读取
		/// </summary>
        public static string Skill_S_Operator_PhaseChange_New = "S_Operator_PhaseChange_New";
        public static string SkillEffect_SE_Operator_PhaseChange_New_T = "SE_Operator_PhaseChange_New_T";
        public static string SkillEffect_SE_Operator_PhaseChange_New_S = "SE_Operator_PhaseChange_New_S";
		/// <summary>
		/// 时光回溯
		/// 将所有角色、怪物的生命值回复至上限。
		/// 从放逐牌库中，将所有带有一次性的非露西技能洗入抽牌堆。
		/// </summary>
        public static string Skill_S_Operator_Turbulence_0 = "S_Operator_Turbulence_0";
		/// <summary>
		/// 殊死搏斗
		/// 给予所有角色、怪物攻击力提升20%的增益。
		/// </summary>
        public static string Skill_S_Operator_Turbulence_1 = "S_Operator_Turbulence_1";
		/// <summary>
		/// 时间膨胀
		/// 从3个临时遗物中选择1个获得，重复3次。
		/// 将时间停滞减益变为使用3次等待机会后解除。
		/// </summary>
        public static string Skill_S_Operator_Turbulence_2 = "S_Operator_Turbulence_2";
		/// <summary>
		/// 同心合力
		/// 所有角色、怪物将无法闪避。
		/// 牌库将对你可见。（点击露西身上的增益时，按顺序查看牌库中剩余的所有技能。）
		/// </summary>
        public static string Skill_S_Operator_Turbulence_3 = "S_Operator_Turbulence_3";
		/// <summary>
		/// 直面未来
		/// 所有怪物获得防御力提升20%，受到的痛苦伤害减少20%的增益。
		/// 每回合开始时，获得1次等待次数与交换次数。
		/// </summary>
        public static string Skill_S_Operator_Turbulence_4 = "S_Operator_Turbulence_4";
		/// <summary>
		/// 成为光
		/// 觉醒并击败操纵者，获得本场战斗的胜利。
		/// </summary>
        public static string Skill_S_Operator_Turbulence_Ex = "S_Operator_Turbulence_Ex";
		/// <summary>
		/// 防御力增加
		/// </summary>
        public static string Buff_B_Operator_Turbulence_4_0 = "B_Operator_Turbulence_4_0";

    }

    public static class ModLocalization
    {

    }
}