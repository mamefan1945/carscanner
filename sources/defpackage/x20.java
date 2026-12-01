package defpackage;

import com.google.crypto.tink.internal.Field25519;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x20 extends w20 {
    public final long[] d;

    /* JADX WARN: Illegal instructions before constructor call */
    public x20(y20 y20Var) {
        long[] jArr = new long[10];
        long[] jArr2 = new long[10];
        long[] jArr3 = new long[10];
        long[] jArr4 = new long[10];
        super(jArr, jArr2, jArr4);
        this.d = jArr3;
        ao aoVar = y20Var.a;
        Field25519.j(jArr, (long[]) aoVar.c, (long[]) aoVar.b);
        Field25519.i(jArr2, (long[]) aoVar.c, (long[]) aoVar.b);
        System.arraycopy((long[]) aoVar.d, 0, jArr3, 0, 10);
        Field25519.c(jArr4, y20Var.b, z20.b);
    }

    @Override // defpackage.w20
    public final void b(long[] jArr, long[] jArr2) {
        Field25519.c(jArr, jArr2, this.d);
    }
}
