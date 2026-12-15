/*
 * dump_unity_typetree.js
 *
 * Dumps the PlayerSettings type tree directly from a running Unity 6.3.25 Editor's memory.
 * This is the authoritative source for the binary layout that AssetRipper needs.
 *
 * === HOW TO RUN (in your own terminal, with sudo) ===
 *
 * 1) Find the Unity Editor PID:
 *      pgrep -fl 'Unity.app/Contents/MacOS/Unity'
 *
 * 2) Attach Frida and load this script:
 *      sudo frida -p <PID> -l scripts/dump_unity_typetree.js
 *
 * 3) In the Unity Editor, trigger a Player build (File > Build Settings > Build).
 *    The type tree is generated during serialization of globalgamemanagers.
 *    The script prints "[*] PlayerSettings transfer started" when it hooks in.
 *
 * 4) When you see "[+] DUMP COMPLETE", copy the entire JSON block between the
 *    === TYPE TREE JSON START === and === TYPE TREE JSON END === markers and
 *    save it to a file (e.g. /tmp/playertypetree.json).
 *
 * 5) Press Ctrl+C to detach.
 *
 * === SYMBOLS (Unity 6000.3.25f1, __TEXT vmaddr 0x100000000) ===
 *   PlayerSettings::Transfer<GenerateTypeTreeTransfer>  0x102A4DD94 -> offset 0x2A4DD94
 *   GenerateTypeTreeTransfer::BeginTransfer             0x100DA2A44 -> offset 0xDA2A44
 *   GenerateTypeTreeTransfer::EndTransfer               0x100DA3084 -> offset 0xDA3084
 *   GenerateTypeTreeTransfer::BeginArrayTransfer        0x100DA28E0 -> offset 0xDA28E0
 *   GenerateTypeTreeTransfer::SetVersion                0x100DA3220 -> offset 0xDA3220
 *
 * If Unity is a different build, the offsets above may differ and the script will
 * report "symbol not found". In that case, re-run:
 *   nm <Unity.app/Contents/MacOS/Unity> | grep '__ZN24GenerateTypeTreeTransfer13BeginTransfer'
 */

'use strict';

const MODULE_NAME = 'Unity';
const TEXT_VMADDR = 0x100000000;

// Symbol link addresses -> file offsets relative to __TEXT vmaddr
const OFFSETS = {
    playerSettingsTransfer: 0x102A4DD94 - TEXT_VMADDR, // 0x2A4DD94
    beginTransfer:          0x100DA2A44 - TEXT_VMADDR, // 0xDA2A44
    endTransfer:            0x100DA3084 - TEXT_VMADDR, // 0xDA3084
    beginArrayTransfer:     0x100DA28E0 - TEXT_VMADDR, // 0xDA28E0
    setVersion:             0x100DA3220 - TEXT_VMADDR, // 0xDA3220
};

function readCString(ptr) {
    if (ptr.isNull()) return null;
    try { return ptr.readUtf8String(); } catch (e) { return null; }
}

let recording = false;
const events = [];
let transferVersion = null;

function resolve(module, offset, name) {
    const addr = module.base.add(offset);
    console.log(`[*] ${name}: ${addr}`);
    return addr;
}

function main() {
    const mod = Process.enumerateModules().find(m => m.name === MODULE_NAME);
    if (!mod) {
        console.error(`[!] Module '${MODULE_NAME}' not found.`);
        return;
    }
    console.log(`[*] Unity base: ${mod.base}, size: ${mod.size}`);

    // SetVersion(int version) - tells us the type tree version being generated
    Interceptor.attach(resolve(mod, OFFSETS.setVersion, 'SetVersion'), {
        onEnter(args) {
            if (recording) transferVersion = args[1].toInt32();
        }
    });

    // GenerateTypeTreeTransfer::BeginTransfer(const char* name, const char* type, char*, TransferMetaFlags flags)
    // On arm64: x0=this, x1=name, x2=type, x3=char*, w4=flags
    Interceptor.attach(resolve(mod, OFFSETS.beginTransfer, 'BeginTransfer'), {
        onEnter(args) {
            if (!recording) return;
            const name = readCString(args[1]);
            const type = readCString(args[2]);
            const flags = args[4].toInt32() >>> 0;
            events.push({ op: 'begin', name: name, type: type, flags: flags });
        }
    });

    // GenerateTypeTreeTransfer::BeginArrayTransfer(const char* name, const char* type, int& size, TransferMetaFlags flags)
    Interceptor.attach(resolve(mod, OFFSETS.beginArrayTransfer, 'BeginArrayTransfer'), {
        onEnter(args) {
            if (!recording) return;
            const name = readCString(args[1]);
            const type = readCString(args[2]);
            const flags = args[4].toInt32() >>> 0;
            events.push({ op: 'beginArray', name: name, type: type, flags: flags });
        }
    });

    // GenerateTypeTreeTransfer::EndTransfer()
    Interceptor.attach(resolve(mod, OFFSETS.endTransfer, 'EndTransfer'), {
        onEnter() {
            if (!recording) return;
            events.push({ op: 'end' });
        }
    });

    // PlayerSettings::Transfer<GenerateTypeTreeTransfer>(GenerateTypeTreeTransfer& transfer)
    // This is our trigger: recording starts when it is called and ends when it returns.
    Interceptor.attach(resolve(mod, OFFSETS.playerSettingsTransfer, 'PlayerSettings::Transfer<GenerateTypeTreeTransfer>'), {
        onEnter() {
            if (recording) return;
            recording = true;
            events.length = 0;
            transferVersion = null;
            console.log('\n[*] PlayerSettings transfer started; capturing fields...');
        },
        onLeave() {
            if (!recording) return;
            recording = false;
            console.log('[+] PlayerSettings transfer ended.');
            console.log(`[+] Captured ${events.length} events, version=${transferVersion}`);
            console.log('\n=== TYPE TREE JSON START ===');
            console.log(JSON.stringify({ version: transferVersion, events: events }, null, 2));
            console.log('=== TYPE TREE JSON END ===\n');
            console.log('[+] DUMP COMPLETE. Copy the JSON block above.');
        }
    });

    console.log('[*] Hooks installed. Now trigger a Player build in the Unity Editor.');
    console.log('[*] Waiting for PlayerSettings::Transfer<GenerateTypeTreeTransfer> ...');
}

main();
