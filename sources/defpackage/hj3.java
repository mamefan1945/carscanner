package defpackage;

import java.io.Serializable;
import java.util.Iterator;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class hj3 implements Iterable, Serializable {
    public static final hj3 zzb = new gj3(zj3.zzb);
    public int a;

    static {
        int i = ej3.zza;
    }

    public static void h(int i) {
        if (((i - 47) | 47) >= 0) {
            return;
        }
        v20.h(b2.j(i, "End index: 47 >= "));
    }

    public abstract byte d(int i);

    public abstract byte e(int i);

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof hj3)) {
            return false;
        }
        hj3 hj3Var = (hj3) obj;
        int iF = f();
        if (iF != hj3Var.f()) {
            return false;
        }
        if (iF == 0) {
            return true;
        }
        int i = this.a;
        int i2 = hj3Var.a;
        if (i == 0 || i2 == 0 || i == i2) {
            return g(hj3Var);
        }
        return false;
    }

    public abstract int f();

    public abstract boolean g(hj3 hj3Var);

    public final int hashCode() {
        int i = this.a;
        if (i != 0) {
            return i;
        }
        int iF = f();
        byte[] bArr = ((gj3) this).zza;
        int i2 = iF;
        for (int i3 = 0; i3 < iF; i3++) {
            i2 = (i2 * 31) + bArr[i3];
        }
        if (i2 == 0) {
            i2 = 1;
        }
        this.a = i2;
        return i2;
    }

    @Override // java.lang.Iterable
    public final /* synthetic */ Iterator iterator() {
        return new b73(this);
    }

    public final String toString() {
        String strConcat;
        Locale locale = Locale.ROOT;
        String hexString = Integer.toHexString(System.identityHashCode(this));
        int iF = f();
        if (f() <= 50) {
            strConcat = wm3.m(this);
        } else {
            gj3 gj3Var = (gj3) this;
            h(gj3Var.f());
            byte[] bArr = gj3Var.zza;
            fj3 fj3Var = new fj3(bArr);
            h(bArr.length);
            strConcat = wm3.m(fj3Var).concat("...");
        }
        StringBuilder sb = new StringBuilder("<ByteString@");
        sb.append(hexString);
        sb.append(" size=");
        sb.append(iF);
        sb.append(" contents=\"");
        return b2.s(sb, strConcat, "\">");
    }
}
