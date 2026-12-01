package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b83 extends x73 {
    public final byte[] b;

    public b83(byte[] bArr) {
        bArr.getClass();
        this.b = bArr;
    }

    @Override // defpackage.f83
    public final byte d(int i) {
        return this.b[i];
    }

    @Override // defpackage.f83
    public final byte e(int i) {
        return this.b[i];
    }

    @Override // defpackage.f83
    public final int f(int i, int i2) {
        return eb3.a(i, this.b, 0, i2);
    }

    @Override // defpackage.f83
    public final int g() {
        return this.b.length;
    }

    @Override // defpackage.f83
    public final f83 h(int i, int i2) {
        byte[] bArr = this.b;
        int iK = f83.k(0, i2, bArr.length);
        return iK == 0 ? f83.zza : new q73(bArr, 0, iK);
    }

    @Override // defpackage.f83
    public final void i(s83 s83Var) throws ij1 {
        byte[] bArr = this.b;
        s83Var.d(0, bArr.length, bArr);
    }

    @Override // defpackage.f83
    public final boolean j(f83 f83Var) {
        boolean z = f83Var instanceof b83;
        byte[] bArr = this.b;
        if (z) {
            return Arrays.equals(bArr, ((b83) f83Var).b);
        }
        if (!(f83Var instanceof q73)) {
            return f83Var.j(this);
        }
        q73 q73Var = (q73) f83Var;
        int i = q73Var.d;
        int length = bArr.length;
        if (length <= i) {
            if (length <= i) {
                return f83.m(bArr, 0, q73Var.b, q73Var.c, length);
            }
            jj1.h(b2.l(length, "Ran off end of other: 0, ", ", ", i));
            return false;
        }
        throw new IllegalArgumentException("Length too large: " + length + length);
    }
}
