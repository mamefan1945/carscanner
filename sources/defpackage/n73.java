package defpackage;

import java.util.concurrent.CancellationException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n73 {
    public static final n73 b;
    public static final n73 c;
    public final Throwable a;

    static {
        if (pi3.d) {
            c = null;
            b = null;
        } else {
            c = new n73(null);
            b = new n73(null);
        }
    }

    public n73(CancellationException cancellationException) {
        this.a = cancellationException;
    }
}
