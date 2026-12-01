package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class gu0 extends fd1 {
    public static final gu0 INSTANCE;

    static {
        hu0.INSTANCE.getClass();
        INSTANCE = new gu0(su0.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        long[] jArr = (long[]) obj;
        jArr.getClass();
        return jArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new long[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        fu0 fu0Var = (fu0) obj;
        fu0Var.getClass();
        long jDecodeLongElement = compositeDecoder.decodeLongElement(this.b, i);
        fu0Var.l(fu0Var.o() + 1);
        long[] jArr = fu0Var.c;
        int i2 = fu0Var.d;
        fu0Var.d = i2 + 1;
        jArr[i2] = jDecodeLongElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        long[] jArr = (long[]) obj;
        jArr.getClass();
        fu0 fu0Var = new fu0();
        fu0Var.c = jArr;
        fu0Var.d = jArr.length;
        fu0Var.l(10);
        return fu0Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        long[] jArr = (long[]) obj;
        compositeEncoder.getClass();
        jArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeLongElement(this.b, i2, jArr[i2]);
        }
    }
}
