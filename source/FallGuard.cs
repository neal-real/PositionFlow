internal sealed class FallGuard {
    private float releasedAt, releaseY;
    public bool Active {get; private set;}
    public void Cancel()=>Active=false;
    public void Arm(bool enabled,float time,float y){
        Active=enabled; releasedAt=time; releaseY=y;
    }
    public bool ShouldReturn(bool enabled,float time,float y,bool grounded){
        if(!Active)return false;
        float elapsed=time-releasedAt;
        // Allow a brief stale grounded flag on the first physics frames.
        if(!enabled || elapsed<0 || elapsed>=2f || (grounded && elapsed>=.25f)){
            Cancel();return false;
        }
        if(grounded || releaseY-y<=3f)return false;
        Cancel();return true;
    }
}
