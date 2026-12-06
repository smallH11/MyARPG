# DarkGod 项目指引

## 新会话先读什么

- 项目根目录是本文件所在目录；Unity 工程在 `Client/`，服务端在 `Server/`。
- 回答本项目问题前，先阅读 `docs/PROJECT_OVERVIEW.md`。它记录已梳理的模块、调用关系、协议、数值和已知问题。
- 架构、模块职责、流程和已记录的数值问题，优先使用概览回答，不重复遍历整个项目。
- 具体实现、排错和修改任务，只读取涉及的脚本、配置、场景或预制体；需要时沿调用关系扩大范围。
- 概览是静态快照，不是代码真相的替代品。涉及“当前是否修复”、精确实现或新增改动时，核对相关源码。冲突时以当前源码为准。

## 项目速记

- Unity `2022.3.49f1c1`；内置渲染管线、UGUI、旧输入系统；主角是暗夜刺客。
- `Client/Assets/Scripts/GameRoot.cs` 是客户端入口，常驻并初始化服务、业务系统和玩家数据。
- 客户端服务在 `Client/Assets/Scripts/Service/`；业务在 `System/`；界面在 `UIWindow/`。
- 战斗在 `Client/Assets/Scripts/Battle/`：Manager 总控、Entity 逻辑、FSM 状态、Controller 模型表现。
- `Client/Assets/Resources/ResCfgs/` 的九个 XML 定义地图、怪物、技能、引导、强化、任务和名字。
- `Server/Server/00Common/ServerStart.cs` 是服务端入口；目标 .NET Framework 4.8，使用 MySQL。
- `Server/Server/` 按 Common、Service、System、Cache、DB 分层。
- `Server/Protocal/` 是共享协议源码（目录原名就是 Protocal），目标 netstandard2.0；使用 PESocket 和 protobuf-net。
- 默认服务端 `127.0.0.1:8080`。战斗在客户端计算，服务端处理入场、奖励和存档；未发现实时多人战斗同步实现。

## 阅读和修改约定

- 用中文解释；区分已实现、占位功能、静态发现和运行验证结果。
- 搜索优先限定 `Client/Assets/Scripts`、`Client/Assets/Resources/ResCfgs`、`Server/Server`、`Server/Protocal`。
- 普通业务分析跳过 `Library`、`Temp`、`Logs`、`.vs`、`obj`、`bin`、`Server/packages` 和生成的工程文件；依赖或构建问题再定向检查。
- 同名类在双端重复存在（如 NetSvc、LoginSys、TimerSvc），描述时明确客户端或服务端。
- 修改协议时核对双端处理及序列化字段编号；协议工程会向客户端 Plugins 目录输出程序集，构建可能写入 Unity 资产。
- 改 Unity 资源时保留 `.meta` 和 GUID 引用。改界面字段时核对 GameRoot 场景及对应预制体绑定。
- 数据库凭据不得复制到文档或回复。数据库模式需实际验证；不要把 DBMgr 推断的字段清单当作已验证的建表语句。
- 只做用户要求的变更；已知问题清单不等于用户要求立即修复它们。
- 架构、协议、模块职责、关键配置或已知问题状态改变时，同步更新概览相关章节和日期；避免无关的全量重写。
- 按修改范围验证；纯文档修改检查路径、数据和格式即可。未运行 Unity、服务端、数据库或测试时明确说明，不宣称已通过。
