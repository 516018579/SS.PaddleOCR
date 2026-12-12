源仓库  https://github.com/sdcb/SimdPaddleOCR

本仓库是上述仓库的自用分支，已把引擎同步到上游 3.0.0：纯 C# 的 PP-OCRv6 检测 + 方向 + 识别，
外加 PaddleOCR 3.0 的整页方向、版面分析（PP-DocLayoutV3 / V4）、表格分类与结构识别（输出 HTML）、
文档矫正（UVDoc）、印章识别和 PP-OCRv5 多语种识别。所有包名与命名空间统一为 `SS.PaddleOCR.*`，
与原 `Sdcb.SimdPaddleOCR` 包互不冲突。

在此之上额外做了两件事：

- 用 AI 添加了韩语(KoreanV5Mobile)支持：`SS.PaddleOCR.Models.KoreanV5Mobile`（PP-OCRv5 mobile DET+REC+字典）。
- 方向分类后的可选“双读校验”：`PaddleOcrOptions.VerifyFlipsByRecognition` 与
  `FlipVerifyMinClassifierScore`。分类器判定 180° 时，把该行撤翻后再识别一次，取识别得分更高的一侧，
  避免分类器对加粗展示字体自信误判造成的整行颠倒。

自用。
