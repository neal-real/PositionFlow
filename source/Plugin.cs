using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using EFT;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("local.spt5.positionflow","Neal-PositionFlow","0.1.5")]
[BepInDependency("com.sptushonka.core", BepInDependency.DependencyFlags.HardDependency)]
public sealed partial class PositionFlow:BasePlugin
{
    static ManualLogSource log;
    static GameWorld world;
    static Player owner;
    static bool flying, saved;
    static Vector3 home, target;
    static int frame=-1;

    static float until;
    static ConfigEntry<string> language;
    static ConfigEntry<bool> fallProtection;
    static readonly FallGuard guard=new();
    static readonly Harmony hooks=new("local.spt5.positionflow");
    public override void Load(){
        log=Log;
        language=Config.Bind("00 Language · 语言","Language · 语言","Auto",
            new ConfigDescription("Auto follows the game language. / 自动跟随游戏语言，适用于飞行状态和气泡提示。",
                new AcceptableValueList<string>("Auto","简体中文","English")));
        language.SettingChanged+=(_,_)=>refreshLanguage=true;
        fallProtection=Config.Bind("01 Flight · 飞行","Fall protection · 坠落保护",false,
            "Return to takeoff if you fall more than 3 m within 2 seconds of turning flight off with F6. Does not prevent all damage. / 关闭飞行后 2 秒内若落地前下坠超过 3 米，尝试返回起飞点。不能保证免伤。");
        fallProtection.SettingChanged+=(_,_)=>guard.Cancel();
        void Patch(string method,string callback){
            var m=AccessTools.DeclaredMethod(typeof(GameWorld),method)??throw new MissingMethodException(method);
            hooks.Patch(m,postfix:new HarmonyMethod(typeof(PositionFlow),callback));
        }
        Patch("OnGameStarted",nameof(StartRaid));
        Patch("Dispose",nameof(EndRaid));
        Patch("LateUpdateWorld",nameof(Tick));
        try{AddComponent<PositionFlowHud>();}catch(Exception e){log.LogWarning(e.Message);}
        log.LogInfo("PositionFlow loaded");
    }
    static void Reset(){guard.Cancel();owner=null; flying=saved=false;until=0;frame=-1;}
    static void StartRaid(GameWorld __instance){Reset();world=__instance;}
    static void EndRaid(GameWorld __instance){if(world==__instance){Reset();world=null;}}
    static void Place(Player p,Vector3 pos){
        p.Teleport(pos,false);
        var m=p.MovementContext;
        m.FreefallTime=0f;
        m.FallHeight=0f;
        m._startFallingHeight=pos.y;
    }
    static bool Clear(Player p, Vector3 pos){
        int mask=p.MovementContext.GroundMask;
        if(mask==0)mask=Physics.DefaultRaycastLayers;
        return !Physics.CheckCapsule(pos+Vector3.up*.34f,pos+Vector3.up*1.53f,.28f,mask,QueryTriggerInteraction.Ignore);
    }
    static int Axis(KeyCode plus,KeyCode minus)=>(Input.GetKey(plus)?1:0)-(Input.GetKey(minus)?1:0);
    static void Tick(GameWorld __instance){
        if(!world || world!=__instance || frame==Time.frameCount)return;
        frame=Time.frameCount;
        try{
            bool back=Input.GetKeyDown(KeyCode.F7), toggle=Input.GetKeyDown(KeyCode.F6);
            if(!guard.Active&&!flying&&!back&&!toggle)return;
            var p=world.MainPlayer;
            if(!p || (saved&&owner!=p) || !p.HealthController.IsAlive){Reset();return;}
            if(saved && back){
                guard.Cancel();Place(p,home);flying=false;
                Tell("Flight OFF   |   Returned to start","飞行已关闭  ·  已返回起点");return;
            }
            if(guard.Active && guard.ShouldReturn(fallProtection.Value,Time.time,p.Position.y,p.MovementContext.IsGrounded)){
                Place(p,home);
                Tell("Fall guard   |   Returned to start","坠落保护  ·  已返回起飞点");return;
            }
            bool input=Application.isFocused && Cursor.lockState==CursorLockMode.Locked && Time.timeScale>0;
            if(input&&toggle){
                if(flying){
                    if(!Clear(p,target)){Tell("Still flying   |   Move clear or press F7","仍在飞行  ·  请远离障碍物或按 F7 返回",true);Place(p,target);return;}
                    Place(p,target);flying=false;
                    guard.Arm(fallProtection.Value,Time.time,target.y);
                    if(guard.Active)Tell("Flight OFF   |   Fall guard active","飞行已关闭  ·  坠落保护生效中");
                    else Tell("Flight OFF   |   Gravity restored","飞行已关闭  ·  已恢复重力");
                    return;
                }
                if(!p.MovementContext.IsGrounded){Tell("Flight OFF   |   Stand on solid ground first","未开启飞行  ·  请先在地面站稳",true);return;}
                guard.Cancel();owner=p;target=home=p.Position;saved=flying=true;Tell("Flight ON   |   Press SPACE to rise","飞行已开启  ·  按空格升空");
            }
            if(!flying)return;
            if(input){
                var cam=Camera.main;
                var f=cam?cam.transform.forward:p.transform.forward;
                f.y=0;f=f.normalized;
                var dir=f*Axis(KeyCode.W,KeyCode.S)+Vector3.Cross(Vector3.up,f)*Axis(KeyCode.D,KeyCode.A)+Vector3.up*Axis(KeyCode.Space,KeyCode.LeftControl);
                target+=dir.normalized*(Input.GetKey(KeyCode.LeftShift)?5f:1.8f)*Mathf.Min(Time.deltaTime,.05f);
            }
            Place(p,target);
        }catch(Exception e){
            guard.Cancel();flying=false;
            log.LogError(e);Tell("Flight stopped   |   Check LogOutput.log","飞行异常停止  ·  请查看日志",true);
        }
    }
}
