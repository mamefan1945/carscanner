package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qs implements CoroutineScope {
    public final /* synthetic */ byte a = 1;
    public final CoroutineContext b;

    public qs() {
        uz uzVar = uz.INSTANCE;
        this.b = av0.dispatcher;
    }

    @Override // kotlinx.coroutines.CoroutineScope
    public final CoroutineContext getCoroutineContext() {
        switch (this.a) {
            case 0:
                return this.b;
            default:
                return (zu0) this.b;
        }
    }

    public String toString() {
        switch (this.a) {
            case 0:
                return "CoroutineScope(coroutineContext=" + this.b + ')';
            default:
                return super.toString();
        }
    }

    public qs(CoroutineContext coroutineContext) {
        this.b = coroutineContext;
    }
}
