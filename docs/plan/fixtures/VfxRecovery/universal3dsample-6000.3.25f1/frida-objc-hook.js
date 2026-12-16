var hooked = false;
var seenFunctions = {};
var seenDispatch = {};
var start = Date.now();

function safeObjCString(v) {
  try {
    if (v.isNull()) return '<null>';
    return new ObjC.Object(v).toString();
  } catch (e) {
    return '<unreadable>';
  }
}

function safeClass(v) {
  try {
    if (v.isNull()) return '<null>';
    var o = new ObjC.Object(v);
    return o.$className || '<class?>';
  } catch (e) {
    return '<class?>';
  }
}

function install() {
  if (hooked) return;
  var addr = null;
  try {
    var mod = Process.findModuleByName('libobjc.A.dylib');
    if (mod && mod.findExportByName) {
      addr = mod.findExportByName('objc_msgSend');
    }
  } catch (e) {
    console.log('OBJC_MODULE_LOOKUP_ERROR ' + e);
  }
  if (!addr) {
    console.log('OBJC_MSGSEND_NOT_FOUND');
    return;
  }
  hooked = true;
  console.log('OBJC_MSGSEND_HOOKED ' + addr);
  Interceptor.attach(addr, {
    onEnter: function (args) {
      try {
        if (args[1].isNull()) return;
        var sel = Memory.readCString(args[1]);
        if (!sel) return;
        if (sel.indexOf('newFunctionWithName') >= 0) {
          var name = args[2] && !args[2].isNull() ? safeObjCString(args[2]) : '<none>';
          var key = name + '|' + sel;
          if (!seenFunctions[key]) {
            seenFunctions[key] = true;
            console.log('MSL_FUNCTION class=' + safeClass(args[0]) + ' sel=' + sel + ' name=' + name + ' t=' + (Date.now() - start));
          }
        } else if (sel.indexOf('newLibraryWith') >= 0 || sel.indexOf('makeLibrary') >= 0) {
          var key2 = sel + '|' + safeClass(args[0]);
          if (!seenDispatch[key2]) {
            seenDispatch[key2] = true;
            console.log('MSL_LIBRARY class=' + safeClass(args[0]) + ' sel=' + sel + ' t=' + (Date.now() - start));
          }
        } else if (sel.indexOf('dispatchThreadgroups') >= 0 || sel.indexOf('dispatchThreads') >= 0) {
          var key3 = sel + '|' + safeClass(args[0]);
          if (!seenDispatch[key3]) {
            seenDispatch[key3] = true;
            console.log('MSL_DISPATCH class=' + safeClass(args[0]) + ' sel=' + sel + ' t=' + (Date.now() - start));
          }
        }
      } catch (e) {
        // ignore per-message logging errors
      }
    }
  });
}

setTimeout(install, 1000);
