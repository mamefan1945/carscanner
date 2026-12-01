package androidx.car.app.utils;

import androidx.lifecycle.LifecycleOwner;
import defpackage.bx;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements bx {
    public final /* synthetic */ RemoteUtils$SurfaceCallbackStub a;

    public b(RemoteUtils$SurfaceCallbackStub remoteUtils$SurfaceCallbackStub) {
        this.a = remoteUtils$SurfaceCallbackStub;
    }

    @Override // defpackage.bx
    public final void onDestroy(LifecycleOwner lifecycleOwner) {
        RemoteUtils$SurfaceCallbackStub.access$002(this.a, null);
        lifecycleOwner.getLifecycle().removeObserver(this);
    }

    @Override // defpackage.bx
    public final void a(LifecycleOwner lifecycleOwner) {
    }

    @Override // defpackage.bx
    public final void c(LifecycleOwner lifecycleOwner) {
    }

    @Override // defpackage.bx
    public final void l(LifecycleOwner lifecycleOwner) {
    }

    @Override // defpackage.bx
    public final void onStart(LifecycleOwner lifecycleOwner) {
    }

    @Override // defpackage.bx
    public final void onStop(LifecycleOwner lifecycleOwner) {
    }
}
