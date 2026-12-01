package defpackage;

import java.io.Serializable;
import java.util.Map;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xh extends r91 implements Serializable {
    public final gi0 a;
    public final r91 b;

    public xh(gi0 gi0Var, r91 r91Var) {
        this.a = gi0Var;
        this.b = r91Var;
    }

    @Override // java.util.Comparator
    public final int compare(Object obj, Object obj2) {
        return this.b.compare(((Map.Entry) obj).getValue(), ((Map.Entry) obj2).getValue());
    }

    @Override // java.util.Comparator
    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof xh) {
            xh xhVar = (xh) obj;
            if (this.a == xhVar.a && this.b.equals(xhVar.b)) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return Objects.hash(this.a, this.b);
    }

    public final String toString() {
        return this.b + ".onResultOf(" + this.a + ")";
    }
}
