package defpackage;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m40 {
    public byte a = 1;
    public final p01 b;
    public p01 c;
    public p01 d;
    public int e;
    public int f;
    public final boolean g;
    public final int[] h;

    public m40(p01 p01Var, boolean z, int[] iArr) {
        this.b = p01Var;
        this.c = p01Var;
        this.g = z;
        this.h = iArr;
    }

    public final int a(int i) {
        p01 p01Var = (p01) this.c.a.get(i);
        int i2 = 1;
        int i3 = 2;
        if (this.a == 2) {
            if (p01Var != null) {
                this.c = p01Var;
                this.f++;
            } else if (i == 65038) {
                b();
            } else if (i != 65039) {
                p01 p01Var2 = this.c;
                if (p01Var2.b != null) {
                    i3 = 3;
                    if (this.f != 1) {
                        this.d = p01Var2;
                        b();
                    } else if (c()) {
                        this.d = this.c;
                        b();
                    } else {
                        b();
                    }
                } else {
                    b();
                }
            }
            i2 = i3;
        } else if (p01Var == null) {
            b();
        } else {
            this.a = (byte) 2;
            this.c = p01Var;
            this.f = 1;
            i2 = i3;
        }
        this.e = i;
        return i2;
    }

    public final void b() {
        this.a = (byte) 1;
        this.c = this.b;
        this.f = 0;
    }

    public final boolean c() {
        int[] iArr;
        if (this.c.b.isDefaultEmoji() || this.e == 65039) {
            return true;
        }
        return this.g && ((iArr = this.h) == null || Arrays.binarySearch(iArr, this.c.b.getCodepointAt(0)) < 0);
    }
}
