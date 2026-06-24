# Reze - 杀戮尖塔2 Mod

> 杀戮尖塔2 同人Mod | 电锯人角色：蕾塞（炸弹恶魔）

**当前版本：0.2** | 测试包见 [Releases](../../releases)

---

## 简介

看前须知：本模组目前处于测试阶段，角色动画、卡图等资源尚未完成。
本Mod将蕾塞作为杀戮尖塔2的可玩角色，包含完整的卡牌（90张卡）、遗物、药水和能力系统。


### 角色概述
蕾塞（Reze）是《电锯人》中的炸弹恶魔 武器人,为了寻找电锯的心脏，前来尖塔。

### 核心机制

#### 炸弹（Bomb）- Debuff
- 在**玩家回合开始时**触发，对持有者造成等同于层数的**生命流失**，触发后**立即移除**（一次性效果）。
- 类似毒的机制，但语义为"炸弹爆炸"

#### 炸弹恶魔化（BombDemonPower）- Buff
- **无限持续**的变身状态，通过卡牌主动进入/退出。
- 每回合开始时：给予自身4层**轰炸**

#### 轰炸（Bombardment）- Buff
- 通过卡牌给予的炸弹层数**额外提高**等同于层数的值
- 离开炸弹恶魔化时自动移除

#### 伪装（Disguise）- 新机制
- 通过初始遗物**精心伪装**追踪，跨战斗保留
- 回合结束时，若处于炸弹恶魔化，伪装层数+1
- 伪装>16：获得**低血**能力
- 伪装>=19：获得预警debuff
- 伪装>=20：直接死亡
- 可在营火清空所有伪装层数

#### 引爆（Detonate）- 关键词
- 触发目标身上的炸弹，造成等同于被引爆炸弹层数的伤害
- 引爆后**炸弹消失**（层数移除）
- 伤害类型：攻击伤害（可被格挡）


#### 心选（HeartSelect）- 关键词
- 回合开始时，若在抽牌堆中，将其放入手牌。

#### 多面（Multifacet）- 关键词
- 本回合每打出过一种不同类型的牌（Attack/Skill/Power），此牌效果+X
- 通过 MultifacetSingleton 追踪本回合打出的不同卡牌类型数量
- 卡牌在 OnPlay 中读取 `MultifacetSingleton.GetPlayedTypeCount(Owner)` 计算加成

#### 低血（LowHealth）- Debuff
- 不可叠加（Single类型）
- 回合开始时，能量**-1**

#### 热浪（HeatWave）- Debuff
- 可叠加（Counter类型）
- 目标造成伤害**-30%**
- 角色回合开始时，若敌方热浪层数**>=3**，使其**晕眩**并清除所有层数

---


### 卡牌实现

具体的卡牌设计可以查看RezeCardList.md.


## 安装方法

1. 前置要求：安装RitsuLib相关依赖库（详情见下方依赖）
2. 从 [Releases](../../releases) 下载最新测试包（Reze.dll和Reze.pck）
3. 将 `Reze` 文件夹和其依赖库放到 `Slay the Spire 2/mods/` 目录
4. 启动游戏，在角色选择界面选择蕾塞

### 依赖

- [STS2RitsuLib](https://github.com/ritsulib/STS2RitsuLib) - Modding框架（需预先安装）

---

## 开发

### 构建

 1. 克隆仓库
1. 使用 Godot 4.5 + .NET 打开项目
2. 构建 C# 项目（Ctrl+Shift+B）
3. 导出 PCK + DLL，放入游戏Mods目录



## 特别感谢

- [电锯人](https://chainsawman.dog/) - 角色来源
- [STS2RitsuLib](https://github.com/ritsulib/STS2RitsuLib) - 提供精致且勤奋更新的Modding框架
- AI辅助的图像生成和文本批量处理
-每一个愿意测试的UU

## 许可证

本项目仅供学习交流使用，相关游戏素材版权归 [Mega Crit Games](https://www.megacrit.com/) 所有。

---

## AI声明

本项目使用AI辅助开发，经由人工审查和AI复查修复bug。