package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class mu1 extends fd1 {
    public static final mu1 INSTANCE;

    static {
        nu1.INSTANCE.getClass();
        INSTANCE = new mu1(ou1.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        short[] sArr = (short[]) obj;
        sArr.getClass();
        return sArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new short[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        lu1 lu1Var = (lu1) obj;
        lu1Var.getClass();
        short sDecodeShortElement = compositeDecoder.decodeShortElement(this.b, i);
        lu1Var.l(lu1Var.o() + 1);
        short[] sArr = lu1Var.c;
        int i2 = lu1Var.d;
        lu1Var.d = i2 + 1;
        sArr[i2] = sDecodeShortElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        short[] sArr = (short[]) obj;
        sArr.getClass();
        lu1 lu1Var = new lu1();
        lu1Var.c = sArr;
        lu1Var.d = sArr.length;
        lu1Var.l(10);
        return lu1Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        short[] sArr = (short[]) obj;
        compositeEncoder.getClass();
        sArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeShortElement(this.b, i2, sArr[i2]);
        }
    }
}
