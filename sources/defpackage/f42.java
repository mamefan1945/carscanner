package defpackage;

import androidx.tracing.TraceKt;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f42 extends ss {
    public String d;
    public int e;
    public /* synthetic */ Object f;
    public int g;

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.f = obj;
        this.g |= Integer.MIN_VALUE;
        return TraceKt.traceAsync(null, 0, null, this);
    }
}
