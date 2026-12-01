package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class sl1 implements Serializable {
    public static final ql1 Companion = new ql1();

    public static final Throwable a(Object obj) {
        if (obj instanceof rl1) {
            return ((rl1) obj).exception;
        }
        return null;
    }
}
