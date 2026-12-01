package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class n82 extends fd1 {
    public static final n82 INSTANCE;

    static {
        k82.Companion.getClass();
        INSTANCE = new n82(o82.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        return ((l82) obj).a.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new l82(new short[0]);
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        m82 m82Var = (m82) obj;
        m82Var.getClass();
        short sDecodeShort = compositeDecoder.decodeInlineElement(this.b, i).decodeShort();
        m82Var.l(m82Var.o() + 1);
        short[] sArr = m82Var.c;
        int i2 = m82Var.d;
        m82Var.d = i2 + 1;
        sArr[i2] = sDecodeShort;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        short[] sArr = ((l82) obj).a;
        m82 m82Var = new m82();
        m82Var.c = sArr;
        m82Var.d = sArr.length;
        m82Var.l(10);
        return m82Var;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        short[] sArr = ((l82) obj).a;
        compositeEncoder.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeInlineElement(this.b, i2).encodeShort(sArr[i2]);
        }
    }
}
