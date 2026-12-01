package defpackage;

import kotlinx.serialization.encoding.CompositeDecoder;
import kotlinx.serialization.encoding.CompositeEncoder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rl extends fd1 {
    public static final rl INSTANCE;

    static {
        sl.INSTANCE.getClass();
        INSTANCE = new rl(tl.INSTANCE);
    }

    @Override // defpackage.fd1
    public final int a(Object obj) {
        char[] cArr = (char[]) obj;
        cArr.getClass();
        return cArr.length;
    }

    @Override // defpackage.fd1
    public final Object b() {
        return new char[0];
    }

    @Override // defpackage.fd1
    public final void c(CompositeDecoder compositeDecoder, int i, Object obj) {
        ql qlVar = (ql) obj;
        qlVar.getClass();
        char cDecodeCharElement = compositeDecoder.decodeCharElement(this.b, i);
        qlVar.l(qlVar.o() + 1);
        char[] cArr = qlVar.c;
        int i2 = qlVar.d;
        qlVar.d = i2 + 1;
        cArr[i2] = cDecodeCharElement;
    }

    @Override // defpackage.fd1
    public final Object d(Object obj) {
        char[] cArr = (char[]) obj;
        cArr.getClass();
        ql qlVar = new ql();
        qlVar.c = cArr;
        qlVar.d = cArr.length;
        qlVar.l(10);
        return qlVar;
    }

    @Override // defpackage.fd1
    public final void e(CompositeEncoder compositeEncoder, Object obj, int i) {
        char[] cArr = (char[]) obj;
        compositeEncoder.getClass();
        cArr.getClass();
        for (int i2 = 0; i2 < i; i2++) {
            compositeEncoder.encodeCharElement(this.b, i2, cArr[i2]);
        }
    }
}
