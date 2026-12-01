package androidx.core.app;

import defpackage.b2;
import defpackage.nc1;
import defpackage.u71;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v {
    public final u71 a;
    public final String b;
    public final int c;

    public v(u71 u71Var, String str, int i) {
        this.a = u71Var;
        Objects.requireNonNull(str);
        String strA = NotificationCompat.Builder.a(str);
        this.b = strA;
        int length = strA.length();
        boolean z = false;
        int iCharCount = 0;
        while (iCharCount < length) {
            int iCodePointAt = strA.codePointAt(iCharCount);
            if (!Character.isWhitespace(iCodePointAt)) {
                nc1.a(!z, "Metric label is required");
                this.c = i;
            }
            iCharCount += Character.charCount(iCodePointAt);
        }
        z = true;
        nc1.a(!z, "Metric label is required");
        this.c = i;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof v)) {
            return false;
        }
        v vVar = (v) obj;
        if (this == vVar) {
            return true;
        }
        return this.a.equals(vVar.a) && Objects.equals(this.b, vVar.b) && this.c == vVar.c;
    }

    public final int hashCode() {
        return Objects.hash(this.a, this.b, Integer.valueOf(this.c));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("Metric{mValue=");
        sb.append(this.a);
        sb.append(", mLabel=");
        sb.append(this.b);
        sb.append(", mSemanticStyle=");
        return b2.r(sb, "}", this.c);
    }
}
