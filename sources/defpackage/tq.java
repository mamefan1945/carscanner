package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tq implements g {
    public final CoroutineContext.Key a;
    public final dc1 b;

    public tq(CoroutineContext.Key key, dc1 dc1Var) {
        dc1Var.getClass();
        this.a = key;
        this.b = dc1Var;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final Object fold(Object obj, Function2 function2) {
        return f.a(this, obj, function2);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final g get(CoroutineContext.Key key) {
        return f.b(this, key);
    }

    @Override // kotlin.coroutines.g
    public final CoroutineContext.Key getKey() {
        return this.a;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext minusKey(CoroutineContext.Key key) {
        return f.c(this, key);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final CoroutineContext plus(CoroutineContext coroutineContext) {
        return f.d(this, coroutineContext);
    }
}
