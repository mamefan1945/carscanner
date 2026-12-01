package androidx.lifecycle;

import android.os.Handler;
import android.os.Looper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ServiceLifecycleDispatcher {
    public final LifecycleRegistry a;
    public final Handler b;
    public a0 c;

    public ServiceLifecycleDispatcher(LifecycleOwner lifecycleOwner) {
        lifecycleOwner.getClass();
        this.a = new LifecycleRegistry(lifecycleOwner);
        this.b = new Handler(Looper.getMainLooper());
    }

    public final void a(Lifecycle.Event event) {
        a0 a0Var = this.c;
        if (a0Var != null) {
            a0Var.run();
        }
        a0 a0Var2 = new a0(this.a, event);
        this.c = a0Var2;
        this.b.postAtFrontOfQueue(a0Var2);
    }

    public Lifecycle getLifecycle() {
        return this.a;
    }

    public void onServicePreSuperOnBind() {
        a(Lifecycle.Event.ON_START);
    }

    public void onServicePreSuperOnCreate() {
        a(Lifecycle.Event.ON_CREATE);
    }

    public void onServicePreSuperOnDestroy() {
        a(Lifecycle.Event.ON_STOP);
        a(Lifecycle.Event.ON_DESTROY);
    }

    public void onServicePreSuperOnStart() {
        a(Lifecycle.Event.ON_START);
    }
}
