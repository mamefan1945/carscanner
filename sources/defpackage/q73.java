package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q73 extends x73 {
    public final byte[] b;
    public final int c;
    public final int d;

    public q73(byte[] bArr, int i, int i2) {
        f83.k(i, i + i2, bArr.length);
        this.b = bArr;
        this.c = i;
        this.d = i2;
    }

    @Override // defpackage.f83
    public final byte d(int i) {
        int i2 = this.d;
        if (((i2 - (i + 1)) | i) >= 0) {
            return this.b[this.c + i];
        }
        if (i < 0) {
            throw new ArrayIndexOutOfBoundsException(b2.j(i, "Index < 0: "));
        }
        throw new ArrayIndexOutOfBoundsException(b2.l(i, "Index > length: ", ", ", i2));
    }

    @Override // defpackage.f83
    public final byte e(int i) {
        return this.b[this.c + i];
    }

    @Override // defpackage.f83
    public final int f(int i, int i2) {
        return eb3.a(i, this.b, this.c, i2);
    }

    @Override // defpackage.f83
    public final int g() {
        return this.d;
    }

    @Override // defpackage.f83
    public final f83 h(int i, int i2) {
        int iK = f83.k(i, i2, this.d);
        if (iK == 0) {
            return f83.zza;
        }
        return new q73(this.b, this.c + i, iK);
    }

    @Override // defpackage.f83
    public final void i(s83 s83Var) throws ij1 {
        s83Var.d(this.c, this.d, this.b);
    }

    @Override // defpackage.f83
    public final boolean j(f83 f83Var) {
        boolean z = f83Var instanceof b83;
        if (!z && !(f83Var instanceof q73)) {
            return f83Var.j(this);
        }
        int iG = f83Var.g();
        int i = this.d;
        if (i > iG) {
            throw new IllegalArgumentException("Length too large: " + i + i);
        }
        if (i > f83Var.g()) {
            jj1.h(b2.l(i, "Ran off end of other: 0, ", ", ", f83Var.g()));
            return false;
        }
        byte[] bArr = this.b;
        int i2 = this.c;
        if (z) {
            return f83.m(bArr, i2, ((b83) f83Var).b, 0, i);
        }
        if (!(f83Var instanceof q73)) {
            return f83Var.h(0, i).equals(h(i2, i + i2));
        }
        q73 q73Var = (q73) f83Var;
        return f83.m(bArr, i2, q73Var.b, q73Var.c, i);
    }
}
