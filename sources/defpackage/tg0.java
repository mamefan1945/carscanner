package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class tg0 implements CoroutineScope {
    public static final tg0 INSTANCE = new tg0();

    @Override // kotlinx.coroutines.CoroutineScope
    public final CoroutineContext getCoroutineContext() {
        return h.INSTANCE;
    }
}
