package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ll extends nl {
    public final Throwable cause;

    public ll(Throwable th) {
        this.cause = th;
    }

    public final boolean equals(Object obj) {
        return (obj instanceof ll) && im0.c(this.cause, ((ll) obj).cause);
    }

    public final int hashCode() {
        Throwable th = this.cause;
        if (th != null) {
            return th.hashCode();
        }
        return 0;
    }

    @Override // defpackage.nl
    public final String toString() {
        return "Closed(" + this.cause + ')';
    }
}
