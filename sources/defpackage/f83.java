package defpackage;

import java.io.Serializable;
import java.util.Iterator;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f83 implements Iterable, Serializable {
    public static final f83 zza = new b83(eb3.zzb);
    public int a = 0;

    static {
        int i = e63.zza;
    }

    public static int k(int i, int i2, int i3) {
        int i4 = i2 - i;
        if ((i | i2 | i4 | (i3 - i2)) >= 0) {
            return i4;
        }
        if (i < 0) {
            v20.h(b2.k(i, "Beginning index: ", " < 0"));
            return 0;
        }
        if (i2 < i) {
            v20.h(b2.l(i, "Beginning index larger than ending index: ", ", ", i2));
            return 0;
        }
        v20.h(b2.l(i2, "End index: ", " >= ", i3));
        return 0;
    }

    public static b83 l(int i, int i2, byte[] bArr) {
        try {
            k(i, i + i2, bArr.length);
            byte[] bArr2 = new byte[i2];
            System.arraycopy(bArr, i, bArr2, 0, i2);
            return new b83(bArr2);
        } catch (jb3 e) {
            throw new AssertionError("Expected no InvalidProtocolBufferException as data UTF8 validity is not checked.", e);
        }
    }

    public static /* bridge */ /* synthetic */ boolean m(byte[] bArr, int i, byte[] bArr2, int i2, int i3) {
        int i4 = i + i3;
        k(i, i4, bArr.length);
        k(i2, i3 + i2, bArr2.length);
        while (i < i4) {
            if (bArr[i] != bArr2[i2]) {
                return false;
            }
            i++;
            i2++;
        }
        return true;
    }

    public abstract byte d(int i);

    public abstract byte e(int i);

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof f83)) {
            return false;
        }
        f83 f83Var = (f83) obj;
        int iG = g();
        if (iG != f83Var.g()) {
            return false;
        }
        if (iG == 0) {
            return true;
        }
        int i = this.a;
        int i2 = f83Var.a;
        if (i == 0 || i2 == 0 || i == i2) {
            return j(f83Var);
        }
        return false;
    }

    public abstract int f(int i, int i2);

    public abstract int g();

    public abstract f83 h(int i, int i2);

    public final int hashCode() {
        int iF = this.a;
        if (iF == 0) {
            int iG = g();
            iF = f(iG, iG);
            if (iF == 0) {
                iF = 1;
            }
            this.a = iF;
        }
        return iF;
    }

    public abstract void i(s83 s83Var);

    @Override // java.lang.Iterable
    public final /* synthetic */ Iterator iterator() {
        return new b73(this);
    }

    public abstract boolean j(f83 f83Var);

    public final String toString() {
        Locale locale = Locale.ROOT;
        String hexString = Integer.toHexString(System.identityHashCode(this));
        int iG = g();
        String strN = g() <= 50 ? uy1.n(this) : uy1.n(h(0, 47)).concat("...");
        StringBuilder sb = new StringBuilder("<ByteString@");
        sb.append(hexString);
        sb.append(" size=");
        sb.append(iG);
        sb.append(" contents=\"");
        return b2.s(sb, strN, "\">");
    }
}
