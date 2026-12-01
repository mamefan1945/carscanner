package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cv implements Comparable, Serializable {
    public static final cv b = new cv(0);
    public static final cv c = new cv(1);
    public final /* synthetic */ byte a;

    public /* synthetic */ cv(byte b2) {
        this.a = b2;
    }

    public final int b(cv cvVar) {
        switch (this.a) {
            case 0:
                return cvVar == this ? 0 : 1;
            default:
                return cvVar == this ? 0 : -1;
        }
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        switch (this.a) {
            case 0:
                return ((cv) obj) == this ? 0 : 1;
            default:
                return ((cv) obj) == this ? 0 : -1;
        }
    }

    public final void e(StringBuilder sb) {
        switch (this.a) {
            case 0:
                throw new AssertionError();
            default:
                sb.append("(-∞");
                return;
        }
    }

    public final boolean equals(Object obj) {
        if (obj instanceof cv) {
            try {
                if (b((cv) obj) == 0) {
                    return true;
                }
            } catch (ClassCastException unused) {
            }
        }
        return false;
    }

    public final void g(StringBuilder sb) {
        switch (this.a) {
            case 0:
                sb.append("+∞)");
                return;
            default:
                throw new AssertionError();
        }
    }

    public final int hashCode() {
        switch (this.a) {
            case 0:
                break;
        }
        return System.identityHashCode(this);
    }

    public final String toString() {
        switch (this.a) {
            case 0:
                return "+∞";
            default:
                return "-∞";
        }
    }
}
