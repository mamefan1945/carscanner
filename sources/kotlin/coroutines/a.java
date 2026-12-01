package kotlin.coroutines;

import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class a implements g {
    public final CoroutineContext.Key a;

    public a(CoroutineContext.Key key) {
        key.getClass();
        this.a = key;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final /* bridge */ Object fold(Object obj, Function2 function2) {
        return f.a(this, obj, function2);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public /* bridge */ g get(CoroutineContext.Key key) {
        return f.b(this, key);
    }

    @Override // kotlin.coroutines.g
    public final CoroutineContext.Key getKey() {
        return this.a;
    }

    @Override // kotlin.coroutines.CoroutineContext
    public /* bridge */ CoroutineContext minusKey(CoroutineContext.Key key) {
        return f.c(this, key);
    }

    @Override // kotlin.coroutines.CoroutineContext
    public final /* bridge */ CoroutineContext plus(CoroutineContext coroutineContext) {
        return f.d(this, coroutineContext);
    }
}
