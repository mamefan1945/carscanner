package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class j00 extends fd1 {
    public static final j00 INSTANCE;

    static {
        k00.INSTANCE.getClass();
        INSTANCE = new j00(l00.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        double[] dArr = (double[]) obj;
        dArr.getClass();
        return dArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new double[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        i00 i00Var = (i00) obj;
        i00Var.getClass();
        double dDecodeDoubleElement = compositeDecoder.decodeDoubleElement(this.b, i);
        i00Var.l(i00Var.o() + 1);
        double[] dArr = i00Var.c;
        int i2 = i00Var.d;
        i00Var.d = i2 + 1;
        dArr[i2] = dDecodeDoubleElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        double[] dArr = (double[]) obj;
        dArr.getClass();
        i00 i00Var = new i00();
        i00Var.c = dArr;
        i00Var.d = dArr.length;
        i00Var.l(10);
        return i00Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        double[] dArr = (double[]) obj;
        compositeEncoder.getClass();
        dArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeDoubleElement(this.b, i2, dArr[i2]);
        }
    }
}
