var genericHooked = false;
var stubHooked = 0;
var seen = {};
var start = Date.now();
var interesting = [
  'newFunctionWithName',
  'newLibraryWith',
  'dispatchThreadgroups',
  'dispatchThreads',
  'setBuffer',
  'setTexture',
  'setSamplerState',
  'setComputePipelineState',
  'computePipelineStateWithFunction'
];

function log(line) {
  console.log(line + ' t=' + (Date.now() - start));
}

function safeObject(v) {
  try {
    if (!v || v.isNull()) return '<null>';
    return new ObjC.Object(v).toString();
  } catch (e) {
    return '<unreadable>';
  }
}

function safeClass(v) {
  try {
    if (!v || v.isNull()) return '<null>';
    return new ObjC.Object(v).$className || '<class?>';
  } catch (e) {
    return '<class?>';
  }
}

function isInteresting(s) {
  for (var i = 0; i < interesting.length; i++) {
    if (s.indexOf(interesting[i]) >= 0) return true;
  }
  return false;
}

function attachStub(name, addr) {
  Interceptor.attach(addr, {
    onEnter: function (args) {
      if (!isInteresting(name)) return;
      var key = 'stub:' + name;
      if (!seen[key]) {
        seen[key] = true;
        var arg1 = args.length > 1 ? safeObject(args[1]) : '<none>';
        log('MSL_STUB ' + name + ' class=' + safeClass(args[0]) + ' arg1=' + arg1);
      }
    }
  });
  stubHooked++;
}

setTimeout(function () {
  try {
    var mod = Process.findModuleByName('libobjc.A.dylib');
    if (!mod) { log('OBJC_MODULE_NOT_FOUND'); return; }
    var exports = mod.enumerateExports();
    var stubs = [];
    exports.forEach(function (e) {
      if (e.name && e.name.indexOf('objc_msgSend$') === 0) stubs.push(e);
    });
    log('OBJC_STUB_EXPORTS=' + stubs.length);
    stubs.forEach(function (e) {
      try { attachStub(e.name, e.address); } catch (err) {}
    });
    log('OBJC_STUB_HOOKED=' + stubHooked);
    var ga = mod.findExportByName('objc_msgSend');
    if (ga) {
      genericHooked = true;
      Interceptor.attach(ga, {
        onEnter: function (args) {
          try {
            if (!args[1] || args[1].isNull()) return;
            var sel = Memory.readCString(args[1]);
            if (!sel || !isInteresting(sel)) return;
            var key = 'generic:' + sel;
            if (!seen[key]) {
              seen[key] = true;
              log('MSL_GENERIC sel=' + sel + ' class=' + safeClass(args[0]));
            }
          } catch (e) {}
        }
      });
      log('OBJC_GENERIC_HOOKED=' + ga);
    }
  } catch (e) {
    log('HOOK_ERROR ' + e);
  }
}, 1000);

setTimeout(function () {
  log('STUB_PROBE_DONE seen=' + Object.keys(seen).length);
}, 12000);
