# DarkGod 项目知识概览

最后核对日期：2026-12-08（Asia/Shanghai；本次更新 BattleEnd_Wnd 结算界面；相机性能记录为 12 月 7 日，玩家控制记录为 12 月 6 日）。

本文件用于给新会话提供项目背景，避免重复全量读取。来源是本地源码、Unity 场景与预制体的序列化信息、ProjectSettings、工程文件和九个 XML 配置。已梳理客户端 53 个业务脚本、服务端 18 个 C# 文件（含 AssemblyInfo）、共享协议 2 个源文件以及 SVN 编辑器工具。第三方 DLL 未反编译，模型、贴图、音视频未逐项视觉或听觉验证；未启动 Unity、服务端或数据库，未编译和执行测试。下文的行为描述是静态代码结论，不代表功能已端到端验收。

所有代码路径均相对于项目根目录。修改、定位 Bug 或确认现状时，应按本文件的路径核对相关源码。

2026-12-06 已对新的玩家输入和相机链执行 Unity Play 模式冒烟验证，使用内存测试数据覆盖主城 `SceneMainCity 1` 与实际副本 `DemoScene_01`；详细通过项与未验证项见 [PLAYER_CONTROLS.md](PLAYER_CONTROLS.md)。其余模块仍按上述静态快照解读。

## 1. 项目定位与技术栈

DarkGod 是含联网账号和养成存档的 3D ARPG：登录/自动注册 → 命名 → 主城引导与养成 → 选择副本 → 本地战斗 → 服务端结算 → 返回主城。

| 项目 | 当前事实 | 来源 |
| --- | --- | --- |
| Unity | 2022.3.49f1c1 | Client/ProjectSettings/ProjectVersion.txt |
| 渲染 | 内置管线，m_CustomRenderPipeline 为 0 | Client/ProjectSettings/GraphicsSettings.asset |
| 界面/输入 | UGUI、InputSystemUIInputModule、Input System 1.11.2，activeInputHandler=1 | PlayerInputController、UIWindow、ProjectSettings.asset |
| 世界相机 | Cinemachine 2.10.7，运行时创建 FreeLook、Brain 与碰撞避障，角色生成时重绑 | Service/ThirdPersonCameraController.cs |
| 导航 | 主城 NavMeshAgent；手动移动 CharacterController | MainCitySys、Controller |
| 资源 | Resources.Load、场景异步加载、字典缓存 | Service/ResSvc.cs |
| 服务端 | C# 控制台，.NET Framework 4.8 | Server/Server/Server.csproj |
| 协议库 | .NET Standard 2.0，PESocket + protobuf-net | Server/Protocal/PEProtocal.csproj |
| 存储 | MySql.Data，account 表，参数化 SQL | Server/Server/04DB/DBMgr.cs |
| 网络地址 | 127.0.0.1:8080 | Server/Protocal/GameMsg.cs，SrvCfg |

关键 Unity 包：Input System 1.11.2、Cinemachine 2.10.7、AI Navigation 1.1.7、UGUI 1.0.0、TextMeshPro 3.0.7、Timeline 1.7.6、Visual Scripting 1.9.4、Memory Profiler 1.2.0。当前窗口代码主要使用 UnityEngine.UI.Text。输入与相机改造的操作说明及运行记录见 [PLAYER_CONTROLS.md](PLAYER_CONTROLS.md)。

没有发现实时玩家位置/战斗同步、房间或服务器战斗模拟模块。联网主要覆盖账号、主城养成、聊天、任务、体力和副本准入/结算。

## 2. 目录与场景

2026-12-07 通过 Unity MCP 修复 `Client/Assets/Scenes/SceneLogin1.unity` 的相机渲染路径：该场景原相机继承项目设置，实际为 Forward；`Grasslands Demo` 相机则显式使用 DeferredShading。同一 SceneLogin1 机位运行时切换为 DeferredShading 并关闭 MSAA，180 帧平均耗时由 70.17ms 降至 26.60ms，绘制调用快照由约 8,221 降至 1,547；证明相机渲染配置是主要性能差异来源。已将这两项相机设置保存到场景，未修改全局画质、场景物体和相机位置。重新加载后在编辑器前台、1920×1080、Ultra、VSync=1 下采样 600 帧，平均 20.97ms（47.7 FPS），中位数 20.74ms，P95 23.35ms，采样期间错误与警告均为 0。初始对比与前台复测的编辑器焦点状态不同，因此最终 47.7 FPS 不作为严格同条件提升倍数；独立构建及其他硬件尚未验证。Deferred 不使用 MSAA，细边缘抗锯齿和部分材质光照观感可能变化，已检查前后截图，主要场景内容完整。运行采样和截图位于本地 `Client/Library/PerformanceChecks/`（非版本控制资产）。

同日复查“再次掉到 10 FPS”：场景相机仍为 Deferred，游戏绘制调用约 1,550，但编辑器 Scene 视图处于 2D 正交模式，其相机实际回退到 Forward，远裁剪约 1,126,158，机位约 (1000.62, 321.77, -1120.77)。Game 与该 Scene 视图同时显示时 180 帧平均 85.59ms；仅最大化 Game 后平均 10.65ms；恢复分屏又回到 85.59ms 左右；保持 Game 窗口原尺寸、仅用 Animator 标签遮住 Scene 后平均 11.98ms。由此确认该编辑器布局的额外 Scene 渲染是此次降速的关键因素，而非 Deferred 场景配置失效。驱动曾出现功耗/软件温控降频标记，但后续并不持续，不能据此认定为根因。排查时曾将本机 Game 窗口运行行为设置为 `PlayMaximized`，随后按用户要求恢复为 `PlayFocused`，由用户自行手动最大化；该项属于本地编辑器布局设置，不是游戏源码或全局画质改动。从 GameRoot 完整启动至 SceneLogin1，验证自动最大化生效，在 1920×1080、Ultra 下采样 600 帧平均 11.91ms（约 84 FPS），P95 13.39ms，无错误或警告；编辑器帧率不等同于独立构建帧率。若手动退出最大化并同时显示原来的大范围 2D Scene 视图，低帧率仍可复现。

```text
Client/
  Assets/Scripts/           自有客户端代码
    Common/                基类、配置模型、常量、事件工具
    Service/               网络、资源、音频、计时
    Net/                   ClientSession
    System/                LoginSys、MainCitySys、FubenSys、BattleSys
    UIWindow/              窗口和血条组件
    Battle/                Manager、Entity、FSM、Controller
  Assets/Resources/        运行期资源及 ResCfgs
  Assets/Scenes/           GameRoot、登录、主城、副本、Test
  Assets/Compond/          场景、角色、动画、材质、Shader 等素材
  Assets/Plugins/          网络/协议 DLL、SVN 编辑器工具
  Packages/                Unity 包清单
  ProjectSettings/         Unity 项目设置
Server/
  Server/00Common/         启动与全局初始化
  Server/01Service/        NetSvc、CfgSvc、TimerSvc
  Server/02System/         八个服务端业务系统
  Server/03Cache/          在线账号和玩家缓存
  Server/04DB/             MySQL 访问
  Protocal/               GameMsg、PECommon、协议工程
  Libs/                   PESocket、protobuf-net、MySQL 驱动等 DLL
  packages/               NuGet 依赖文件
```

构建场景顺序来自 `Client/ProjectSettings/EditorBuildSettings.asset`：

| 顺序 | 场景 | 自有脚本绑定及职责 |
| --- | --- | --- |
| 0 | GameRoot.unity | GameRoot、全部服务和四个业务系统，以及各窗口；常驻启动场景 |
| 1 | SceneLogin.unity | LoopDragonAnim；登录场景的龙动画循环 |
| 2 | SceneMainCity.unity | MainCityMap；NPC 目标点数组 |
| 3 | SceneOrge.unity | MapMgr、TriggerData；触发波次 2 和 3 |
| 未加入构建 | Test.unity | 未在该场景直接识别到自有脚本引用 |

当前 PathDefine 使用 `GirlCity.prefab` 和 `GirlBattle.prefab`，两者绑定 PlayerController；实际主城为 `SceneMainCity 1`，当前副本为 `Assets/StylizedNatureBundle/Demo/Scenes/DemoScene_01.unity`（map.xml 的 10001）。上表保留构建列表中的原有场景；不要据旧场景名定位本次玩家改造。`MonsterSoldier_1.prefab` 和 `MonsterBoss_1.prefab` 绑定 MonsterController。

2026-12-06 已通过 Unity MCP 在 `Test` 场景的 GirlBattle 上验证跳跃动画：`CombatGirls_GreatSword/Animations/Normal/Warrior@Jump.FBX` 使用自身骨架生成 Humanoid Avatar，不能复制女孩模型的 Avatar（骨架参考姿态不同）。跳跃的根旋转和位移烘焙到姿态，适配当前 `applyRootMotion=false`。`GreatSword_Controller` 的 `Jump` Trigger 进入 Jump，约 1.67 秒播放完成后返回 Idle；可调用 `animator.SetTrigger("Jump")`。已在 Play 模式验证进入、腾空、落地和返回待机，并检查截图及控制台；本次未添加跳跃按键或角色碰撞体的物理跳跃。

同日将 Jump 状态绑定到派生的 `Animations/Normal/GS_Jump.anim`：以上述 FBX 的起跳、落地和腿部动作为基础，使用 GS_Idle 的握剑姿态，在 GirlBattle 骨架上以 60fps 烘焙 `root/add_weapon_r` 的跟手位置和旋转；原 FBX 保留为源动画。首尾姿态平滑回归 GS_Idle，进入混合 0.18 秒，落地后在归一化时间 0.88 开始以 0.22 秒混合返回 Idle。Play 模式覆盖四个待机相位的触发及返回，大剑全程跟手，实测整个过渡的最大握点偏差约 3.7mm、旋转偏差约 0.21 度；控制台无错误或警告。

随后修复 GS_Jump 左臂被待机常量曲线锁住的问题：恢复源跳跃的左肩、上臂、前臂、手腕和手指运动，收敛肩部幅度，首 0.25 秒及末 0.32 秒平滑衔接待机；右臂继续扛剑。重新烘焙武器跟手曲线以适配摆臂后的 Humanoid 姿态。Play 模式及逐帧截图验证屈肘前摆、落地回摆、四个待机相位进入及返回；左手相对胸部摆动约 0.57m，肘部夹角约 85–157 度，最终武器握点最大偏差约 3.6mm，控制台无错误或警告。

同日已将空格跳跃接入实际主城和副本：GirlCity / GirlBattle 所用的大剑素材 CityController / AssassinController 均新增 Jump 与 Grounded 参数及跳跃状态；使用 GS_Jump_Gameplay.anim 消除动画抬升与物理起跳叠加。PlayerInputController 的 Gameplay/Jump 绑定 Space，PlayerController 负责起跳预备、垂直速度、重力和落地；主城空格停止自动寻路，跳跃中屏蔽普攻/技能，保留水平移动。已在实际 SceneMainCity 1、DemoScene_01 验证输入、离地及落地，操作和详细验证见 [PLAYER_CONTROLS.md](PLAYER_CONTROLS.md)。前述“未添加按键或物理跳跃”仅描述最初的动画修复阶段。

自定义 Tag：MapRoot、CharShowCam、floor；代码另外使用 Unity 的 Player Tag 和 Camera.main。Layer：6 DynamicItem、8 Floor、9 Player、10 Monster；SkillMgr 会临时关闭 9/10 层之间的全局碰撞。

## 3. 启动、生命周期与数据流

### 3.1 客户端

`GameRoot.Start` 设置单例，调用 DontDestroyOnLoad，关闭 Canvas 下的窗口，建立 PlayerInputController 与 ThirdPersonCameraController，再依次初始化：NetSvc → ResSvc → AudioSvc → TimerSvc → LoginSys → MainCitySys → FubenSys → BattleSys。随后打开 DynamicWnd，进入登录场景。ResSvc 开始加载时解绑旧角色并清理输入；MainCitySys / BattleMgr 创建角色后绑定新输入与相机目标。

GameRoot 保留 PlayerData；登录响应整体赋值，其余响应通过 SetPlayerDataByGuide/Strong/Buy/Power/Task/TaskPsh/FBStart/FBEnd 更新对应字段。业务系统收到响应后刷新窗口；战斗用独立 BattleProps 和 HP，不是直接扣存档中的最大 hp。

### 3.2 服务端

`ServerStart.Main` 调用 ServerRoot.Init，然后 while(true) 持续 Update。初始化：DBMgr → CacheSvc → NetSvc → CfgSvc → TimerSvc → LoginSys → GuideSys → StrongSys → ChatSys → BuySys → PowerSys → TaskSys → FubenSys。Update 处理网络消息和计时回调。

### 3.3 网络与线程边界

客户端：ClientSession.OnReciveMsg → NetSvc.AddNetPkg → Queue<GameMsg> → Unity Update 每次最多出队一条 → ProcessMsg → 对应业务系统。错误响应先按 ErrorCode 提示并返回。

服务端：ServerSession.OnReciveMsg → NetSvc.AddMsgQue → Queue<MsgPack>（含 session 与 msg）→ 主循环每次最多处理一条 → HandleOutMsg → 业务系统 → session.SendMsg。

服务端 PETimer 以 100ms 定时器驱动，把到期回调放入 TaskPack 队列，主循环执行回调。客户端 PETimer 由 Unity Update 驱动。网络断线回调直接调用 LoginSys.ClearOfflineData，并非全部缓存操作都经过主循环。

## 4. 客户端所有模块索引

下表目录默认前缀为 `Client/Assets/Scripts/`。

### 4.1 根节点、公共层与服务

| 文件 | 职责和关键约定 |
| --- | --- |
| GameRoot.cs | 入口、常驻、玩家数据、全局 AddTips |
| MainCityMap.cs | 暴露 Trans_NPC 数组，对应 NPC 编号 |
| Common/SystemRoot.cs | InitSys 获取 NetSvc、ResSvc、AudioSvc、TimerSvc |
| Common/WindowRoot.cs | SetWndState 每次调用均执行 InitWnd 或 ClearWnd；封装文本、图片、显隐、事件 |
| Common/BaseData.cs | MapCfg、AutoGuideCfg、StrongCfg、TaskRewardCfg/Data、SkillCfg/MoveCfg/ActionCfg、MonsterCfg/Data、BattleProps |
| Common/Constants.cs | 颜色、实体/伤害类型、速度、Animator 参数、NPC 编号、连招间隔 |
| Common/PathDefine.cs | XML、角色、头像、强化图标、任务与血条预制体路径 |
| Common/PEListener.cs | PointerClick/Down/Up/Drag 转 Action 委托 |
| Common/PETools.cs | randomInt，包含上下限（Random.Next 的上限传 max+1） |
| Common/TriggerData.cs | OnTriggerExit 检查 Player，通知 MapMgr 刷下一波 |
| Common/LoopDragonAnim.cs | 每 20 秒播放登录龙动画 |
| Net/ClientSession.cs | 连接/断线提示，收包入队 |
| Service/NetSvc.cs | PESocket 客户端，消息队列，错误和业务分发；未连接时重新 InitSvc，原请求不会自动重发 |
| Service/ResSvc.cs | 资源缓存、Instantiate、异步切场景、加载进度；启动读取九个 XML |
| Service/AudioSvc.cs | BG/UI/角色音效，StopBGMusic |
| Service/TimerSvc.cs | PETimer 包装：AddTimeTask、DelTask、GetNowTime |
| Service/PETimer.cs | 时间/帧任务、次数（0 为无限）、删除/替换、ID 回收、时间工具 |
| Service/PlayerInputController.cs | 持有独立的键鼠 InputActionAsset 实例；统一移动、战斗与光标状态，模态界面/失焦/加载时清理输入；方向不再来自 UI |
| Service/ThirdPersonCameraController.cs | 常驻 FreeLook 和独立跟随锚点，世界空间环绕、滚轮缩放与 CinemachineCollider 避障；每次生成玩家后重新绑定主相机 |

ResSvc 缓存的是预制体资源，LoadPrefab 仍然每次 Instantiate；没有通用对象池。异步场景加载共用一个 prgCB，依赖调用方避免并发覆盖。两端配置类存在各自定义，服务端只解析所需的经济字段，不共享客户端 Unity 类型。

### 4.2 四个业务系统

| 文件 | 主要职责 |
| --- | --- |
| System/LoginSys.cs | EnterLogin 加载场景/音乐；RspLogin 保存玩家，无名先将镜头平滑移动并旋转至 targetpos，再开 CreateWnd，有名入主城；RspName 设置名称并入城 |
| System/MainCitySys.cs | 主城角色/相机、移动、NavMesh 引导、角色展示、所有主城窗口入口；缓存副本离开点并恢复位置/朝向，以及引导/强化/聊天/购买/任务/体力响应 |
| System/FubenSys.cs | 打开副本窗口；RspFBFight 更新体力、关闭主城与选择窗、启动 BattleSys |
| System/BattleSys.cs | 创建 GameRoot 子节点 BattleRoot 及 BattleMgr；记录开始时间；胜利提交结算，失败直接显示；销毁战斗和血条 |

2026-12-07 登录角色选择镜头：新账号收到成功登录响应后隐藏 Login_Wnd / Create_Wnd，LoginSys 查找当前登录场景的 `targetpos`，使用不受 Time.timeScale 影响的协程，在默认 2 秒内以 SmoothStep 缓动插值主相机世界位置和旋转，最终精确对齐目标后显示 Create_Wnd。时长可在 GameRoot 的 LoginSys Inspector 中调整 `Create Camera Move Duration`；重复响应会取消旧过渡，重进登录/收到命名响应时同样取消，过渡中场景切换则退出。缺少相机或目标时记录警告并直接显示窗口，避免流程卡死。通过 Unity MCP 从 GameRoot 启动，在 Play 模式用内存新账号响应验证中间帧窗口隐藏、结束位置/旋转误差为 0；timeScale=0 且连续两次响应时约 2.06 秒完成，控制台无错误或警告。未进行真实账号密码及数据库端到端验证，未修改场景和窗口预制体绑定。

主城手动输入会停止自动寻路；导航启用 NavMeshAgent 并禁用 CharacterController，到 NPC 0.5 距离内停下并打开对话。InfoWnd 的 RawImage 配合 CharShowCam 展示当前角色，水平拖动旋转角色。

2026-12-08 InfoWnd 属性页：GameRoot 场景与 Info_Wnd 预制体均使用 MainInfo 下的 baseInfo / DetailInfo 两个同位置页签内容。打开窗口默认显示基础属性；Btn_Base / Btn_Detail 互斥切换两页。详细页沿用基础页的字段背景、字体与颜色，在相同 625 单位高区域排列十行（等级、战力、生命、物攻、法强、物防、魔抗、闪避、穿甲、暴击），每行 735×58、间隔 5，标签 / 数值字号为 32 / 30；等级和战力随 RefreshUI 更新。已通过 Unity MCP 检查场景及预制体字段绑定、调用两个按钮事件验证互斥切换，并检查 1920×1080 离屏渲染；未进行登录后的完整 Play 模式验证。

2026-12-06 副本返回点：MainCitySys 随 GameRoot 常驻，使用有效标志、主城场景名和 Pose 在当前会话内缓存离开位置与朝向。BattleSys.StartBattle 在场景卸载前调用 SaveReturnPoint，停止旧导航并记录当前主城角色；仅打开或取消副本选择窗不会记录。BattleEndWnd 的退出和结算确认均调用 EnterMainCity(restoreReturnPoint:true)，在新角色 Init（含物理位置同步）及相机绑定之前应用返回点，成功恢复后消费缓存。默认 EnterMainCity() 用于登录/创建角色，清空旧缓存并使用配置出生点；没有有效返回点或场景不匹配时同样回退到配置。缓存不修改地图配置，不写入 PlayerPrefs、协议或数据库，也不承诺跨进程恢复。

### 4.3 界面组件

| 文件（UIWindow/） | 职责 |
| --- | --- |
| LoginWnd.cs | PlayerPrefs 记忆 Account/Password；发送 ReqLogin；公告按钮占位 |
| CreateWnd.cs | 按女性名字库生成默认名字，随机和提交 ReqName |
| LoadingWnd.cs | 进度文字、填充与滑块头位置 |
| MainCityWnd.cs | 战力、体力、经验条、任务头像、菜单动画及功能按钮；摇杆及触摸区域已移除 |
| InfoWnd.cs | 职业“暗夜刺客”、基本/详细属性、经验体力、角色拖动 |
| GuideWnd.cs | 按 # 和竖线解析对话，0 为玩家，其余为 NPC；替换 $name，结束发 ReqGuide |
| StrongWnd.cs | 六部位选择、十星预览、下级属性和成本、客户端检查后发 ReqStrong |
| ChatWnd.cs | 世界聊天、最多 20 条；客户端 5 秒间隔和 15 字符限制；公会/好友占位 |
| BuyWnd.cs | 类型 1 体力、2 金币；请求固定 cost=10；发送后禁用确认按钮 |
| TaskWnd.cs | 解析任务串、未领取排前、实例化 TaskItem、提交领奖 |
| FubenWnd.cs | 根据 fuben%10000 显示关卡和当前标记，检查体力后发 ReqFBFight |
| PlayerCtrlWnd.cs | 普攻和三技能释放入口、CD、经验、自己/Boss 血条；左键普攻、数字 1/2/3 技能由统一输入层触发；图标仅显示键位与冷却；头像或 Esc 打开暂停 |
| BattleEndWnd.cs | Pause/Win/Lose 显示；米白青绿结算面板、独立金币/经验/水晶卡、非缩放时间淡入；返回主城、继续挑战（打开副本选择）、暂停时继续战斗 |
| DynamicWnd.cs | 线程加锁的提示队列、提示动画、怪物 HP Item 字典、伤害/暴击/闪避 |
| ItemEntityHP.cs | Canvas.willRenderCanvases 中世界坐标投影跟随，使用本帧相机最终姿态；目标未激活或投影深度小于相机近裁剪面时用 CanvasGroup 隐藏，回到前方自动恢复；红色即时与灰色缓动血条，伤害/暴击/闪避动画 |

2026-12-08 通过 Unity MCP 将新结算界面保存到 `Resources/PrefabUI/BattleEnd_Wnd.prefab` 和当前 `GameRoot` 场景。新增透明剑与月桂胜利徽记 `Resources/ResNewImages/BattleEnd/VictoryEmblem.png`，奖励图沿用项目现有素材；移除界面中的固定 S 评级与旧横幅，停止使用会覆写位置的旧 BattleEnd 动画。已验证 Unity 编译、三种状态的显隐、按钮持久绑定和 BattleSys 窗口引用，并渲染检查 1920×1080、1024×768、2560×1080 布局。预览使用示例关卡数据；未进行联网通关与服务端奖励到账的端到端验证。

窗口多数引用已绑定在 GameRoot 场景中；Resources/PrefabUI 也保存对应预制体。不是每次打开窗口都动态加载。任务项和怪物血条则通过 ResSvc 动态实例化。

2026-12-08 修复任务奖励列表动态排列：TaskItem 预制体根 RectTransform 恢复为 1349×178，LayoutElement 最小/首选高度为 178；GameRoot 场景和 Task_Wnd 预制体中的 Content 由 VerticalLayoutGroup 控制子项宽高，关闭高度强制扩展，间距为 8，ContentSizeFitter 按首选高度增长。TaskWnd 创建条目使用 SetParent(Trans_Content, false)，刷新时先停用旧条目再延迟销毁，并在生成结束后立即重建布局。Unity 编译及错误日志检查通过；编辑器内从实际预制体生成 2 条和 8 条任务，Content 高度分别为 364 和 1480，各行高度 178、步长 186，停用旧条目不占位；已检查多条任务的离屏渲染，未进行登录联网后的完整 Play 模式验证。

2026-12-08 战斗界面 `PlayerCtrl_Wnd/RightBottom` 改为右下角横排：普攻 104×104，技能 1/2/3 各 88×88，下方常驻 LMB、1、2、3 标签；容器锚定右下角，位置 (-64, 90)，尺寸 438×124。GameRoot 场景及 PlayerCtrl_Wnd 预制体同步使用 GirlBattleSkills 下的四张 `_v2` 图标；旧技能插图节点保留禁用。三个技能的暗色径向冷却遮罩随按钮尺寸拉伸，居中冷却文字放在遮罩节点下，随现有冷却逻辑一起显隐，原脚本字段引用保留。通过 Unity MCP 核对布局、键位及冷却绑定，并检查隔离渲染；未运行完整副本流程。

2026-12-08 主城经验条改为 `Exp/Img_ExpBG` 基础背景 Image 和其下 `Img_ExpFill` 单条水平填充 Image，`MainCityWnd.Img_ExpSlider` 按当前经验/升级所需经验更新，比例限制在 0～1。GameRoot 场景与 MainCity_Wnd 预制体均已同步绑定；旧 ItemList 的十段节点保留并禁用，旧字段及分段刷新代码保留为注释，可直接替换两张 Image 的素材。Unity 编译及经验条绑定检查通过；隔离预览对象调用 RefreshUI 验证负值、0%、37.5%、接近满条、100%及超额经验的填充与文字。测试中为预制体原有缺失的 Text_AutoGuide 引用提供临时占位，未写回资产；未做真实账号升级流程验证。

2026-12-06 修复相机后方敌人的跟随血条仍显示及副本首帧闪现：ItemEntityHP 检查 WorldToScreenPoint 的深度，隐藏时仍保留组件更新和血量缓动；目标未激活、已销毁或主相机缺失时隐藏。投影从 LateUpdate 移至 Canvas.willRenderCanvases，避免与 CinemachineBrain 的 LateUpdate 顺序竞争；OnEnable 订阅、OnDisable 退订并隐藏，重新启用后在绘制前恢复。Unity 编译通过，控制台无错误；实际 Play 模式通过内存玩家数据进入 DemoScene_01，从首个含血条的渲染帧起连续检查 90 帧，194 次采样中含相机后方 90 次、目标未激活 122 次，可见性错误为 0。另外实际预制体通过绘制前相机转向 180° 后隐藏、转回恢复、隐藏期间血量更新、目标未激活隐藏和禁用后重新启用的回归检查。测试退出 Play 后恢复 GameRoot 编辑场景；未验证真实账号联网流程。

2026-12-08 随后将用户在 GameRoot 场景中调整后的 `MainCity_Wnd/Exp` 样式同步到场景及预制体的 `PlayerCtrl_Wnd/Exp`，包括背景/填充素材、颜色、锚点、尺寸和偏移。PlayerCtrlWnd 改用 `Img_ExpSlider` 更新单条经验进度，重新绑定经验文字；旧十段刷新代码注释保留，旧节点禁用保留。Unity 编译与可见布局、素材、引用检查通过，隔离预览对象调用 RefreshUI 验证负值、0%、37.5%、100%和超额经验；未运行完整副本流程。

### 4.4 战斗管理器

| 文件（Battle/Manager/） | 职责 |
| --- | --- |
| BattleMgr.cs | 动态创建 StateMgr、SkillMgr；加载场景与实体；AI Tick、移动、普攻连招和三技能；管理怪物字典、波次、胜负 |
| MapMgr.cs | 初始波次 1；清怪后开放下一 Trigger；无下一 Trigger 则通关 |
| SkillMgr.cs | SkillAttack 同时安排伤害与表现；距离/角度筛选；伤害、霸体、位移、朝向、碰撞和计时 |
| StateMgr.cs | AniState→IState 字典；切换时 Exit→Enter→Process，相同状态请求直接返回 |

怪物出生：LoadMonsterByWaveID 创建实体/模型，命名 m{wave}_{index}，暂时隐藏；500ms 后显示并 Born，再过 1000ms Idle。普通怪配跟随血条，Boss 使用操作窗口上方血条。清空怪物字典后开启下一触发区；触发区是 OnTriggerExit，不是 OnTriggerEnter。

### 4.5 实体和表现控制

| 文件 | 职责 |
| --- | --- |
| Battle/Entity/EntityBase.cs | 非 MonoBehaviour 逻辑实体；BattleProps、HP、状态、canControl/canRlsSkill、连招队列；委托控制器；跟踪技能计时任务 |
| Battle/Entity/EntityPlayer.cs | 操作方向、最近敌人目标朝向、自己的血条和闪避 |
| Battle/Entity/EntityMonster.cs | 每项战斗属性乘 mLevel；随机思考间隔 0.1～0.5 秒（首次 2 秒）；追击/近距攻击、普通怪可受击/Boss 抗打断 |
| Battle/Controller/Controller.cs | MonoBehaviour，Animator/CharacterController、Dir、Blend/Action、两种攻击朝向、技能位移状态；MoveCharacter 统一合并水平位移和重力，禁用胶囊导航时跳过并清零垂直速度 |
| Battle/Controller/PlayerController.cs | 相对相机移动、SmoothDampAngle 平滑转身（默认 0.12 秒缓动参数）、Blend 平滑、预绑定特效字典、技能位移；移动方向与视觉朝向分离，不再写入主相机位置 |
| Battle/Controller/MonsterController.cs | 世界方向朝向、普通移动；与玩家共用每帧重力/碰撞贴地，待机与攻击也执行；当前未消费基类 skillMove 状态 |

逻辑实体通过 SetCtrl 绑定模型组件。怪物不会在服务器运行 AI，玩家也没有远程实体复制。

2026-12-06 修复 `DemoScene_01` 的 `Scene/Ground/Terrain` 错设为 Player（9）层的问题，改为 Floor（8）。SkillMgr 的技能临时忽略 9/10 层碰撞会导致原地面与怪物失去碰撞；Play 模式中复现敌人两秒下降约 6 米。玩家和敌人原本仅普通移动执行固定向下位移，现待机、攻击和玩家技能位移均通过基类重力与单次 CharacterController.Move 处理。角色 Animator 原已关闭 Root Motion，此次未修改动画导入设置。

贴地修复验证：Unity 编译与控制台错误数为 0；在实际副本地面实例化三种角色，以真实 Update/Animator 连续运行待机、移动、攻击及玩家技能位移，并在技能阶段关闭 9/10 层碰撞。共采样 2589 次，角色根节点到地面最小间距约 0.039 米，结束时三个胶囊均 grounded；未执行真实账号联网战斗或全地图动画脚底逐帧验收。测试对象仅在 Play 内生成，结束后退出并恢复原编辑场景 `SceneMainCity 1`。

2026-12-06 出生位置同步修复：项目 Physics.autoSyncTransforms=false。实例化后直接给 Transform 设置配置出生点，首次 CharacterController.Move 可能仍使用原生胶囊在预制体零点的旧位置，覆盖已设置的 Transform；每帧贴地移动使该问题在待机首帧也会暴露。Controller.Init 在调用方设置完出生位置、旋转和缩放后执行一次 Physics.SyncTransforms，使玩家与怪物的首次移动使用已配置的位置，不改变地图出生点，也不启用全局自动同步。

出生位置回归：实际执行 BattleSys.StartBattle(10001) 加载 DemoScene_01，确认配置出生点为 (-2.60,13.20,-9.97)。修复前，在赋值、Init 和 Animator.Update 后均保持配置位置，首次胶囊 Move(Vector3.zero) 却重置为 (0,0,0)。修复后不额外手动同步，首次 Move 仍为配置位置；连续真实帧运行后水平误差为 0，角色 grounded，Y 约 13.76（胶囊与地面接触后的调整）。控制台错误数为 0，未修改出生配置，未保存内存测试玩家数据；退出 Play 后恢复 GameRoot 编辑场景。

### 4.6 状态机

`Battle/FSM/IState.cs` 定义 Enter/Process/Exit 和 AniState（None、Idle、Move、Attack、Born、Hit、Die）。六个实现：

| 文件 | 行为 |
| --- | --- |
| StateBorn.cs | 出生动画，500ms 后恢复 ActionDefault |
| StateIdle.cs | 清移动和 skEndCB；有 nextSkillID 则继续连招，否则允许玩家放技能，按当前输入移动或待机 |
| StateMove.cs | 设置 BlendWalk |
| StateAttack.cs | 保存当前 SkillCfg、锁玩家技能释放、调用 SkillAttack；退出恢复控制并取下一连招 |
| StateHit.cs | RmvSkillCB 清技能回调/连招，播放受击与玩家音效；按动画片段长度延迟 Idle |
| StateDie.cs | 清技能回调，播放死亡；怪物禁用 CharacterController，5 秒后隐藏 |

Animator 约定：Blend 0/1 为待机/走路；ActionDefault=-1、Born=0、Die=100、Hit=101；攻击 Action 由 skill.xml 指定。普攻连招间隔 Constants.ComboSpace=500ms，ID 顺序 111～115。

## 5. 服务端模块索引

目录前缀为 `Server/Server/`。

| 文件 | 主要职责与行为 |
| --- | --- |
| 00Common/ServerStart.cs | 控制台入口和持续主循环 |
| 00Common/ServerRoot.cs | 服务/系统初始化、网络和计时 Update、会话 ID |
| 01Service/01NetSvc/NetSvc.cs | 接收 MsgPack、队列和 CMD 分发 |
| 01Service/01NetSvc/ServerSession.cs | 会话连接、接收和断线清理 |
| 01Service/02CfgSvc/CfgSvc.cs | 用绝对文件路径读取 guide、strong、taskreward、map；本文件还定义服务端配置数据类 |
| 01Service/03TimerSvc/TimerSvc.cs | PETimer(100)、回调队列、主循环执行 |
| 01Service/03TimerSvc/PETimer.cs | 与客户端同类的通用计时器源码副本，不应假定两份始终一致 |
| 02System/01LoginSys/LoginSys.cs | 重复登录校验、登录、离线体力、命名查重、下线时间和存档 |
| 02System/02GuideSys/GuideSys.cs | 要求 guideid 等于存档当前进度，递增，奖励金币经验；1001 推进任务 1 |
| 02System/03StrongSys/StrongSys.cs | 取下一星配置；检查等级/金币/水晶；扣资源、涨星和属性；推进任务 3 |
| 02System/04ChatSys/ChatSys.cs | 使用存档名字广播在线玩家；推进任务 6，无服务端发送频率/长度检查 |
| 02System/05BuySys/BuySys.cs | 使用请求 cost 扣钻，类型 1 加 100 体力，2 加 1000 金币；附带任务 4/5 推送 |
| 02System/06PowerSys/PowerSys.cs | 全服在线玩家每 5 分钟加 2 体力，上限按等级；保存并 PushPower |
| 02System/07TaskSys/TaskSys.cs | 解析/写回任务串；累积进度；进度==目标且未领取才奖励；CalcTaskPrgs 独立推送，GetTaskPrgs 返回供购买合包 |
| 02System/08FubenSys/FubenSys.cs | 准入校验已解锁关卡/体力；扣体力；胜利发奖励、推进任务 2、必要时 fuben+1 |
| 03Cache/CacheSvc.cs | account→session、session→PlayerData；在线查找、广播列表、转发 DB 查询和更新 |
| 04DB/DBMgr.cs | 单 MySQL 连接；账号查询/自动注册、名字查重、完整玩家更新 |
| Properties/AssemblyInfo.cs | 程序集元数据，无业务 |

CacheSvc 中返回的是在线 PlayerData 引用。业务先修改内存再写 DB，失败没有统一回滚。任务进度本身不总是即时写库（例如聊天推进），后续相关业务或断线保存可能落库。

## 6. 共享协议和数据结构

`Server/Protocal/GameMsg.cs`：GameMsg 继承外部 PEMsg，使用 cmd/err 和可选 Req/Rsp/Push 字段。ProtoMember 编号 4～23 用于各业务字段；PlayerData 自有编号 1～21。不要随意重排已有编号。`PECommon.cs`：日志封装、战力/体力/经验公式。

| 命令号 | 请求 → 响应/推送 | 关键内容 |
| --- | --- | --- |
| 101→102 | ReqLogin→RspLogin | account/password → 完整 PlayerData |
| 103→104 | ReqName→RspName | name |
| 200→201 | ReqGuide→RspGuide | guideid → 新进度、coin/lv/exp |
| 203→204 | ReqStrong→RspStrong | pos → coin/crystal、强化数组、hp/ad/ap/addef/apdef |
| 205→206 | ReqChat→RspChat | content → name/content，向全体在线广播 |
| 207→208 | ReqBuy→RspBuy | type/cost → type/dimond/coin/power；可附 pushTaskPrgs |
| 209 | PushPower | power |
| 210→211 | ReqTakeTaskReward→RspTakeTaskReward | id → coin/lv/exp/taskArr |
| 212 | PshTaskPrgs | pushTaskPrgs.taskArr；枚举拼写就是 PshTaskPrgs |
| 301→302 | ReqFBFight→RspFBFight | FBid → FBid/power |
| 303→304 | ReqFBFightEnd→RspFBFightEnd | win/fbid/resthp/costtime → 战斗信息及 coin/lv/exp/crystal/fuben |

PlayerData：身份 id/name；成长 lv/exp；资源 power/coin/diamond/crystal；战斗 hp/ad/ap/addef/apdef/dodge/pierce/critical；进度 guideid/strongArr/time/taskArr/fuben。RspBuy 的钻石字段原名为 dimond，与 PlayerData.diamond 不同。

错误码：None、AcctIsOnline、WrongPass、NameIsExist、UpdateDBError、ServerDataError、ClientDataError、LackLevel/Coin/Crystal/Diamond/Power。客户端 ProcessMsg 当前未专门处理 NameIsExist。

协议工程 BaseOutputPath 硬编码指向 `Client/Assets/Plugins/Net`，当前 DLL 在 `Debug/netstandard2.0/` 下。共享协议源码修改后需重新构建并让 Unity 导入 DLL。PESocket/protobuf-net 是外部 DLL，本次未从其源码核验传输、加密或封包细节。

## 7. 关键业务链路

1. 登录：LoginWnd → ReqLogin → 服务端 LoginSys → CacheSvc/DBMgr；不存在即创建账号，存在则比较密码；补离线体力并登记在线 → RspLogin → GameRoot；无名字则 CreateWnd → ReqName → 主城。
2. 引导：MainCityWnd 读 player.guideid 配置 → MainCitySys.RunAutoGuide → NPC 寻路/直接对话 → GuideWnd 完成 → ReqGuide → 服务端校验当前 ID/发奖/存档 → 客户端按 actID 打开功能并刷新数据。
3. 强化：StrongWnd 选 pos/检查下一星成本 → ReqStrong → 服务端重复检查并改变资源和属性 → RspStrong → 更新 PlayerData、战力提示和界面。
4. 购买：BuyWnd type/cost → BuySys → 扣钻/加资源/推进任务/存档 → RspBuy 及可选任务进度 → MainCitySys 更新界面。2026-12-08 修复 ShopWnd / MakeWnd 的余额显示：Text_CurCrystal 读取实际购买货币 diamond；RspBuy 仅刷新已打开的 ShopWnd / MakeWnd，避免未初始化窗口的 playerData 空引用。关闭窗口下次打开时由 InitWnd 刷新余额。
5. 任务：行为系统调用 CalcTaskPrgs 或 GetTaskPrgs → 更新 taskArr → 客户端 TaskWnd；领奖再 ReqTakeTaskReward → 校验未领取且完成 → 奖励/标记/存档 → 响应更新。
6. 副本：FubenWnd → ReqFBFight → 服务端校验并扣体力/存档 → RspFBFight → BattleSys.StartBattle → BattleMgr 加载地图/实体 → 三波清怪 → 客户端 EndBattle → ReqFBFightEnd → 服务端奖励/解锁/存档 → 展示胜利。失败在客户端直接展示，不发送正常失败结算请求。
7. 下线：ServerSession.OnDisConnected → LoginSys.ClearOfflineData → 保存 time 与 PlayerData → CacheSvc 移除在线映射。

## 8. 数值、存档和配置格式

### 8.1 公共公式与初始角色

- 战力 = lv×100 + ad + ap + addef + apdef（不计 hp、闪避等）。
- 升级所需经验 = 100×lv²，CalcExp 可跨多级，升级后保留剩余经验；该方法本身不提升战斗属性。
- 体力上限 = floor((lv-1)/10)×150+150；1～10 级 150、11～20 级 300。
- 在线全服计时恢复 5 分钟 +2；登录时按 now-time 的完整 5 分钟段补算离线恢复并限制上限。购买体力直接加 100，未按自然恢复上限截断。
- 移速：玩家 8、怪物 4；Blend 平滑速度 5，血条缓动速度 0.3；WASD 使用归一化方向，斜向不额外加速。屏幕摇杆已移除。

DBMgr 自动注册默认值：lv=1、exp=26、power=3、coin=5000、diamond=500、crystal=55500；hp=2000、ad=275、ap=265、addef=67、apdef=43、dodge=7、pierce=5、critical=2；name 为空、guideid=1001、fuben=10001、6 个强化等级为 0、6 个任务为 `{id}|0|0`，time 为当前毫秒时间。初始体力低于副本所需 5 点。

### 8.2 存储结构

DBMgr 使用 account 表，代码读取/写入字段：id、acct、pass、name、level、exp、power、coin、diamond、crystal、hp、ad、ap、addef、apdef、dodge、pierce、critical、guideid、strong、time、task、fuben。此清单来自代码，不是实际数据库 schema；未发现建表 SQL，字段类型、唯一索引、约束和部署状态未核验。

- strong：六个部位星级以 # 分隔，例如 `0#0#0#0#0#0#`。
- task：`id|prgs|taked`，以 # 拼接，taked=1 表示已领取；固定六项。
- pass：代码直接比较/写入密码字符串；客户端用 PlayerPrefs 保存密码。文档不保存任何真实账号或数据库凭据。
- time：供离线恢复使用；在线恢复与断线流程写入。没有发现任务每日重置逻辑，不应把任务描述为已实现每日任务。

### 8.3 技能计算与配置语义

`skill.xml` 连接三个列表：skillMoveLst（位移段 ID）、skillActionLst（伤害段 ID）、skillDamageLst（每段基础伤害）；后两者按下标对应。时间单位为毫秒。

- 伤害段 delayTime 按段累计，例如突袭命中在 100/200ms，穿刺 350/700/1050ms，旋风 300/600/900/1200ms。
- 位移时间线累计每段 delayTime 和 moveTime；速度=moveDis/(moveTime/1000)，负位移表示后退。
- 命中先判断三维距离，再判断前向夹角是否小于 angle/2；angle=360 不限角度。
- AD：先随机闪避，再加攻击者 ad，尝试暴击，然后减 `(int)((1-pierce/100f)×目标addef)`。
- AP：基础伤害+攻击者 ap-目标 apdef，当前不计算闪避/暴击/穿透。
- 负伤害归零并返回。HP/死亡的边界和暴击转换存在已知问题，见第 10 节。
- isBreak=0 时进入 BatiState，允许受伤但不走普通受击打断。isCollide=0 时临时忽略 Player/Monster 层碰撞。

### 8.4 XML 表数量及编码

| XML | 条目 | 用途 |
| --- | --- | --- |
| rdname.xml | 140 | 姓、男名、女名素材（不是 140 个完整名字） |
| map.xml | 7 | 主城 10000、副本 10001～10006 |
| guide.xml | 6 | 引导 1001～1006，XML 字段原名 dilogArr |
| strong.xml | 60 | 六部位，各十星 |
| taskreward.xml | 6 | 六类行为目标和奖励 |
| skill.xml | 10 | 3 主动、5 普攻、2 怪物攻击 |
| skillaction.xml | 10 | 伤害延迟/范围/角度 |
| skillmove.xml | 6 | 位移片段 |
| monster.xml | 2 | 普通怪 1001、Boss 2001 |

地图 monsterLst 用 # 分波、竖线分怪物，每个怪物字段为 `怪物ID,x,y,z,朝向Y,等级`；有前导分隔符，解析从索引 1 开始。六个副本复用 SceneOrge：第一波 2 个 1 级普通怪，第二波 3 个 2 级普通怪，第三波 4 个 3 级普通怪+1 个 1 级 Boss。第一关部分出生点高度与后续关不同，具体值以 XML 为准。

## 9. 运行入口和资源维护

- Unity Hub 打开 Client，使用项目记录版本，从 GameRoot 场景启动以初始化常驻服务。单开主城/副本可能缺少单例、PlayerData 和窗口引用。
- 服务端解决方案为 Server/Server.slnx；服务端工程为 Server/Server/Server.csproj，协议为 Server/Protocal/PEProtocal.csproj。需要匹配的 .NET 构建环境和依赖 DLL；没有运行验证过的统一构建命令。
- DBMgr.Init 直接打开硬编码 MySQL 连接；CfgSvc 直接读取当前机器 `E:\Unity\UnityProject\DarkGod\Client\Assets\Resources\ResCfgs`。迁移机器应先处理连接和配置路径。
- Resources 下 PrefabPlayer 为主城/战斗玩家；PrefabNPC 为 NPC 和两种怪物；PrefabFX 为技能/门特效；PrefabUI 为窗口、任务项和 HP 项；ResScenes 为场景素材预制体；ResAudio/ResImages/ResUIAnim/ResFonts 为表现资源。
- Compond 下包含森林、沙漠、城镇、角色、场景制作与 Shader 素材。不要因素材目录存在就判断对应玩法或地图已接入。
- `Client/Assets/Plugins/Editor/UnityToSVN.cs` 增加 SVN 提交、更新、日志、清理菜单，外部依赖 tortoiseproc.exe；与运行时玩法无关。
- 未发现自有 *Test*.cs 或 asmdef，也未发现 SQL 脚本；这不代表第三方包没有测试。后续修改应按实际环境选择编译和功能验证，不能把本次阅读当作已通过测试。

## 10. 已知问题与待验证风险（本次未修复）

下表“源码事实”已核对；影响是根据执行路径分析，尚未在 Unity/网络/数据库中复现。未来若已修复，应更新状态而非继续把快照当成当前事实。

| 编号 | 源码事实及影响 | 定向核对位置 |
| --- | --- | --- |
| K01 | 引导 actID=3/4 分别 OpenBuyWnd(0)/(1)，购买实现使用 1=体力、2=金币；可能空白或错开购买 | Client/Assets/Scripts/System/MainCitySys.cs，RspGuide；UIWindow/BuyWnd.cs |
| K02 | 暴击使用 `(int)criticalRate*dmgSum`，1.01～1.99 被截成 1，通常没有增伤；暴击飘字也在减防前 | Client/Assets/Scripts/Battle/Manager/SkillMgr.cs，CalcDamage |
| K03 | 死亡判断 `target.HP < dmgSum`，相等时扣到 0 却不调用 Die | 同上 |
| K04 | 服务端直接使用 reqBuy.cost 扣钻，只比较余额；无固定定价、正数与合法 type 检查，负数可增加钻石，非法类型也可扣费 | Server/Server/02System/05BuySys/BuySys.cs |
| K05 | 副本胜利只检查 win、costtime>0、resthp>0；没有当前入场记录/一次性结算凭证，也未验证实际战斗；可重复或伪造领奖 | Server/Server/02System/08FubenSys/FubenSys.cs |
| K06 | 暂停窗口现已屏蔽玩家输入并停止普通移动；原技能任务、技能位移和结算计时仍非统一时间冻结 | PlayerInputController.cs、EntityMonster.cs、BattleMgr.cs、TimerSvc.cs |
| K07 | DestroyBattle 未统一清理所有全局计时回调；受击/出生/特效回调可能晚于实体或窗口生命周期。2026-12-08 BattleEndWnd 已移除嵌套计时回调，改用关闭时停止的淡入协程；其他链路未修改 | BattleSys.cs、FSM、PlayerController.cs |
| K08 | 多处服务端请求直接用未验证的下标/ID/会话数据，例如 strongArr[pos]、nextCfg、taskData、mapCfg；异常消息可能触发空引用或越界 | Server/Server/02System/、NetSvc.HandleOutMsg |
| K09 | 在线数据先变更再写库，失败无统一回滚；部分任务进度推送先于存档 | CacheSvc、业务系统、DBMgr |
| K10 | 断线回调可直接改在线字典并用 DB；主循环/体力遍历也使用同一字典和 MySQL 连接，存在并发风险 | ServerSession.OnDisConnected、CacheSvc、PowerSys、DBMgr |
| K11 | ServerStart while(true) 无空闲等待；网络每次只取一条，数据库同步执行，吞吐和 CPU 使用需实测 | ServerStart.cs、两端 NetSvc |
| K12 | LoginWnd/CreateWnd 每次 InitWnd AddListener，未对应清理，多次打开可能重复提交；名字重复错误未在客户端提示分支处理 | UIWindow/LoginWnd.cs、CreateWnd.cs、Service/NetSvc.cs |
| K13 | BuyWnd 发送后禁用确认，错误响应未见恢复按钮处理；TaskWnd 在服务端确认前就提示已获得奖励 | BuyWnd.cs、TaskWnd.OnClick_Take |
| K14 | Boss 技能 301 skillTime=800ms，但伤害动作 2211 delay=1000ms，伤害发生在攻击结束后；行为是否符合设计需确认 | ResCfgs/skill.xml、skillaction.xml、SkillMgr |
| K15 | 在线体力是全服固定周期，不是每名玩家独立计时；登录补算后未同步推进恢复基准 time，余数和重登行为需验证 | LoginSys.ReqLogin、PowerSys.CalcPowerAdd |
| K16 | 路径/协议输出目录/数据库连接硬编码；明文密码存储与 PlayerPrefs 记忆不适合直接上线 | CfgSvc、PEProtocal.csproj、DBMgr、LoginWnd |
| K17 | AudioSvc.PlayBGMusic 同 clip 时不重新 Play，Stop 后同曲再播放可能无声；Boss HP 缓动值未在 SetBossHPBarState 同步重置 | AudioSvc.cs、PlayerCtrlWnd.cs |

占位/边界：公告、公会/好友聊天未实现；引导只有六项；任务没有已实现的每日刷新；六个关卡复用地图，通关最后一关后 fuben 自增，后续入口与越界显示需核验。不要仅凭 TODO 注释判断模块完全未实现，应看实际方法体。

## 11. 后续问题的最小阅读路线

| 问题 | 优先读取 |
| --- | --- |
| 登录/角色名字/断线 | 客户端 LoginWnd、LoginSys、NetSvc；服务端 LoginSys、CacheSvc、DBMgr |
| 主城移动/寻路/展示 | MainCitySys、MainCityWnd、PlayerController、MainCityMap、SceneMainCity |
| 强化数值或显示 | StrongWnd、ResSvc.GetStrongAddPreLevel/GetStrongCfg、strong.xml、服务端 StrongSys |
| 体力/购买/任务 | BuyWnd、TaskWnd、MainCitySys；服务端 BuySys、PowerSys、TaskSys；PECommon、taskreward.xml |
| 技能伤害/连招/CD | PlayerCtrlWnd→BattleSys→BattleMgr→EntityBase→FSM→SkillMgr；三个技能 XML |
| 怪物 AI/波次/Boss | EntityMonster、MonsterController、BattleMgr、MapMgr、TriggerData；monster/map XML、SceneOrge |
| 协议或连不上 | 双端 NetSvc/Session、GameMsg、SrvCfg、协议工程和 Plugins DLL |
| 资源/场景/音效 | ResSvc、PathDefine、AudioSvc、BuildSettings、对应场景/预制体/Animator |
| 存档一致性 | 服务端业务→CacheSvc→DBMgr；再按需检查实际 schema 和数据库 |

## 12. 数值配置明细

以下表格从本次本地 XML 提取，保留 ID 便于定向定位。不是新的配置来源；改动后应从对应 XML 同步更新。

### 12.1 地图与奖励（power=体力消耗）

| ID | mapName | sceneName | power | exp | coin | crystal | playerBornPos | playerBornRote | mainCamPos | mainCamRote |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 10000 | 圣光主城 | SceneMainCity | 0 | 0 | 0 | 0 | 22,-1.1,45 | 0,0,0 | 17.4,7,50 | 45,135,0 |
| 10001 | 荒野遗迹 | SceneOrge | 5 | 1250 | 980 | 48 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |
| 10002 | 荒野遗迹 | SceneOrge | 5 | 1350 | 1080 | 58 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |
| 10003 | 荒野遗迹 | SceneOrge | 5 | 1450 | 1180 | 68 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |
| 10004 | 荒野遗迹 | SceneOrge | 5 | 1550 | 1280 | 78 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |
| 10005 | 荒野遗迹 | SceneOrge | 5 | 1650 | 1380 | 88 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |
| 10006 | 荒野遗迹 | SceneOrge | 5 | 1750 | 1480 | 98 | -10,13.2,11.5 | 0,145,0 | -13.19,18.87,14.69 | 45,135,0 |

### 12.2 怪物基础属性（运行时每项乘地图中的 mLevel）

| ID | mName | mType | isStop | skillID | atkDis | hp | ad | ap | addef | apdef | dodge | pierce | critical | resPath |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1001 | 铁甲战士 | 1 | 1 | 201 | 2 | 2000 | 100 | 80 | 5 | 10 | 0 | 5 | 35 | PrefabNPC/MonsterSoldier_1 |
| 2001 | 地狱魔卫 | 2 | 0 | 301 | 4.5 | 8000 | 250 | 180 | 55 | 60 | 20 | 10 | 20 | PrefabNPC/MonsterBoss_1 |

### 12.3 技能（dmgType: 1=AD、2=AP；列表分隔符改用 / 展示）

| ID | skillName | cdTime | skillTime | aniAction | fx | isCombo | isCollide | isBreak | dmgType | skillMoveLst | skillActionLst | skillDamageLst |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 101 | 突袭 | 6000 | 900 | 1 | dagger_skill1 | 0 | 0 | 0 | 1 | 1011 | 1011 / 1011 | 26 / 36 |
| 102 | 穿刺 | 8000 | 1400 | 2 | dagger_skill2 | 0 | 0 | 0 | 2 | 1021 / 1022 | 1021 / 1021 / 1021 | 14 / 15 / 16 |
| 103 | 旋风 | 10000 | 1600 | 3 | dagger_skill3 | 0 | 0 | 0 | 2 | 1031 / 1032 | 1031 / 1031 / 1031 / 1031 | 17 / 18 / 19 / 20 |
| 111 | 普攻1 | 0 | 660 | 11 | dagger_atk1 | 1 | 1 | 1 | 1 | 1111 | 1111 | 18 |
| 112 | 普攻2 | 0 | 860 | 12 | dagger_atk2 | 1 | 1 | 1 | 1 | 1111 | 1121 | 21 |
| 113 | 普攻3 | 0 | 730 | 13 | dagger_atk3 | 1 | 1 | 1 | 1 | 1111 | 1131 | 23 |
| 114 | 普攻4 | 0 | 860 | 14 | dagger_atk4 | 1 | 1 | 1 | 1 | 1111 | 1141 | 27 |
| 115 | 普攻5 | 0 | 800 | 15 | dagger_atk5 | 1 | 1 | 1 | 1 | 1111 | 1151 | 34 |
| 201 | 普通怪物普攻1 | 0 | 800 | 11 |  | 0 | 1 | 1 | 1 |  | 2111 | 26 |
| 301 | 精英怪物普攻1 | 0 | 800 | 11 |  | 0 | 1 | 0 | 2 |  | 2211 | 65 |

### 12.4 伤害动作

| ID | delayTime | radius | angle |
| --- | --- | --- | --- |
| 1011 | 100 | 2.5 | 360 |
| 1021 | 350 | 2.5 | 360 |
| 1031 | 300 | 4.5 | 360 |
| 1111 | 30 | 2.5 | 270 |
| 1121 | 30 | 5 | 60 |
| 1131 | 25 | 2.5 | 360 |
| 1141 | 0 | 5 | 360 |
| 1151 | 0 | 5 | 120 |
| 2111 | 600 | 2 | 60 |
| 2211 | 1000 | 4.5 | 60 |

### 12.5 位移片段

| ID | delayTime | moveTime | moveDis |
| --- | --- | --- | --- |
| 1011 | 0 | 80 | 5.5 |
| 1021 | 100 | 40 | 1 |
| 1022 | 800 | 40 | 2.5 |
| 1031 | 0 | 800 | 3 |
| 1032 | 200 | 200 | -5 |
| 1111 | 0 | 200 | 1 |

### 12.6 引导（npcID: 0 智者、1 将军、2 工匠、3 商人、-1 无寻路；actID: 0 对话、1 副本、2 强化、3 体力、4 金币、5 聊天）

| ID | npcID | actID | coin | exp |
| --- | --- | --- | --- | --- |
| 1001 | 0 | 0 | 65 | 80 |
| 1002 | 1 | 1 | 75 | 90 |
| 1003 | 2 | 2 | 85 | 100 |
| 1004 | 3 | 3 | 95 | 110 |
| 1005 | -1 | 4 | 105 | 120 |
| 1006 | -1 | 5 | 115 | 130 |

### 12.7 任务奖励（count 为完成目标，未发现每日重置）

| ID | taskName | count | exp | coin |
| --- | --- | --- | --- | --- |
| 1 | 智者点拨 | 1 | 1130 | 1280 |
| 2 | 副本战斗 | 3 | 1200 | 1307 |
| 3 | 强化升级 | 5 | 1250 | 1312 |
| 4 | 购买体力 | 2 | 1340 | 1425 |
| 5 | 铸造金币 | 5 | 1420 | 1573 |
| 6 | 能言善辩 | 3 | 1560 | 1696 |

### 12.8 强化完整配置（pos: 0 头盔、1 身体、2 腰部、3 手、4 腿、5 脚；addhurt 同时加 ad/ap，adddef 同时加 addef/apdef）

| ID | pos | starlv | addhp | addhurt | adddef | minlv | coin | crystal |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 0 | 1 | 20 | 25 | 18 | 1 | 150 | 5 |
| 2 | 0 | 2 | 21 | 26 | 19 | 5 | 200 | 8 |
| 3 | 0 | 3 | 22 | 27 | 20 | 10 | 250 | 11 |
| 4 | 0 | 4 | 23 | 28 | 21 | 15 | 300 | 14 |
| 5 | 0 | 5 | 24 | 29 | 22 | 20 | 350 | 17 |
| 6 | 0 | 6 | 25 | 30 | 23 | 25 | 400 | 20 |
| 7 | 0 | 7 | 26 | 31 | 24 | 30 | 450 | 23 |
| 8 | 0 | 8 | 27 | 32 | 25 | 35 | 500 | 26 |
| 9 | 0 | 9 | 28 | 33 | 26 | 40 | 550 | 29 |
| 10 | 0 | 10 | 29 | 34 | 27 | 45 | 650 | 32 |
| 11 | 1 | 1 | 25 | 27 | 20 | 1 | 140 | 5 |
| 12 | 1 | 2 | 26 | 28 | 22 | 2 | 150 | 8 |
| 13 | 1 | 3 | 27 | 29 | 24 | 3 | 160 | 11 |
| 14 | 1 | 4 | 28 | 30 | 26 | 4 | 170 | 14 |
| 15 | 1 | 5 | 29 | 31 | 28 | 5 | 180 | 17 |
| 16 | 1 | 6 | 30 | 32 | 30 | 6 | 190 | 20 |
| 17 | 1 | 7 | 31 | 33 | 32 | 7 | 200 | 23 |
| 18 | 1 | 8 | 32 | 34 | 34 | 8 | 210 | 26 |
| 19 | 1 | 9 | 33 | 35 | 36 | 9 | 220 | 29 |
| 20 | 1 | 10 | 34 | 36 | 38 | 10 | 230 | 32 |
| 21 | 2 | 1 | 20 | 25 | 18 | 1 | 150 | 5 |
| 22 | 2 | 2 | 21 | 26 | 19 | 5 | 200 | 8 |
| 23 | 2 | 3 | 22 | 27 | 20 | 10 | 250 | 11 |
| 24 | 2 | 4 | 23 | 28 | 21 | 15 | 300 | 14 |
| 25 | 2 | 5 | 24 | 29 | 22 | 20 | 350 | 17 |
| 26 | 2 | 6 | 25 | 30 | 23 | 25 | 400 | 20 |
| 27 | 2 | 7 | 26 | 31 | 24 | 30 | 450 | 23 |
| 28 | 2 | 8 | 27 | 32 | 25 | 35 | 500 | 26 |
| 29 | 2 | 9 | 28 | 33 | 26 | 40 | 550 | 29 |
| 30 | 2 | 10 | 29 | 34 | 27 | 45 | 650 | 32 |
| 31 | 3 | 1 | 20 | 25 | 18 | 1 | 150 | 5 |
| 32 | 3 | 2 | 21 | 26 | 19 | 5 | 200 | 8 |
| 33 | 3 | 3 | 22 | 27 | 20 | 10 | 250 | 11 |
| 34 | 3 | 4 | 23 | 28 | 21 | 15 | 300 | 14 |
| 35 | 3 | 5 | 24 | 29 | 22 | 20 | 350 | 17 |
| 36 | 3 | 6 | 25 | 30 | 23 | 25 | 400 | 20 |
| 37 | 3 | 7 | 26 | 31 | 24 | 30 | 450 | 23 |
| 38 | 3 | 8 | 27 | 32 | 25 | 35 | 500 | 26 |
| 39 | 3 | 9 | 28 | 33 | 26 | 40 | 550 | 29 |
| 40 | 3 | 10 | 29 | 34 | 27 | 45 | 650 | 32 |
| 41 | 4 | 1 | 20 | 25 | 18 | 1 | 150 | 5 |
| 42 | 4 | 2 | 21 | 26 | 19 | 5 | 200 | 8 |
| 43 | 4 | 3 | 22 | 27 | 20 | 10 | 250 | 11 |
| 44 | 4 | 4 | 23 | 28 | 21 | 15 | 300 | 14 |
| 45 | 4 | 5 | 24 | 29 | 22 | 20 | 350 | 17 |
| 46 | 4 | 6 | 25 | 30 | 23 | 25 | 400 | 20 |
| 47 | 4 | 7 | 26 | 31 | 24 | 30 | 450 | 23 |
| 48 | 4 | 8 | 27 | 32 | 25 | 35 | 500 | 26 |
| 49 | 4 | 9 | 28 | 33 | 26 | 40 | 550 | 29 |
| 50 | 4 | 10 | 29 | 34 | 27 | 45 | 650 | 32 |
| 51 | 5 | 1 | 20 | 25 | 18 | 1 | 150 | 5 |
| 52 | 5 | 2 | 21 | 26 | 19 | 5 | 200 | 8 |
| 53 | 5 | 3 | 22 | 27 | 20 | 10 | 250 | 11 |
| 54 | 5 | 4 | 23 | 28 | 21 | 15 | 300 | 14 |
| 55 | 5 | 5 | 24 | 29 | 22 | 20 | 350 | 17 |
| 56 | 5 | 6 | 25 | 30 | 23 | 25 | 400 | 20 |
| 57 | 5 | 7 | 26 | 31 | 24 | 30 | 450 | 23 |
| 58 | 5 | 8 | 27 | 32 | 25 | 35 | 500 | 26 |
| 59 | 5 | 9 | 28 | 33 | 26 | 40 | 550 | 29 |
| 60 | 5 | 10 | 29 | 34 | 27 | 45 | 650 | 32 |

### 12.9 随机名字

rdname.xml 有 140 项素材行。ResSvc 分别收集 surname/man/woman，组合随机姓和名字；CreateWnd 当前传 false，选用女性名。具体候选文字保留在 XML，后续只有询问名字库内容时才需读取。
