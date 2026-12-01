package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ql extends b43 {
    public char[] c;
    public int d;

    @Override // defpackage.b43
    public final Object b() {
        return Arrays.copyOf(this.c, this.d);
    }

    @Override // defpackage.b43
    public final void l(int i) {
        char[] cArr = this.c;
        if (cArr.length < i) {
            int length = cArr.length * 2;
            if (i < length) {
                i = length;
            }
            this.c = Arrays.copyOf(cArr, i);
        }
    }

    @Override // defpackage.b43
    public final int o() {
        return this.d;
    }
}
