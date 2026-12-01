package defpackage;

import androidx.lifecycle.LiveDataScope;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class lt0 implements LiveDataScope {
    public final gt a;
    public final CoroutineContext b;

    public lt0(gt gtVar, CoroutineContext coroutineContext) {
        coroutineContext.getClass();
        this.a = gtVar;
        uz uzVar = uz.INSTANCE;
        this.b = coroutineContext.plus(av0.dispatcher.getImmediate());
    }

    @Override // androidx.lifecycle.LiveDataScope
    public final Object emit(Object obj, Continuation continuation) throws Throwable {
        Object objB = oh.b(this.b, new hl(this, obj, (Continuation) null), continuation);
        return objB == qt.COROUTINE_SUSPENDED ? objB : w82.INSTANCE;
    }
}
