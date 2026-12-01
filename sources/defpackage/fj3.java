package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fj3 extends gj3 {
    @Override // defpackage.gj3, defpackage.hj3
    public final byte d(int i) {
        if (((47 - (i + 1)) | i) >= 0) {
            return this.zza[i];
        }
        if (i < 0) {
            throw new ArrayIndexOutOfBoundsException(b2.j(i, "Index < 0: "));
        }
        throw new ArrayIndexOutOfBoundsException(b2.k(i, "Index > length: ", ", 47"));
    }

    @Override // defpackage.gj3, defpackage.hj3
    public final byte e(int i) {
        return this.zza[i];
    }

    @Override // defpackage.gj3, defpackage.hj3
    public final int f() {
        return 47;
    }
}
