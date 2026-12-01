package defpackage;

import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class pt {
    public static final qs a(CoroutineContext coroutineContext) {
        if (coroutineContext.get(fn0.Key) == null) {
            coroutineContext = coroutineContext.plus(in0.a());
        }
        return new qs(coroutineContext);
    }
}
