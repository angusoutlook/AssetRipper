setTimeout(function () {
  try {
    console.log("FRIDA_OBJC_AVAILABLE=" + (typeof ObjC !== "undefined" && ObjC.available));
    if (typeof ObjC === "undefined" || !ObjC.available) return;
    var names = [];
    ObjC.enumerateLoadedClasses({
      onMatch: function (name) {
        if (name.indexOf("MTL") === 0 || name.indexOf("Metal") >= 0) names.push(name);
      },
      onComplete: function () {}
    });
    names = Array.from(new Set(names)).sort();
    console.log("FRIDA_PROBE_MTL_CLASSES=" + names.length);
    names.slice(0, 160).forEach(function (n) { console.log("MTL_CLASS " + n); });
    var targets = [
      ["MTLDevice", "newLibraryWithURL:error:"],
      ["MTLLibrary", "newFunctionWithName:"],
      ["MTLComputeCommandEncoder", "dispatchThreadgroups:threadsPerThreadgroup:"],
      ["MTLComputeCommandEncoder", "setBuffer:offset:atIndex:"]
    ];
    targets.forEach(function (e) {
      var cls = ObjC.classes[e[0]];
      console.log("FRIDA_PROBE_CLASS " + e[0] + " exists=" + (!!cls) + " method=" + e[1]);
    });
  } catch (e) { console.log("FRIDA_PROBE_ERROR " + e); }
}, 3000);
