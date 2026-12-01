package defpackage;

import java.util.concurrent.atomic.AtomicReference;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class yx1 extends m0 {
    public final AtomicReference a = new AtomicReference(null);

    @Override // defpackage.m0
    public final boolean a(k0 k0Var) {
        AtomicReference atomicReference = this.a;
        if (atomicReference.get() != null) {
            return false;
        }
        atomicReference.set(ia3.a);
        return true;
    }

    @Override // defpackage.m0
    public final Continuation[] b(k0 k0Var) {
        this.a.set(null);
        return l0.EMPTY_RESUMES;
    }
}
