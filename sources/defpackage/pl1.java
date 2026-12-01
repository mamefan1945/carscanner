package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class pl1 extends je {
    public pl1(Continuation continuation) {
        super(continuation);
        if (continuation == null || continuation.getContext() == h.INSTANCE) {
            return;
        }
        jj1.h("Coroutines with restricted suspension must have EmptyCoroutineContext");
        throw null;
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return h.INSTANCE;
    }
}
