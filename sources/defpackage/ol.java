package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ol {
    public static final ml Companion = new ml();
    public static final nl b = new nl();
    public final Object a;

    public final boolean equals(Object obj) {
        if (obj instanceof ol) {
            return im0.c(this.a, ((ol) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        Object obj = this.a;
        if (obj == null) {
            return 0;
        }
        return obj.hashCode();
    }

    public final String toString() {
        Object obj = this.a;
        if (obj instanceof ll) {
            return ((ll) obj).toString();
        }
        return "Value(" + obj + ')';
    }
}
