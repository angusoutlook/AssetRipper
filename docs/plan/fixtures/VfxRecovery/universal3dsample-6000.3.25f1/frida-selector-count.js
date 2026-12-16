var seen = {}; var count = 0;
setTimeout(function () {
  var mod = Process.findModuleByName('libobjc.A.dylib');
  var addr = mod && mod.findExportByName ? mod.findExportByName('objc_msgSend') : null;
  if (!addr) { console.log('NO_OBJC_MSGSEND'); return; }
  Interceptor.attach(addr, {
    onEnter: function (args) {
      try {
        if (!args[1] || args[1].isNull()) return;
        var sel = Memory.readCString(args[1]);
        if (!sel) return;
        count++;
        if (!seen[sel]) seen[sel] = 0;
        seen[sel]++;
      } catch (e) {}
    }
  });
  console.log('SELECTOR_HOOK_INSTALLED');
}, 800);
setTimeout(function () {
  var keys = Object.keys(seen).sort();
  console.log('SELECTOR_TOTAL_CALLS=' + count);
  console.log('SELECTOR_UNIQUE=' + keys.length);
  keys.slice(0, 120).forEach(function (k) { console.log('SEL ' + k + ' x' + seen[k]); });
}, 8000);
