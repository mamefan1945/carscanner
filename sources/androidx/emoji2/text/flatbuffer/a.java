package androidx.emoji2.text.flatbuffer;

import defpackage.p90;
import defpackage.zi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends d {
    public static final a e = new a(FlexBuffers.a, 1, 1);

    @Override // androidx.emoji2.text.flatbuffer.d, defpackage.q90
    public final StringBuilder a(StringBuilder sb) {
        p90 p90Var;
        sb.append("{ ");
        int i = this.c;
        int i2 = this.b;
        int i3 = i2 - (i * 3);
        zi1 zi1Var = this.a;
        FlexBuffers.KeyVector keyVector = new FlexBuffers.KeyVector(new c(zi1Var, FlexBuffers.a(zi1Var, i3, i), (int) FlexBuffers.c(zi1Var, i3 + i, i), 4));
        int i4 = this.size;
        d dVar = new d(zi1Var, i2, i);
        for (int i5 = 0; i5 < i4; i5++) {
            sb.append('\"');
            if (i5 >= keyVector.size()) {
                p90Var = p90.d;
            } else {
                c cVar = keyVector.a;
                int i6 = cVar.b;
                int i7 = cVar.c;
                zi1 zi1Var2 = cVar.a;
                p90Var = new p90(zi1Var2, FlexBuffers.a(zi1Var2, (i5 * i7) + i6, i7), 1);
            }
            sb.append(p90Var.toString());
            sb.append("\" : ");
            sb.append(dVar.b(i5).toString());
            if (i5 != i4 - 1) {
                sb.append(", ");
            }
        }
        sb.append(" }");
        return sb;
    }
}
