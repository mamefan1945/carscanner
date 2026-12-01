package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class v90 extends fd1 {
    public static final v90 INSTANCE;

    static {
        w90.INSTANCE.getClass();
        INSTANCE = new v90(x90.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        float[] fArr = (float[]) obj;
        fArr.getClass();
        return fArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new float[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        u90 u90Var = (u90) obj;
        u90Var.getClass();
        float fDecodeFloatElement = compositeDecoder.decodeFloatElement(this.b, i);
        u90Var.l(u90Var.o() + 1);
        float[] fArr = u90Var.c;
        int i2 = u90Var.d;
        u90Var.d = i2 + 1;
        fArr[i2] = fDecodeFloatElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        float[] fArr = (float[]) obj;
        fArr.getClass();
        u90 u90Var = new u90();
        u90Var.c = fArr;
        u90Var.d = fArr.length;
        u90Var.l(10);
        return u90Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        float[] fArr = (float[]) obj;
        compositeEncoder.getClass();
        fArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeFloatElement(this.b, i2, fArr[i2]);
        }
    }
}
