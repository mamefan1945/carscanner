package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class f82 extends b43 {
    public long[] c;
    public int d;

    @Override // defpackage.b43
    public final Object b() {
        return new e82(Arrays.copyOf(this.c, this.d));
    }

    @Override // defpackage.b43
    public final void l(int i) {
        long[] jArr = this.c;
        if (jArr.length < i) {
            int length = jArr.length * 2;
            if (i < length) {
                i = length;
            }
            this.c = Arrays.copyOf(jArr, i);
        }
    }

    @Override // defpackage.b43
    public final int o() {
        return this.d;
    }
}
