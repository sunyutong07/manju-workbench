# YT·全流程工作台

中文起始页。点击起始页标题进入工作区，再点击「返回起始页」即可返回。当前版本包含起始页和工作区入口。

## 预览

用浏览器打开 `index.html`。页面无需联网。

## Windows 构建

在源码目录执行 `powershell -ExecutionPolicy Bypass -File .\build.ps1`。脚本在上一级目录生成「全流程漫剧工作台.exe」和「工作台预览.html」。请将两者放在同一目录。

EXE 优先使用 Microsoft Edge 应用窗口打开页面。若系统没有 Edge，则使用默认浏览器。更新 `index.html` 后重新运行构建脚本即可刷新 HTML 和桌面版。

标题使用站酷快乐体，授权见 OFL-ZCOOL-KuaiLe.txt。
