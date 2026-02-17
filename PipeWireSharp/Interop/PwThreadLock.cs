namespace PipeWireSharp.Interop;

internal struct PwThreadLock : IDisposable
{
    private nint loop;

    public PwThreadLock(nint loop)
    {
        this.loop = loop;
        LibPipewire.pw_thread_loop_lock(loop);
    }

    public void Dispose()
    {
        if (this.loop != 0)
        {
            LibPipewire.pw_thread_loop_unlock(this.loop);
            this.loop = 0;
        }
    }
}
