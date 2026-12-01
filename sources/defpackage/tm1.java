package defpackage;

import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.c3;
import com.google.crypto.tink.shaded.protobuf.k;
import java.util.ArrayDeque;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tm1 implements Iterator {
    public final ArrayDeque a;
    public k b;

    public tm1(ByteString byteString) {
        if (!(byteString instanceof c3)) {
            this.a = null;
            this.b = (k) byteString;
            return;
        }
        c3 c3Var = (c3) byteString;
        ArrayDeque arrayDeque = new ArrayDeque(c3Var.h);
        this.a = arrayDeque;
        arrayDeque.push(c3Var);
        ByteString byteString2 = c3Var.e;
        while (byteString2 instanceof c3) {
            c3 c3Var2 = (c3) byteString2;
            this.a.push(c3Var2);
            byteString2 = c3Var2.e;
        }
        this.b = (k) byteString2;
    }

    @Override // java.util.Iterator
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final k next() {
        k kVar;
        k kVar2 = this.b;
        k kVar3 = null;
        if (kVar2 == null) {
            kq0.p();
            return null;
        }
        do {
            ArrayDeque arrayDeque = this.a;
            if (arrayDeque != null && !arrayDeque.isEmpty()) {
                ByteString byteString = ((c3) arrayDeque.pop()).f;
                while (byteString instanceof c3) {
                    c3 c3Var = (c3) byteString;
                    arrayDeque.push(c3Var);
                    byteString = c3Var.e;
                }
                kVar = (k) byteString;
            }
            this.b = kVar3;
            return kVar2;
        } while (kVar.isEmpty());
        kVar3 = kVar;
        this.b = kVar3;
        return kVar2;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.b != null;
    }

    @Override // java.util.Iterator
    public final void remove() {
        throw new UnsupportedOperationException();
    }
}
