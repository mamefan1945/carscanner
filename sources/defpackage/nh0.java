package defpackage;

import android.os.Handler;
import android.os.Looper;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.android.HandlerDispatcher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class nh0 extends HandlerDispatcher {
    public final Handler b;
    public final String c;
    public final boolean d;
    public final nh0 e;

    public nh0(Handler handler, String str, boolean z) {
        super(0);
        this.b = handler;
        this.c = str;
        this.d = z;
        this.e = z ? this : new nh0(handler, str, true);
    }

    @Override // defpackage.at
    public final boolean G(CoroutineContext coroutineContext) {
        return (this.d && im0.c(Looper.myLooper(), this.b.getLooper())) ? false : true;
    }

    public final void I(CoroutineContext coroutineContext, Runnable runnable) {
        CancellationException cancellationException = new CancellationException("The task was rejected, the handler underlying the dispatcher '" + this + "' was closed");
        fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
        if (fn0Var != null) {
            fn0Var.c(cancellationException);
        }
        uz uzVar = uz.INSTANCE;
        ax.INSTANCE.dispatch(coroutineContext, runnable);
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        if (this.b.post(runnable)) {
            return;
        }
        I(coroutineContext, runnable);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof nh0)) {
            return false;
        }
        nh0 nh0Var = (nh0) obj;
        return nh0Var.b == this.b && nh0Var.d == this.d;
    }

    @Override // defpackage.zu0
    public final zu0 getImmediate() {
        return this.e;
    }

    public final int hashCode() {
        return (this.d ? 1231 : 1237) ^ System.identityHashCode(this.b);
    }

    @Override // kotlinx.coroutines.android.HandlerDispatcher, defpackage.ux
    public final b00 invokeOnTimeout(long j, final Runnable runnable, CoroutineContext coroutineContext) {
        if (j > 4611686018427387903L) {
            j = 4611686018427387903L;
        }
        if (this.b.postDelayed(runnable, j)) {
            return new b00() { // from class: mh0
                @Override // defpackage.b00
                public final void e() {
                    this.a.b.removeCallbacks(runnable);
                }
            };
        }
        I(coroutineContext, runnable);
        return a71.INSTANCE;
    }

    @Override // kotlinx.coroutines.android.HandlerDispatcher, defpackage.ux
    public final void scheduleResumeAfterDelay(long j, ej ejVar) {
        e8 e8Var = new e8((Object) ejVar, (Object) this, (byte) 13);
        if (j > 4611686018427387903L) {
            j = 4611686018427387903L;
        }
        if (this.b.postDelayed(e8Var, j)) {
            ejVar.g(new kc(this, e8Var, (byte) 2));
        } else {
            I(ejVar.getContext(), e8Var);
        }
    }

    @Override // defpackage.zu0, defpackage.at
    public final String toString() {
        zu0 immediate;
        String string;
        uz uzVar = uz.INSTANCE;
        zu0 zu0Var = av0.dispatcher;
        if (this == zu0Var) {
            string = "Dispatchers.Main";
        } else {
            try {
                immediate = zu0Var.getImmediate();
            } catch (UnsupportedOperationException unused) {
                immediate = null;
            }
            string = this == immediate ? "Dispatchers.Main.immediate" : null;
        }
        if (string == null) {
            string = this.c;
            if (string == null) {
                string = this.b.toString();
            }
            if (this.d) {
                return string + ".immediate";
            }
        }
        return string;
    }

    @Override // kotlinx.coroutines.android.HandlerDispatcher, defpackage.zu0
    public final HandlerDispatcher getImmediate() {
        return this.e;
    }

    public nh0(Handler handler) {
        this(handler, null, false);
    }
}
