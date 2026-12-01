package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class wl0 extends fd1 {
    public static final wl0 INSTANCE;

    static {
        xl0.INSTANCE.getClass();
        INSTANCE = new wl0(em0.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        int[] iArr = (int[]) obj;
        iArr.getClass();
        return iArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new int[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        vl0 vl0Var = (vl0) obj;
        vl0Var.getClass();
        int iDecodeIntElement = compositeDecoder.decodeIntElement(this.b, i);
        vl0Var.l(vl0Var.o() + 1);
        int[] iArr = vl0Var.c;
        int i2 = vl0Var.d;
        vl0Var.d = i2 + 1;
        iArr[i2] = iDecodeIntElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        int[] iArr = (int[]) obj;
        iArr.getClass();
        vl0 vl0Var = new vl0();
        vl0Var.c = iArr;
        vl0Var.d = iArr.length;
        vl0Var.l(10);
        return vl0Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        int[] iArr = (int[]) obj;
        compositeEncoder.getClass();
        iArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeIntElement(this.b, i2, iArr[i2]);
        }
    }
}
