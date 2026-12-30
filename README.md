# YT·漫剧工作台

打开 `index.html` 预览中文起始页。将 `hero-background.mp4` 放在页面同一目录，背景会自动循环播放。字体服务不可用时使用系统字体。

## Windows 构建

在源码目录执行 `powershell -ExecutionPolicy Bypass -File .\build.ps1`。脚本在上一级目录生成 EXE、HTML 和无音轨的背景视频。请把这三个文件放在同一目录。EXE 优先用 Edge 应用窗口打开页面。

背景画面来自用户指定的 Power AI 免费模板预览。页面底部展示漫剧制作环节。

从起始页进入工作台后，可以打开剧本、分镜、角色、场景、镜头和成片六个模块入口。当前版本展示对应的模块占位页。
