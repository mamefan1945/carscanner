package defpackage;

import androidx.emoji2.text.flatbuffer.FlexBuffers;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p90 extends q90 {
    public static final p90 d = new p90(FlexBuffers.a, 0, 0);

    @Override // defpackage.q90
    public final StringBuilder a(StringBuilder sb) {
        sb.append(toString());
        return sb;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof p90)) {
            return false;
        }
        p90 p90Var = (p90) obj;
        return p90Var.b == this.b && p90Var.c == this.c;
    }

    public final int hashCode() {
        return this.c ^ this.b;
    }

    @Override // defpackage.q90
    public final String toString() {
        int i = this.b;
        int i2 = i;
        while (true) {
            zi1 zi1Var = this.a;
            if (zi1Var.get(i2) == 0) {
                return zi1Var.getString(i, i2 - i);
            }
            i2++;
        }
    }
}
