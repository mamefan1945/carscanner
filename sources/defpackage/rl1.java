package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rl1 implements Serializable {
    public final Throwable exception;

    public rl1(Throwable th) {
        th.getClass();
        this.exception = th;
    }

    public final boolean equals(Object obj) {
        return (obj instanceof rl1) && im0.c(this.exception, ((rl1) obj).exception);
    }

    public final int hashCode() {
        return this.exception.hashCode();
    }

    public final String toString() {
        return "Failure(" + this.exception + ')';
    }
}
