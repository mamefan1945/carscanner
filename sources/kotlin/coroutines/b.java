package kotlin.coroutines;

import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class b implements CoroutineContext.Key {
    public final Function1 a;
    public final CoroutineContext.Key b;

    public b(CoroutineContext.Key key, Function1 function1) {
        key.getClass();
        this.a = function1;
        this.b = key instanceof b ? ((b) key).b : key;
    }
}
