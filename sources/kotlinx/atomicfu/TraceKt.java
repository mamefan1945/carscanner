package kotlinx.atomicfu;

import defpackage.d42;
import defpackage.e42;
import defpackage.o21;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class TraceKt {
    public static final TraceFormat a;

    static {
        String property;
        try {
            property = System.getProperty("kotlinx.atomicfu.trace.thread");
        } catch (SecurityException unused) {
            property = null;
        }
        a = property != null ? new d42() : new TraceFormat();
    }

    public static final TraceBase Trace(int i, TraceFormat traceFormat) {
        traceFormat.getClass();
        return new e42(i, traceFormat);
    }

    public static final TraceFormat getTraceFormatDefault() {
        return a;
    }

    public static final TraceBase named(TraceBase traceBase, String str) {
        traceBase.getClass();
        str.getClass();
        return traceBase == TraceBase.None.INSTANCE ? traceBase : new o21(traceBase, str);
    }
}
