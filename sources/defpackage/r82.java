package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class r82 extends at {
    public static final r82 INSTANCE = new r82();

    @Override // defpackage.at
    public final at H(int i) {
        throw new UnsupportedOperationException("limitedParallelism is not supported for Dispatchers.Unconfined");
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        zi2 zi2Var = (zi2) coroutineContext.get(zi2.Key);
        if (zi2Var != null) {
            zi2Var.dispatcherWasUnconfined = true;
        } else {
            gi0.i("Dispatchers.Unconfined.dispatch function can only be used by the yield function. If you wrap Unconfined dispatcher in your code, make sure you properly delegate isDispatchNeeded and dispatch calls.");
        }
    }

    @Override // defpackage.at
    public final String toString() {
        return "Dispatchers.Unconfined";
    }
}
