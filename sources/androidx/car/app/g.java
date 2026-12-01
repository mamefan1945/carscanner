package androidx.car.app;

import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import defpackage.bx;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g implements bx {
    public final /* synthetic */ Session a;

    public g(Session session) {
        this.a = session;
    }

    @Override // defpackage.bx
    public final void a(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_RESUME);
    }

    @Override // defpackage.bx
    public final void c(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_CREATE);
    }

    @Override // defpackage.bx
    public final void l(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_PAUSE);
    }

    @Override // defpackage.bx
    public final void onDestroy(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_DESTROY);
        lifecycleOwner.getLifecycle().removeObserver(this);
    }

    @Override // defpackage.bx
    public final void onStart(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_START);
    }

    @Override // defpackage.bx
    public final void onStop(LifecycleOwner lifecycleOwner) {
        this.a.mRegistryPublic.handleLifecycleEvent(Lifecycle.Event.ON_STOP);
    }
}
