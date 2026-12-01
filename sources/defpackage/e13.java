package defpackage;

import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e13 {
    public static final e13 d = new e13();
    public final Runnable a;
    public final Executor b;
    public e13 c;

    public e13() {
        this.a = null;
        this.b = null;
    }

    public e13(Runnable runnable, Executor executor) {
        this.a = runnable;
        this.b = executor;
    }
}
