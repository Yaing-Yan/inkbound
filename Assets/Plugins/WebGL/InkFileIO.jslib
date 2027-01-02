mergeInto(LibraryManager.library, {
  // 与网页版 exportSave 相同：Blob + a[download] 触发浏览器下载。
  InkDownload: function (namePtr, jsonPtr) {
    try {
      var name = UTF8ToString(namePtr), json = UTF8ToString(jsonPtr);
      var blob = new Blob([json], { type: 'application/json' });
      var a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = name;
      document.body.appendChild(a);
      a.click();
      a.remove();
      setTimeout(function () { URL.revokeObjectURL(a.href); }, 1500);
    } catch (e) { }
  },

  // 与网页版 importSave 相同：隐藏 input[type=file] + FileReader 读文本。
  InkPickFile: function () {
    try {
      var inp = document.createElement('input');
      inp.type = 'file';
      inp.accept = '.json,application/json';
      inp.style.display = 'none';
      document.body.appendChild(inp);
      inp.addEventListener('change', function () {
        var f = inp.files[0];
        inp.value = '';
        if (!f) { inp.remove(); return; }
        var rd = new FileReader();
        rd.onload = function () {
          window.InkPickedText = '' + rd.result;
          window.InkPickedReady = 1;
          inp.remove();
        };
        rd.onerror = function () {
          window.InkPickedText = '';
          window.InkPickedReady = 1;
          inp.remove();
        };
        rd.readAsText(f);
      });
      inp.click();
    } catch (e) { }
  },

  // C# 每帧轮询：未就绪返回 -1；就绪返回文本的 UTF-8 字节数。
  // 不在 JS 里分配内存——Emscripten 的 allocate / ALLOC_NORMAL 在 Unity 6 的运行时里取不到，
  // 改为由 C# 提供缓冲区，再用 InkPickedCopy 拷贝。
  InkPickedLen: function () {
    try {
      if (window.InkPickedReady !== 1) return -1;
      var t = window.InkPickedText || '';
      return (typeof lengthBytesUTF8 === 'function') ? lengthBytesUTF8(t) : t.length;
    } catch (e) { return -1; }
  },

  // 把已读文本写入 C# 的缓冲区（以 NUL 结尾）并清空待取标记；返回写入的字节数。
  InkPickedCopy: function (ptr, maxLen) {
    try {
      var t = window.InkPickedText || '';
      window.InkPickedReady = 0;
      window.InkPickedText = '';
      if (!ptr || maxLen <= 0) return 0;
      if (typeof stringToUTF8 !== 'function') return 0;
      stringToUTF8(t, ptr, maxLen);
      var n = (typeof lengthBytesUTF8 === 'function') ? lengthBytesUTF8(t) : t.length;
      return Math.min(n, maxLen - 1);
    } catch (e) { return 0; }
  },

  // 与网页版 buzz 相同：navigator.vibrate 不存在时静默忽略。
  InkVibrate: function (ms) {
    try { if (navigator.vibrate) navigator.vibrate(ms); } catch (e) { }
  },

  // 与网页版 applyTheme 的 document.body.style.background = t.paper 对应。
  InkSetPageColor: function (rgb) {
    try {
      var s = 'rgb(' + ((rgb >> 16) & 255) + ',' + ((rgb >> 8) & 255) + ',' + (rgb & 255) + ')';
      document.body.style.background = s;
      document.documentElement.style.background = s;
      var cv = document.getElementById('unity-canvas');
      if (cv) cv.style.background = s;
    } catch (e) { }
  },

  // 测试用状态桥：默认关闭（window.__inkBot 未设置时不产生任何开销）。
  InkBotOn: function () { try { return window.__inkBot ? 1 : 0; } catch (e) { return 0; } },
  InkSetState: function (ptr) { try { window.__inkState = UTF8ToString(ptr); } catch (e) { } },

  InkCssWidth: function () { return window.innerWidth | 0; },
  InkCssHeight: function () { return window.innerHeight | 0; },

  InkSysDark: function () {
    try {
      return (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) ? 1 : 0;
    } catch (e) { return 0; }
  }
});
