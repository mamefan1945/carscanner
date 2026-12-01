package defpackage;

import java.lang.ref.WeakReference;
import java.util.concurrent.Executor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rl3 implements t33 {
    public final WeakReference a;
    public final zk3 b = new zk3(this);

    public rl3(bj3 bj3Var) {
        this.a = new WeakReference(bj3Var);
    }

    @Override // defpackage.t33
    public final void a(Runnable runnable, Executor executor) {
        this.b.a(runnable, executor);
    }

    public final void b(Throwable th) {
        yb3 yb3Var = new yb3(th);
        wm3 wm3Var = pi3.f;
        zk3 zk3Var = this.b;
        if (wm3Var.t(zk3Var, null, yb3Var)) {
            pi3.c(zk3Var);
        }
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) {
        bj3 bj3Var = (bj3) this.a.get();
        boolean zCancel = this.b.cancel(z);
        if (!zCancel || bj3Var == null) {
            return zCancel;
        }
        bj3Var.a = null;
        bj3Var.b = null;
        bj3Var.c.h(null);
        return true;
    }

    @Override // java.util.concurrent.Future
    public final Object get() {
        return this.b.get();
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.b.a instanceof n73;
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        return this.b.isDone();
    }

    public final String toString() {
        return this.b.toString();
    }

    @Override // java.util.concurrent.Future
    public final Object get(long j, TimeUnit timeUnit) {
        return this.b.get(j, timeUnit);
    }
}
