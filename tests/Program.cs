var g=new FallGuard();
int n=0;
void Check(bool ok){if(!ok)throw new System.Exception($"Test {n+1}");n++;}
void Start()=>g.Arm(true,10,100);
g.Arm(false,10,100);Check(!g.ShouldReturn(true,11,91,false));
Start();Check(!g.ShouldReturn(true,11,97,false));Check(g.ShouldReturn(true,11.2f,96,false));Check(!g.ShouldReturn(true,11.3f,95,false));
Start();Check(!g.ShouldReturn(true,12,90,false)&&!g.Active);
Start();Check(!g.ShouldReturn(true,10.6f,99,true)&&!g.Active);
Start();Check(!g.ShouldReturn(false,11,95,false)&&!g.Active);
Start();g.Cancel();Check(!g.ShouldReturn(true,11,95,false));
Start();Check(!g.ShouldReturn(true,10.01f,100,true)&&g.Active);
Check(!g.ShouldReturn(true,11,96,true)&&!g.Active);
Check(HudOptions.Chinese("简体中文","en")); Check(!HudOptions.Chinese("English","zh-CN"));
Check(HudOptions.Chinese("Auto","zh_CN"));Check(HudOptions.Chinese("Auto","ch"));Check(!HudOptions.Chinese("Auto","en-US"));Check(!HudOptions.Chinese("Auto",null));
Check(System.Math.Abs(HudOptions.Scale*3-2)<.001f);
System.Console.WriteLine($"{n} checks passed");
