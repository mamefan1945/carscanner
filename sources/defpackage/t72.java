package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class t72 extends b43 {
    public byte[] c;
    public int d;

    @Override // defpackage.b43
    public final Object b() {
        return new s72(Arrays.copyOf(this.c, this.d));
    }

    @Override // defpackage.b43
    public final void l(int i) {
        byte[] bArr = this.c;
        if (bArr.length < i) {
            int length = bArr.length * 2;
            if (i < length) {
                i = length;
            }
            this.c = Arrays.copyOf(bArr, i);
        }
    }

    @Override // defpackage.b43
    public final int o() {
        return this.d;
    }
}
