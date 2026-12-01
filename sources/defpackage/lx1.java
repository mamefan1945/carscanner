package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class lx1 implements Continuation, rt {
    public final gl a;
    public final CoroutineContext b;

    public lx1(gl glVar, CoroutineContext coroutineContext) {
        this.a = glVar;
        this.b = coroutineContext;
    }

    @Override // defpackage.rt
    public final rt b() {
        return this.a;
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return this.b;
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        this.a.resumeWith(obj);
    }
}
