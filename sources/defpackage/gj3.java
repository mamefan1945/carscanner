package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class gj3 extends hj3 {
    protected final byte[] zza;

    public gj3(byte[] bArr) {
        this.a = 0;
        bArr.getClass();
        this.zza = bArr;
    }

    @Override // defpackage.hj3
    public byte d(int i) {
        return this.zza[i];
    }

    @Override // defpackage.hj3
    public byte e(int i) {
        return this.zza[i];
    }

    @Override // defpackage.hj3
    public int f() {
        return this.zza.length;
    }

    @Override // defpackage.hj3
    public final boolean g(hj3 hj3Var) {
        if (!(hj3Var instanceof gj3)) {
            return hj3Var.g(this);
        }
        int iF = f();
        if (iF > hj3Var.f()) {
            throw new IllegalArgumentException("Length too large: " + iF + f());
        }
        if (iF > hj3Var.f()) {
            jj1.h(b2.l(iF, "Ran off end of other: 0, ", ", ", hj3Var.f()));
            return false;
        }
        byte[] bArr = this.zza;
        byte[] bArr2 = ((gj3) hj3Var).zza;
        int i = 0;
        int i2 = 0;
        while (i < iF) {
            if (bArr[i] != bArr2[i2]) {
                return false;
            }
            i++;
            i2++;
        }
        return true;
    }
}
