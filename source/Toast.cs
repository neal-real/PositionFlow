using System;
using UnityEngine;

public sealed class PositionFlowHud:MonoBehaviour {
    public PositionFlowHud(IntPtr ptr):base(ptr){}
    public void OnGUI(){PositionFlow.Draw();}
}
public sealed partial class PositionFlow {
    static string english,chinese;
    static bool warning,zh,fontChecked;
    static Font font;
    static GUIStyle label,status;
    static volatile bool refreshLanguage=true;
    static void Tell(string en,string cn,bool warn=false){
        english=en;chinese=cn;warning=warn;
        until=Time.unscaledTime+3f;
        refreshLanguage=true;
        log.LogInfo(en);
    }
    static void RefreshLanguage(){
        refreshLanguage=false;
        string mode=language.Value,locale=null;
        if(mode=="Auto"){
            try{locale=EFT.LocalizationManager.Instance.Culture.ToString();}catch{}
            if(string.IsNullOrWhiteSpace(locale))locale=System.Globalization.CultureInfo.CurrentUICulture.Name;
        }
        zh=HudOptions.Chinese(mode,locale);
    }
    internal static void Draw(){
        if(!world || (!flying && until<=0))return;
        float left=until-Time.unscaledTime;
        if(left<=0 && !flying)return;
        var old=GUI.color;var depth=GUI.depth;
        try{
            GUI.depth=-5000;
            if(refreshLanguage)RefreshLanguage();
            if(zh&&!fontChecked){
                fontChecked=true;
                try{font=Font.CreateDynamicFontFromOSFont("Microsoft YaHei",24);}catch{}
            }
            bool cn=zh && font;
            if(flying){
                status??=new GUIStyle(GUI.skin.label);
                status.font=cn?font:GUI.skin.label.font;
                string coords=$"{target.x:F1}   {target.y:F1}   {target.z:F1}";
                GUI.Label(new Rect(24,90,700,26),cn?$"飞行中   {coords}     F6 关闭飞行    F7 返回起点":$"FLY   {coords}     F6 Drop    F7 Return",status);
            }
            if(left<=0)return;
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=false};
            label.font=cn?font:GUI.skin.label.font;
            label.normal.textColor=Color.white;
            float s=HudOptions.Scale*Mathf.Min(Screen.width/610f,Mathf.Clamp(Screen.height/1080f,.78f,2f));
            label.fontSize=Mathf.RoundToInt(22*s);
            float a=Mathf.Clamp01(left/.75f);
            float w=(warning?560:430)*s,h=58*s;
            float x=(Screen.width-w)/2,y=Screen.height*.115f-10*s*Mathf.Clamp01((left-2.85f)/.15f);
            Color accent=warning?new Color(1,.66f,.22f,a):flying?new Color(.25f,1,.73f,a):new Color(1,.55f,.32f,a);
            void Fill(float px,float py,float width,float height,Color c){
                GUI.color=c;GUI.DrawTexture(new Rect(px,py,width,height),Texture2D.whiteTexture);
            }
            Fill(x+3*s,y+4*s,w,h,new Color(0,0,0,.32f*a));
            Fill(x,y,w,h,new Color(.035f,.07f,.09f,.94f*a));
            Fill(x,y,6*s,h,accent);
            Fill(x,y+h-2*s,w*left/3,2*s,accent);
            GUI.color=new Color(1,1,1,a);
            GUI.Label(new Rect(x+5*s,y,w-10*s,h),cn?chinese:english,label);
        }finally{GUI.color=old;GUI.depth=depth;}
    }
}
