# Reze - 杀戮尖塔2 Mod

> 杀戮尖塔2 同人Mod | 电锯人角色：蕾塞（炸弹恶魔）

**当前版本：0.1** | 测试包见 [Releases](../../releases)

---

## 简介

看前须知：本模组目前处于测试阶段，卡牌完成度、角色动画、卡图等资源严重不足，仅处于“可勉强游玩”的状态。
蕾塞（Reze）是《电锯人》中的炸弹恶魔 武器人。本Mod将其作为杀戮尖塔2的可玩角色，包含完整的卡牌、遗物、药水和能力系统。

### 核心机制

- **炸弹（Bomb）**：挂在敌人身上的可叠加Debuff，在玩家回合开始时引爆造成生命流失
- **炸弹恶魔化**：无限持续的变身状态，触发轰炸显形（+轰炸/+身份暴露）
- **引爆（Detonate）**：自定义关键词，触发目标身上所有炸弹造成等量伤害

---

## 内容概览

### 卡牌（34张）

| 稀有度 | 数量 | 说明 |
|--------|------|------|
| Basic | 5 | 打击、防御、小炸弹、拉下拉环、逃脱 |
| Common | 10 | 炸弹拳、嘭！、连锁反应、定时炸弹等 |
| Uncommon | 8 | 苏式锁喉、引线随风拉开、二番战等 |
| Rare | 6 | 核弹、风雨为仆、兵器形态、无名氏等 |
| Ancient | 2 | 此生再无悲喜、炸弹恶魔的心脏 |
| Status/Token | 3 | 快跑！、战争兵器 |

### 遗物（6个）

| 稀有度 | 遗物 |
|--------|------|
| Starter | 炸弹启动器 |
| Common | 雏菊花 |
| Uncommon | 恶魔之舌、未来恶魔 |
| Rare | 波奇塔 |
| Ancient | 爆亡吾身 |

### 药水（3个）

| 稀有度 | 药水 |
|--------|------|
| Common | 炸弹药水 |
| Uncommon | 热咖啡、眷属血药 |

### 能力（11个）

炸弹、炸弹恶魔化、轰炸、身份暴露、城市里的老鼠、烟火大会、过饱和轰炸、兵器形态、天使锁定、风雨为仆、炸弹恶魔的心脏

---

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

### 项目结构

```
Reze/
├── Scripts/
│   ├── Entry.cs              # Mod入口
│   ├── Characters/Reze.cs    # 角色定义
│   ├── Cards/                # 34张卡牌
│   ├── Powers/               # 11个能力
│   ├── Relics/               # 6个遗物
│   ├── Potions/              # 3个药水
│   ├── Keywords/             # 引爆关键词
│   ├── Singletons/           # 引爆触发器
│   └── Pools/                # 内容池
├── Reze/
│   ├── images/               # 图片资源
│   ├── localization/
│   │   ├── zhs/              # 中文本地化
│   │   └── en/               # 英文本地化
│   └── scenes/               # Godot场景
├── proposal.md               # 设计文档
└── Reze.csproj               # 项目文件
```

---

## 待完成

- [ ] 支配药水（需修改引擎）
- [ ] 卡图/遗物图标/能力图标/药水图标
- [ ] 音效（可选）
- [ ] 数值平衡测试

---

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