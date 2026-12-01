package defpackage;

import kotlinx.atomicfu.TraceFormat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class d42 extends TraceFormat {
    @Override // kotlinx.atomicfu.TraceFormat
    public final String format(int i, Object obj) {
        obj.getClass();
        return i + ": [" + Thread.currentThread().getName() + "] " + obj;
    }
}
