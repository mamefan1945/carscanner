package androidx.emoji2.text.flatbuffer;

import defpackage.r72;
import defpackage.zi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class d extends b {
    public static final d d = new d(FlexBuffers.a, 1, 1);

    @Override // defpackage.q90
    public StringBuilder a(StringBuilder sb) {
        sb.append("[ ");
        int i = this.size;
        for (int i2 = 0; i2 < i; i2++) {
            b(i2).b(sb);
            if (i2 != i - 1) {
                sb.append(", ");
            }
        }
        sb.append(" ]");
        return sb;
    }

    public FlexBuffers.Reference b(int i) {
        long j = this.size;
        long j2 = i;
        if (j2 >= j) {
            return FlexBuffers.Reference.f;
        }
        int i2 = this.b;
        int i3 = this.c;
        long j3 = j * ((long) i3);
        zi1 zi1Var = this.a;
        return new FlexBuffers.Reference(zi1Var, (i * i3) + i2, i3, zi1Var.get((int) (j3 + ((long) i2) + j2)) & r72.MAX_VALUE);
    }
}
