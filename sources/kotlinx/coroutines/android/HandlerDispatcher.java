package kotlinx.coroutines.android;

import defpackage.b00;
import defpackage.ej;
import defpackage.gj;
import defpackage.pl0;
import defpackage.qt;
import defpackage.ux;
import defpackage.w82;
import defpackage.ww;
import defpackage.zu0;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class HandlerDispatcher extends zu0 implements ux {
    public /* synthetic */ HandlerDispatcher(int i) {
        this();
    }

    public Object delay(long j, Continuation<? super w82> continuation) {
        if (j <= 0) {
            return w82.INSTANCE;
        }
        gj gjVar = new gj(1, pl0.v(continuation));
        gjVar.v();
        scheduleResumeAfterDelay(j, gjVar);
        Object objU = gjVar.u();
        return objU == qt.COROUTINE_SUSPENDED ? objU : w82.INSTANCE;
    }

    @Override // defpackage.zu0
    public abstract HandlerDispatcher getImmediate();

    @Override // defpackage.ux
    public b00 invokeOnTimeout(long j, Runnable runnable, CoroutineContext coroutineContext) {
        return ww.a.invokeOnTimeout(j, runnable, coroutineContext);
    }

    @Override // defpackage.ux
    public abstract /* synthetic */ void scheduleResumeAfterDelay(long j, ej ejVar);

    private HandlerDispatcher() {
    }
}
