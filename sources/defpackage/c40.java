package defpackage;

import androidx.car.app.HostDispatcher;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c40 implements bx {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ c40(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // defpackage.bx
    public final void a(LifecycleOwner lifecycleOwner) {
        switch (this.a) {
            case 0:
                gw.p().postDelayed(new d40((byte) 0), 500L);
                ((Lifecycle) this.b).removeObserver(this);
                break;
        }
    }

    @Override // defpackage.bx
    public final void c(LifecycleOwner lifecycleOwner) {
        byte b = this.a;
    }

    @Override // defpackage.bx
    public final void l(LifecycleOwner lifecycleOwner) {
        byte b = this.a;
    }

    @Override // defpackage.bx
    public final void onDestroy(LifecycleOwner lifecycleOwner) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                break;
            case 1:
                ((Lifecycle) obj).removeObserver(this);
                break;
            case 2:
                h22.a();
                ((Lifecycle) obj).removeObserver(this);
                break;
            case 3:
                ((Lifecycle) obj).removeObserver(this);
                break;
            default:
                HostDispatcher hostDispatcher = (HostDispatcher) obj;
                hostDispatcher.getClass();
                h22.a();
                hostDispatcher.a = null;
                hostDispatcher.b = null;
                hostDispatcher.d = null;
                lifecycleOwner.getLifecycle().removeObserver(this);
                break;
        }
    }

    @Override // defpackage.bx
    public final void onStart(LifecycleOwner lifecycleOwner) {
        byte b = this.a;
    }

    @Override // defpackage.bx
    public final void onStop(LifecycleOwner lifecycleOwner) {
        byte b = this.a;
    }

    public /* synthetic */ c40(Object obj, Lifecycle lifecycle, byte b) {
        this.a = b;
        this.b = lifecycle;
    }

    private final void A(LifecycleOwner lifecycleOwner) {
    }

    private final void B(LifecycleOwner lifecycleOwner) {
    }

    private final void C(LifecycleOwner lifecycleOwner) {
    }

    private final void b(LifecycleOwner lifecycleOwner) {
    }

    private final void d(LifecycleOwner lifecycleOwner) {
    }

    private final void e(LifecycleOwner lifecycleOwner) {
    }

    private final void f(LifecycleOwner lifecycleOwner) {
    }

    private final void g(LifecycleOwner lifecycleOwner) {
    }

    private final void h(LifecycleOwner lifecycleOwner) {
    }

    private final void j(LifecycleOwner lifecycleOwner) {
    }

    private final void k(LifecycleOwner lifecycleOwner) {
    }

    private final void m(LifecycleOwner lifecycleOwner) {
    }

    private final void n(LifecycleOwner lifecycleOwner) {
    }

    private final void o(LifecycleOwner lifecycleOwner) {
    }

    private final void p(LifecycleOwner lifecycleOwner) {
    }

    private final void q(LifecycleOwner lifecycleOwner) {
    }

    private final void r(LifecycleOwner lifecycleOwner) {
    }

    private final void s(LifecycleOwner lifecycleOwner) {
    }

    private final void t(LifecycleOwner lifecycleOwner) {
    }

    private final void u(LifecycleOwner lifecycleOwner) {
    }

    private final void v(LifecycleOwner lifecycleOwner) {
    }

    private final void w(LifecycleOwner lifecycleOwner) {
    }

    private final void x(LifecycleOwner lifecycleOwner) {
    }

    private final void y(LifecycleOwner lifecycleOwner) {
    }

    private final void z(LifecycleOwner lifecycleOwner) {
    }
}
