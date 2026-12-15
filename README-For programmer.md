![img.png](https://assets.awbugl.top/dsp-genesisbook/icon.png)

构建真实宇宙，撰写创世之书。

Construct Real Universe. Then leave a GenesisBook.

## 意见和反馈 | Feedback and suggestions

如果您对本Mod有宝贵的意见或建议，
请加QQ群（如下）向管理员反馈，欢迎加群交流。

- 创世之书MOD一号节点 991895539
- 群问题答案：戴森球计划

If you have any problems, please contact us in [our Discord server](https://discord.gg/QwMEeaRZZR),
or open an issue via [GitHub](https://github.com/Awbugl/ProjectGenesis).

## 如何开始

1. 在开始之前，请务必确认您对以下内容以及它们的用法都有一定了解：

* [C#语言](https://www.runoob.com/csharp/csharp-tutorial.html)
* [Harmony](https://harmony.pardeike.net/articles/intro.html)，修改游戏运行逻辑
* [BepInEx](https://thunderstore.io/c/dyson-sphere-program/p/xiaoye97/BepInEx/)
  ，5.4.18无法正确处理Harmony的部分Transpiler，由于创世大量使用Transpiler，强烈建议使用5.4.17
* DSPCore 提供原型注册、存档、设置和可选的联机同步。

2. 将 `DefaultPath.props.example` 复制为 `DefaultPath.props`，填写 `DSPAssemblyPath` 和 `BepinExPath`，保留末尾的反斜杠。
3. 用 `lib\BepInEx.AssemblyPublicizer.Cli.exe` 将 GalacticScale 的 DLL 公开化为 `lib\GalacticScale-publicized.dll`。这是编译兼容代码用的引用，游戏中可选装 GalacticScale。
4. 在 Visual Studio 开发者命令提示符中运行下方命令。`DSPCoreDir` 指向包含 `DSPCore.dll` 的目录。主项目会用原版 `Assembly-CSharp.dll` 和创世预加载器生成编译引用。默认构建只在项目内输出文件。

## How to start

1. Before you begin, make sure you have some understanding of the following and how they are used:

* [C# Language](https://www.runoob.com/csharp/csharp-tutorial.html)
* [Harmony](https://harmony.pardeike.net/articles/intro.html), Modify the game's runtime logic
* [BepInEx](https://thunderstore.io/c/dyson-sphere-program/p/xiaoye97/BepInEx/), 5.4.18 can't handle some of Harmony's
  Transpiler correctly, so 5.4.17 is highly recommended due to lots of Transpilers in this project.
* DSPCore provides prototype registration, saves, options and optional multiplayer sync.

2. Copy `DefaultPath.props.example` to `DefaultPath.props`. Set `DSPAssemblyPath` and `BepinExPath` with trailing backslashes.
3. Use `lib\BepInEx.AssemblyPublicizer.Cli.exe` to publicize the GalacticScale DLL as `lib\GalacticScale-publicized.dll`. The compatibility code needs it at compile time. GalacticScale is optional in the game.
4. Run these commands in a Visual Studio Developer Command Prompt. Set `DSPCoreDir` to the directory containing `DSPCore.dll`. The main project generates its reference from the vanilla `Assembly-CSharp.dll` and the GenesisBook preloader. Local builds leave the game profile untouched by default.

```bat
msbuild ProjectGenesis.csproj -restore -p:Configuration=Debug -p:DeployOnBuild=false -p:DSPCoreDir="path\to\DSPCore"
msbuild preloader\ProjectGenesis.Preloader.csproj -restore -p:Configuration=Debug -p:DeployOnBuild=false
```
