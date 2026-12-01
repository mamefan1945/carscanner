package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class a82 extends fd1 {
    public static final a82 INSTANCE;

    static {
        x72.Companion.getClass();
        INSTANCE = new a82(b82.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        return ((y72) obj).a.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new y72(new int[0]);
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        z72 z72Var = (z72) obj;
        z72Var.getClass();
        int iDecodeInt = compositeDecoder.decodeInlineElement(this.b, i).decodeInt();
        z72Var.l(z72Var.o() + 1);
        int[] iArr = z72Var.c;
        int i2 = z72Var.d;
        z72Var.d = i2 + 1;
        iArr[i2] = iDecodeInt;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        int[] iArr = ((y72) obj).a;
        z72 z72Var = new z72();
        z72Var.c = iArr;
        z72Var.d = iArr.length;
        z72Var.l(10);
        return z72Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        int[] iArr = ((y72) obj).a;
        compositeEncoder.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeInlineElement(this.b, i2).encodeInt(iArr[i2]);
        }
    }
}
