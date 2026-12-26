internal static class HudOptions {
    public const float Scale=2f/3f;
    public static bool Chinese(string mode,string locale){
        if(mode=="简体中文")return true;
        if(mode=="English")return false;
        var id=(locale??"").Trim().ToLowerInvariant().Replace('_','-');
        return id.StartsWith("zh-") || id is "zh" or "cn" or "ch" or "chs" or "chi" or "cht" || id.Contains("chinese");
    }
}
