package defpackage;

import java.util.concurrent.atomic.AtomicReferenceArray;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ps1 extends js1 {
    public final /* synthetic */ AtomicReferenceArray f;

    public ps1(long j, ps1 ps1Var, int i) {
        super(j, ps1Var, i);
        this.f = new AtomicReferenceArray(os1.f);
    }

    @Override // defpackage.js1
    public final int g() {
        return os1.f;
    }

    @Override // defpackage.js1
    public final void h(int i, CoroutineContext coroutineContext) {
        this.f.set(i, os1.e);
        i();
    }

    public final String toString() {
        return "SemaphoreSegment[id=" + this.id + ", hashCode=" + hashCode() + ']';
    }
}
